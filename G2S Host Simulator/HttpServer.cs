using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.WebSockets;
using System.Xml;
using System.Threading;
using System.Text;
using System.Xml.Linq;
using System.Web;
using System.Windows.Forms;

namespace G2S_Host_Simulator {
    class HttpServer : IDisposable {
        #region Public Fields

        /// <summary>
        /// List of egm indicies.
        /// </summary>
        public List<string[]> EgmIndex;

        #endregion Public Fields

        #region Private Fields

        /// <summary>
        /// Reference to the main form.
        /// </summary>
        private G2SHostSimMainForm mainForm;

        /// <summary>
        /// Key value pairs of (egmIndex, host reference).
        /// </summary>
        private Dictionary<int, Host> host;

        /// <summary>
        /// HTTP protocol listener.
        /// </summary>
        private HttpListener httpListener;

        /// <summary>
        /// File location of the error log.
        /// </summary>
        private string LogFileLocation = Path.Combine("\\\\engfile6\\transfer\\PublicDrop\\G2S_Host_Simulator\\Error", "errorLog.txt");

        /// <summary>
        /// Boolean flag for an error.
        /// </summary>
        private bool errorFlag;

        /// <summary>
        /// Port number.
        /// </summary>
        private int port;

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Stores the references to the main form and to the commandsImplemented in the local variables.
        /// Creates a new host dictionary.
        /// Starts listening to the indicated port number if it can open it, otherwise sets all local variables to null
        /// and displays an error message.
        /// </summary>
        /// <param name="mainForm"></param>
        /// <param name="portNumber"></param>
        public HttpServer(G2SHostSimMainForm mainForm, int portNumber)
        {
            port = portNumber;
            this.mainForm = mainForm;
            if (host == null)
            {
                host = new Dictionary<int, Host>();
            }
            if (EgmIndex == null)
            {
                EgmIndex = new List<string[]>();
            }
            httpListener = new HttpListener();
            //(SecurityProtocolType)3072 = Tls12
            System.Net.ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | SecurityProtocolType.Tls;
            if (Properties.Settings.Default.chkUsingSSL)
            {
                httpListener.Prefixes.Add("https://+:" + portNumber + "/");
            } else
            {
                httpListener.Prefixes.Add("http://+:" + portNumber + "/");
            }
            try
            {
                httpListener.Start();
                httpListener.BeginGetContext(RetrieveIncomingRequest, httpListener);
                
            }
            catch (HttpListenerException e)
            {
                if (host != null)
                {
                    foreach (var h in host.Values)
                    {
                        h.Dispose();
                    }
                    host.Clear();
                }
                try
                {
                    httpListener.Stop();
                    httpListener.Close();
                }
                catch (ObjectDisposedException)
                {
                }
                System.Windows.Forms.MessageBox.Show("Could not open port " + portNumber + ".\n\n" + e.Message,
                    "G2S Host Simulator", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Destructor - stops listening on the indicated port and sets all local variables to null.
        /// </summary>
        public void Dispose() {
            try {
                if (host != null) {
                    foreach (var h in host.Values) {
                        h.Dispose();
                    }
                }
                if (httpListener != null) {
                    httpListener.Stop();
                    httpListener.Close();
                }
            } catch (ObjectDisposedException) { }
        }

        /// <summary>
        /// Reset the server connection on port number change
        /// </summary>
        public void ResetServer() {
            try {
                if (httpListener != null) {
                    httpListener.Abort();
                    httpListener.Stop();
                    httpListener.Close();
                }
            } catch (ObjectDisposedException) { }
        }

        /// <summary>
        /// EGM has been removed from the simulator, remove it from the running list here
        /// </summary>
        /// <param name="egmIp">IP address of EGM</param>
        /// <param name="hostId">Host Id</param>
        public void RemoveEgm(string egmIp, string hostId, string egmId)
        {
            int index = EgmIndex.FindIndex(egm => egm[0] == egmIp && egm[1] == hostId && egm[2] == egmId);
            if (index > -1)
            {
                EgmIndex[index][0] = "DELETED " + EgmIndex[index][0];
                EgmIndex[index][1] = "DELETED " + EgmIndex[index][1];
            }
        }

        #endregion Public Methods

        #region Private Methods
        /// <summary>
        /// Retrieves messages from EGM(s) and passes them to the host(s).
        /// </summary>
        private async void RetrieveIncomingRequest(IAsyncResult ar)
        {
            string ipAddress = "", hostId = "";
            int index = -1;
            try
            {
                httpListener = (HttpListener)ar.AsyncState;
                if (httpListener != null && httpListener.IsListening)
                {
                    HttpListenerContext httpListenerContext = httpListener.EndGetContext(ar);
                    HttpListenerRequest httpRequest = httpListenerContext.Request;
                    HttpListenerResponse httpResponse = httpListenerContext.Response;
                    ipAddress = httpRequest.RemoteEndPoint.Address.ToString();

                    // WebSocket Processing
                    string scheme = null;
                    if (httpRequest.Url.Scheme == "http") scheme = "ws";
                    else if (httpRequest.Url.Scheme == "https") scheme = "wss";
                    UriBuilder wsUri = new UriBuilder(httpRequest.Url.Authority)
                    {
                        Scheme = scheme
                    };
                    System.Collections.Specialized.NameValueCollection queryDictionary = HttpUtility.ParseQueryString(httpRequest.Url.Query);
                    hostId = queryDictionary.Get("HOSTID");
                    string egmId = queryDictionary.Get("EGMID");
                    //index = GetEGMIndex(ipAddress, hostId);

                    if (httpRequest.RawUrl.Contains("gsaTransportOptions") && Properties.Settings.Default.sendGsaTransportOptions)// ||
                                                                                                                                  //((httpRequest.IsWebSocketRequest && !Properties.Settings.Default.sendGsaTransportOptions)))
                    {
                        // Transport Negotiation
                        // If sendGsaTransportOptions is false, do not respond with transportOptions, client should eventually default to SOAP transport
                        // (not sure this works, how does it know there is a host that wants to connect, but can't connect via WS?)
                        //if (Properties.Settings.Default.sendGsaTransportOptions)
                        {
                            XmlWriterSettings settings = new XmlWriterSettings();
                            settings.Encoding = new UTF8Encoding(false);
                            settings.Indent = true;
                            settings.NewLineOnAttributes = true;

                            MemoryStream stream = new MemoryStream();
                            using (XmlWriter writer = XmlWriter.Create(stream, settings))
                            {
                                writer.WriteStartDocument();
                                writer.WriteStartElement("ws", "gsaTransportOptions", "http://www.gamingstandards.com/xpt/schemas/negotiation");
                                writer.WriteStartElement("ws", "gsaService", null);
                                writer.WriteAttributeString("ws", "gsaTransport", null, "webSocket");// Changed to capital S to work with UC.
                                writer.WriteAttributeString("ws", "gsaTransportVersion", null, "2.0");
                                writer.WriteAttributeString("ws", "gsaProtocol", null, "G2S");
                                writer.WriteAttributeString("ws", "gsaProtocolVersion", null, "3.0");
                                writer.WriteAttributeString("ws", "gsaEncoding", null, "xml-gzip");
                                writer.WriteAttributeString("ws", "gsaService", null, wsUri.ToString() + "g2s");
                                writer.WriteEndElement();
                                writer.WriteEndElement();
                                writer.WriteEndDocument();
                            }
                            string responseString = Encoding.UTF8.GetString(stream.ToArray());
                            byte[] buffer = stream.ToArray();
                            stream.Close();
                            stream.Dispose();
                            httpResponse.StatusCode = 200;
                            httpResponse.ContentType = "application/xml";
                            httpResponse.ContentLength64 = buffer.Length;

                            // Send transport negotiation response
                            using (Stream output = httpResponse.OutputStream)
                            {
                                output.Write(buffer, 0, buffer.Length);
                            }
                        }
                    }
                    //else if (httpRequest.IsWebSocketRequest && !Properties.Settings.Default.sendGsaTransportOptions)
                    //{

                    //}
                    else if (httpRequest.IsWebSocketRequest)
                    {
                        WebSocketContext webSocketContext = null;
                        try
                        {
                            // Accept WebSocket Connection
                            webSocketContext = await httpListenerContext.AcceptWebSocketAsync(subProtocol: null);
                        }
                        catch (Exception e)
                        {
                            httpResponse.StatusCode = 500;
                            httpResponse.Close();
                            System.Windows.Forms.MessageBox.Show("WebSocket connection error: " + e.Message);
                        }

                        WebSocket webSocket = webSocketContext.WebSocket;
                        WebSocketMessage message;
                        try
                        {
                            // Receive webSocketRequests
                            while (webSocket.State == WebSocketState.Open)
                            {

                                byte[] receiveBuffer = new byte[4 * 1000000];
                                WebSocketReceiveResult receiveResult = null;
                                bool receivedFinalFrame = false;
                                while (!receivedFinalFrame)
                                {
                                    if (httpListener != null)
                                        httpListener.BeginGetContext(RetrieveIncomingRequest, httpListener);

                                    byte[] temp = new byte[4 * 1000000];
                                    receiveResult = await webSocket.ReceiveAsync(new ArraySegment<byte>(temp), CancellationToken.None);
                                    Array.Resize<byte>(ref temp, receiveResult.Count);
                                    // If receiveBuffer is completely 0's, this is first message
                                    if (receiveBuffer.All(singleByte => singleByte == 0))
                                        receiveBuffer = temp;
                                    else
                                    {
                                        byte[] tempReceive = receiveBuffer.Concat(temp).ToArray();
                                        receiveBuffer = tempReceive;
                                    }
                                    // Check if this frame is the end of the message
                                    if (receiveResult.EndOfMessage) receivedFinalFrame = true;
                                }

                                if (receiveResult.MessageType == WebSocketMessageType.Close)
                                    await webSocket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
                                else if (receiveResult.MessageType == WebSocketMessageType.Text)
                                    await webSocket.CloseAsync(WebSocketCloseStatus.InvalidMessageType, "Cannot accept text frame", CancellationToken.None);
                                else
                                {
                                    message = new WebSocketMessage(receiveBuffer);

                                    index = GetEGMIndex(ipAddress, hostId, egmId);

                                    if (index < host.Count && host.ContainsKey(index))
                                    {
                                        host[index].QueueFull = (mainForm.InboundQueueSize > 0 && mainForm.Queue.Count >= mainForm.InboundQueueSize);
                                        // Add space filler to inbound queue
                                        if (!host[index].QueueFull)
                                            mainForm.Queue.Add(new QueueItem());

                                        // Process the message
                                        host[index].WebSocketMsgReceive(message, webSocket, egmId);
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            if (e != null)
                            {
                                if (e.InnerException != null)
                                {
                                    if (e.InnerException.GetType().Equals(typeof(System.Net.HttpListenerException)))
                                    {
                                        if (webSocket != null)
                                            await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
                                        Console.WriteLine("WebSocket client disconnected");
                                    }
                                    else
                                        MessageBox.Show(e.Message + "\n\n" + e.StackTrace + "\n\n" + e.InnerException, e.GetType().ToString());
                                }
                            }
                        }
                        finally
                        {
                            if (webSocket != null)
                            {
                                webSocket.Dispose();
                                httpListener.BeginGetContext(RetrieveIncomingRequest, httpListener);
                            }
                        }
                    }
                    // Http
                    else if (httpRequest.InputStream != null && httpRequest.RemoteEndPoint != null)
                    {
                        // Read in the message
                        using (var sr = new StreamReader(httpRequest.InputStream, httpRequest.ContentEncoding))
                        {
                            string msg = sr.ReadToEnd();

                            // Find the hostId in the message
                            var match = System.Text.RegularExpressions.Regex.Match(
                                msg, "hostId=\"+(\\d+)\"", System.Text.RegularExpressions.RegexOptions.Compiled);
                            if (match.Success)
                                hostId = match.Groups[1].Value;

                            index = GetEGMIndex(ipAddress, hostId, egmId);

                            if (index < host.Count && host.ContainsKey(index))
                            {
                                host[index].QueueFull = (mainForm.InboundQueueSize > 0 && mainForm.Queue.Count >= mainForm.InboundQueueSize);
                                // Add space filler to inbound queue
                                if (!host[index].QueueFull)
                                    mainForm.Queue.Add(new QueueItem());

                                // Process the message
                                host[index].ServerReceive(msg, httpResponse);
                            }
                        }
                    }
                    if (httpListener != null)
                        httpListener.BeginGetContext(RetrieveIncomingRequest, httpListener);
                }
            }
            catch (HttpListenerException e)
            {
                string err = e.Message;
            }
            catch (Exception e)
            {
                if (!errorFlag)
                {
                    errorFlag = true;
                    System.Windows.Forms.MessageBox.Show("An error has occurred processing incoming messages.\n\n"
                        + "If you notice that all communications have ceased, please restart the G2S Host Simulator "
                        + "and ask the owner listed in the About popup to review the error logs.",
                        "Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);

                    // Log the stack trace and clear the placeholder queue item if an error occurred
                    try {
                        string simVersion = "";
                        try {
                            // Get the simulator
                            // from settings if available
                            if (Properties.Settings.Default.Properties.Cast<SettingsProperty>().Any(prop => prop.Name == "UsingVersion")) {
                                simVersion = Properties.Settings.Default.UsingVersion;
                            }
                            // Get the simulator version from the simulator directly if this is an older sim version
                            else {
                                Helper hForVersion = new Helper();
                                Type tForVersion = hForVersion.GetType();
                                simVersion = System.Reflection.Assembly.GetAssembly(tForVersion).GetName().Version.ToString();
                            }
                        } catch (Exception) { }

                        if (!File.Exists(LogFileLocation)) {
                            File.Create(LogFileLocation);
                        }
                        using (StreamWriter sw = File.AppendText(LogFileLocation)) {
                            sw.WriteLine("{0}\t{1}", DateTime.Now, simVersion);
                            sw.WriteLine("egmIp: {0}\thostId: {1}", ipAddress, (hostId == "" ? "-" : hostId));
                            sw.WriteLine("index: {0}\thost.Count: {1}", index, host.Count);
                            string temp = "egmIndex: ";
                            for (int i = 0; i < EgmIndex.Count; i++) {
                                temp += string.Format("\t{0}: {1}, {2}", i, EgmIndex[i][0], (EgmIndex[i][1] == "" ? "-" : EgmIndex[i][1]));
                            }
                            sw.WriteLine(temp);
                            sw.WriteLine();
                            sw.WriteLine(e.Message);
                            sw.WriteLine(e.StackTrace);
                            sw.WriteLine();
                            sw.WriteLine();
                        }
                    } catch (Exception) { }
                }

                if (mainForm.Queue.Count > 0) {
                    mainForm.Queue.RemoveAt(mainForm.Queue.Count - 1);
                }
            }
        }

        /// <summary>
        /// Gets list index of egm if exists, else create a new list item for the egm.
        /// If no host ID, set index to 0
        /// </summary>
        /// <param name="ipAddress"></param>
        /// <param name="hostId"></param>
        /// <returns></returns>
        private int GetEGMIndex(string ipAddress, string hostId, string egmId)
        {
            // Get the list index of the egm based on the ipAddress and hostId
            int index = -1;
            index = EgmIndex.FindIndex(egm => egm[0] == ipAddress && egm[1] == hostId && egm[2] == egmId);

            // For transport message with no host id, set index to the first host for processing purposes
            if (hostId == "" && EgmIndex.Count > 0)
                index = 0;

            // Create a list item for the egm if it wasn't found
            if (index == -1) {
                EgmIndex.Add(new string[] { ipAddress, hostId, egmId });
                index = EgmIndex.Count - 1;
                host.Add(index, new Host(ref mainForm, ipAddress));
            }

            return index;
        }
        #endregion Private Methods
    }
}
