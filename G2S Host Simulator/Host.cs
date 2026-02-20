using G2S_Host_Simulator.ProtocolObjects;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.WebSockets;
using System.Reflection;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

namespace G2S_Host_Simulator {
    public class Host : IDisposable {
        #region Public Fields

        /// <summary>
        /// Stores the XML message containing the optionConfig.optionList command.
        /// </summary>
        public XmlDocument OptionList { get; private set; }

        /// <summary>
        /// Stores the XML message containing the communications.descriptorList command.
        /// </summary>
        public XmlDocument DescriptorList { get; private set; }

        /// <summary>
        /// Stores the XML message containing the commConfig.commHostList command.
        /// </summary>
        public XmlDocument CommHostList { get; private set; }

        /// <summary>
        /// Dictionary of class deviceIds.
        /// </summary>
        public Dictionary<string, string[]> ClassIds { get; private set; }

        /// <summary>
        /// Dictionary of selected class deviceIds.
        /// </summary>
        public Dictionary<string, string> SelectedClassId { get; private set; }

        /// <summary>
        /// Boolean flag for message queue full.
        /// </summary>
        public bool QueueFull { get; set; }

        /// <summary>
        /// Index of current EGM.
        /// </summary>
        public int EgmIndex { set { egmIndex = value; } }

        #endregion Public Fields


        #region Private Fields

        /// <summary>
        /// Reference to the main form.
        /// </summary>
        private G2SHostSimMainForm mainForm;

        /// <summary>
        /// Server response.
        /// </summary>
        private HttpListenerResponse serverResponse;

        /// <summary>
        /// WebSocket handler for sending when using websocket transport.
        /// </summary>
        private WebSocket webSocket;

        /// <summary>
        /// Encoding Type of established websocket session
        /// </summary>
        private WebSocketMessage.EncodingType encodingType;

        /// <summary>
        /// Last received websocket message
        /// </summary>
        private WebSocketMessage lastWebSocketMessage;

        private ushort webSocketMessageIdCounter = 1;

        /// <summary>
        /// Client request.
        /// </summary>
        private HttpWebRequest clientRequest;

        /// <summary>
        /// Device ID of the device that will be used for overriding if descriptorList has not been received yet
        /// </summary>
        private string deviceId;

        /// <summary>
        /// Current communications state.
        /// </summary>
        private CommState communicationsState;

        /// <summary>
        /// Current commandId and sessionId of the EGM.
        /// </summary>
        private IdAndMsgInfo egmInfo;

        /// <summary>
        /// Current commandId and sessionId of the host.
        /// </summary>
        private IdAndMsgInfo hostInfo;

        /// <summary>
        /// G2S namespace prefix.
        /// </summary>
        private string g2SNs = "g2s";

        /// <summary>
        /// Default message encoding value.
        /// </summary>
        private string msgEncodingValue = "UTF-8";

        /// <summary>
        /// Default message encoding type.
        /// </summary>
        private string msgEncodingType = "text/xml; charset=utf-8";

        /// <summary>
        /// Indicates how many modified g2sAcks to send to the EGM, if any.
        /// </summary>
        private int modifiedG2SAck;

        /// <summary>
        /// The errorCode and errorText to send to the EGM in the g2sAck, when sending modified g2sAcks
        /// </summary>
        private string eCode, eText;

        /// <summary>
        /// Licensing payload instance.
        /// </summary>
        private LicensePayload payload = new LicensePayload();

        /// <summary>
        /// Repeat commandId when host sends MSX006.
        /// </summary>
        private bool msx006;

        /// <summary>
        /// Flag to get gamePlay themes.
        /// </summary>
        private bool boolGamePlayThemes;

        /// <summary>
        /// List of gamePlay denoms available for a gamePlay device.
        /// </summary>
        private Dictionary<string, string[]> gamePlayDenoms = new Dictionary<string, string[]>();

        /// <summary>
        /// EGM ID, HOST ID, and the http location of the EGM.
        /// </summary>
        private string egmIP, egmLocation;

        /// <summary>
        /// Index of the EGM.
        /// </summary>
        private int egmIndex;

        /// <summary>
        /// List of exceptions generated during use.
        /// </summary>
        private List<string> thrownException = new List<string>();

        /// <summary>
        /// Instance of ProtocolImplemented.
        /// </summary>
        private readonly ProtocolImplemented classesImplemented;

        /// <summary>
        /// SSL Certificate
        /// </summary>
        private readonly X509Certificate2Collection sslCert;


        /// <summary>
        /// Communications state.
        /// </summary>
        private enum CommState {
            /// <summary>
            /// Opening state.
            /// </summary>
            Opening,

            /// <summary>
            /// Sync state.
            /// </summary>
            Sync,

            /// <summary>
            /// OnLine state.
            /// </summary>
            OnLine,

            /// <summary>
            /// Closed state.
            /// </summary>
            Closed
        }

        /// <summary>
        /// Data struct to hold Id, commandId, and sessionId.
        /// </summary>
        public struct IdAndMsgInfo {
            /// <summary>
            /// Object Id.
            /// </summary>
            public string Id;

            /// <summary>
            /// commandId.
            /// </summary>
            public int CommandId;

            /// <summary>
            /// sessionId.
            /// </summary>
            public int SessionId;
        }

        #endregion Private Fields

        #region Constants

        /// <summary>
        /// SOAP message namespace.
        /// </summary>
        private const string G2SNsUri = "http://www.gamingstandards.com/wsdl/g2s/v1.0";

        /// <summary>
        /// G2S message namespace.
        /// </summary>
        private const string G2SNsUri2 = "http://www.gamingstandards.com/g2s/schemas/v1.0.3";

        /// <summary>
        /// WS message namespace.
        /// </summary>
        private const string WSNsUri = "http://www.gamingstandards.com/xpt/schemas/websockets";

        /// <summary>
        /// DateTime format for messages.
        /// </summary>
        private const string DateTimeFormat = "yyyy-MM-dd'T'HH:mm:ssZ";

        /// <summary>
        /// Array of host howned devices.
        /// </summary>
        private string[] hostOwnedDevice;

        #endregion Constants

        #region Public Methods

        /// <summary>
        /// Initializes the object.
        /// </summary>
        /// <param name="formRef">Reference to the main form.</param>
        /// <param name="egmIp">IP address of the EGM.</param>
        public Host(ref G2SHostSimMainForm formRef, string egmIp)
        {
            classesImplemented = ProtocolImplemented.Instance;
            mainForm = formRef;
            egmIP = egmIp;

            egmInfo.Id = "";
            hostInfo.Id = "";
            egmIndex = -1;
            communicationsState = CommState.Closed;
            hostInfo.CommandId = 0;
            hostInfo.SessionId = 10000;

            modifiedG2SAck = 0;
            ClassIds = new Dictionary<string, string[]>();
            SelectedClassId = new Dictionary<string, string>();
            hostOwnedDevice = classesImplemented.GetHostOwnedDevices(false);
            QueueFull = false;
            if (mainForm.Queue == null)
            {
                mainForm.Queue = new List<QueueItem>();
            }

            // SSL Security Certificate
            if (Properties.Settings.Default.chkUsingSSL)
            {
                // Initialize SSL Certificate
                string certThumbPrint = Properties.Settings.Default.certificateThumbprint;
                X509Store certStore = new X509Store(StoreName.My, StoreLocation.LocalMachine);

                // Try to open the store.
                certStore.Open(OpenFlags.ReadOnly);

                // Find the certificate that matches the thumbprint.
                sslCert = certStore.Certificates.Find(
                    X509FindType.FindByThumbprint, certThumbPrint, false);
                certStore.Close();
            }
            else
            {
                sslCert = null;
            }

            // Accept All Certificate
            ServicePointManager.ServerCertificateValidationCallback = (s, cert, chain, ssl) => true;
        }

        /// <summary>
        /// Destructor - releases the references.
        /// </summary>
        public void Dispose() {
            try {
                if (serverResponse != null) {
                    serverResponse.Close();
                }
            } catch (Exception) { }
        }

        /// <summary>
        /// Receive websocket message, retain reference to websocket and last message and pass message to serverreceive method to process.
        /// </summary>
        /// <param name="wsMsg"></param>
        /// <param name="ws"></param>
        public void WebSocketMsgReceive(WebSocketMessage wsMsg, WebSocket ws, string egmId)
        {
            if ((webSocket == null) || (webSocket?.State != WebSocketState.Open))
            {
                webSocket = ws;
                encodingType = wsMsg.MsgEncoding;
            }
            XDocument xMsg = new XDocument();
            try
            {
                xMsg = XDocument.Parse(wsMsg.Message);

                // Transport Error
                if (xMsg.Root.Name.LocalName.Contains("gsaTransportError"))
                {
                    Console.WriteLine(xMsg.ToString());

                    mainForm.AddToG2SMessagesListView(egmIndex, "gsaTransportError." + xMsg.Root.Attribute(XNamespace.Get(WSNsUri) + "errorCode").Value, "", "", "", "Received", DateTime.UtcNow.ToString(DateTimeFormat), wsMsg.Message);

                    try
                    {
                        mainForm.AddToErrorsListView(egmIndex, xMsg.Root.Attribute(XNamespace.Get(WSNsUri) + "errorCode").Value, xMsg.Root.Attribute(XNamespace.Get(WSNsUri) + "errorText").Value, DateTime.UtcNow.ToString(DateTimeFormat), wsMsg.Message);
                    }
                    catch
                    {
                        mainForm.AddToErrorsListView(egmIndex, xMsg.Root.Attribute(XNamespace.Get(WSNsUri) + "errorCode").Value, "<errorText not found>", DateTime.UtcNow.ToString(DateTimeFormat), wsMsg.Message);
                    }
                }
                // Request / Response
                else
                {
                    lastWebSocketMessage = wsMsg;
                    ServerReceive(wsMsg.Message, null);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        /// <summary>
        /// Extracts the G2S XML message from the whole message. If the SOAP envelope does not contain a G2S message it discards it/returns.
        /// If the SOAP envelope or the XML G2S message contains malformed XML this function responds with g2sAck with appropriate error message.
        /// On the first message received it adds the EGM to the Connected EGMs list of the main form and sets the device IDs for all
        /// classes supported by the application to equal the host ID.
        /// If the egmId or the hostId of the received message doesn't match the egmId or hostId then this function sends g2sAck with the appropriate error message.
        /// While the communications is in the closed state this function sends g2sAck with the communications not online error message.
        /// If the commands received are not in the correct command ID order this function sends g2sAck with error message.
        /// If the message passed the above mentioned tests this function sends a user selected g2sAck (from the g2sAck tab of the main form) if any,
        /// or a g2sAck message with no errors, displays the message in the Transactions list, and then passes the command to the ApplicationLevel function.
        /// </summary>
        /// <param name="receivedMsg">'SOAP envelope + G2S XML message' received on the server port of the host when using SOAP transport. 'G2S XML message' only when using WebSocket</param>
        /// <param name="response">Reference to the HttpListenerResponse used for sending g2sAck to the EGM.</param>
        /// <param name="ws"></param>
        public void ServerReceive(string receivedMsg, HttpListenerResponse response)
        {
            if (response != null) serverResponse = response;

            var xmlEnv = new XmlDocument();
            var xmlMsg = new XmlDocument();

            if (mainForm.Queue.Count == 0)
                mainForm.Queue.Add(new QueueItem());
            
            QueueItem q = mainForm.Queue.FindLast(p => p.commandId == 0 && p.sessionId == 0);

            try
            {
                // Extract G2S Message from soap envelope if required
                if ((webSocket == null) || (!Properties.Settings.Default.sendGsaTransportOptions))
                {
                    // SOAP
                    try
                    {
                        xmlEnv.LoadXml(receivedMsg);
                    }
                    // The message is encoded in an unexpected format, such as transitioning from RadBlue to host sim
                    catch (Exception)
                    {
                        ServerSend(CreateG2SAckMsg("G2S_MSX003", "Communications Not Online"), "G2S_MSX003");
                        RemoveQueueItem(q);
                        return;
                    }

                    // The EGM sends an envelope with only <g2s:g2sTransportReqVersion>1.0</g2s:g2sTransportReqVersion> in the body before commsOnLine
                    if (xmlEnv.GetElementsByTagName("g2sRequest", G2SNsUri).Count == 0)
                    {
                        // Send a SOAP envelope wrapped transport response to the EGM
                        SendEncodedG2SAck(WrapSoapEnvelope(SecurityElement.Escape("<g2s:g2sTransportResp><g2s:option>NO_GZIP</g2s:option></g2s:g2sTransportResp>")));
                        RemoveQueueItem(q);
                        return;
                    }

                    // Remove the envelope and load the message
                    string xFile = xmlEnv.GetElementsByTagName("g2sRequest", G2SNsUri)[1].InnerText;
                    xmlMsg.LoadXml(xFile);
                }
                //Web Socket
                else
                { 
                    xmlMsg.LoadXml(receivedMsg);
                }

                GetG2SPrefix(xmlMsg);

                #region No current EGM
                if (egmInfo.Id != "" && hostInfo.Id != "")
                {
                    egmIndex = mainForm.GetEgmHostIndex(egmInfo.Id, hostInfo.Id);
                }

                // check if egmId is empty or EGM list are empty
                if (egmInfo.Id == "" || egmIndex == -1)
                {
                    bool addNewEgmHost = true;
                    // first message received from the egm
                    egmInfo.Id = xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].Attributes["egmId", G2SNsUri2].Value;

                    // hostId override from "requests' attributes" tab
                    if (mainForm.HostIdOverride == null)
                    {
                        hostInfo.Id = xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].Attributes["hostId", G2SNsUri2].Value;
                        // Validate the EGMHostItem exists
                        if (egmIndex > -1)
                        {
                            addNewEgmHost = !mainForm.CheckEgmHostId(egmIndex, hostInfo.Id);
                        }
                        else
                        {
                            egmIndex = mainForm.GetEgmHostIndex(egmInfo.Id, hostInfo.Id);
                            addNewEgmHost = (egmIndex == -1);
                        }
                    }
                    else
                    {
                        hostInfo.Id = mainForm.HostIdOverride;
                    }

                    foreach (string className in classesImplemented.GetClassNames())
                    {
                        ClassIds.Add(className, new[] { hostInfo.Id });
                        if (!SelectedClassId.ContainsKey(className))
                        {
                            SelectedClassId.Add(className, hostOwnedDevice.Contains(className) ? hostInfo.Id : "1");
                        }
                    }
                    if (addNewEgmHost)
                    {
                        egmIndex = mainForm.AddEgm(egmInfo.Id, egmIP, hostInfo.Id, DateTime.Now.ToString(), this);
                    }
                }
                #endregion No current EGM

                #region reconnected EGM

                if (ClassIds.Count == 0 || SelectedClassId.Count == 0)
                {
                    foreach (var key in classesImplemented.GetClassNames())
                    {
                        if (!ClassIds.ContainsKey(key))
                        {
                            ClassIds.Add(key, new[] { hostInfo.Id });
                        }
                        if (!SelectedClassId.ContainsKey(key))
                        {
                            SelectedClassId.Add(key, hostOwnedDevice.Contains(key) ? hostInfo.Id : "1");
                        }
                    }
                }
                #endregion reconnected EGM

                XmlNodeList msgList = xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes;
                foreach (XmlNode msgNodeTemp in msgList)
                {
                    string msgClass = msgNodeTemp.Name;
                    string msgCommand = msgNodeTemp.HasChildNodes ? msgNodeTemp.ChildNodes[0].Name : "";
                    string msgDeviceId = msgNodeTemp.Attributes["deviceId", G2SNsUri2] != null ? msgNodeTemp.Attributes["deviceId", G2SNsUri2].Value : "";
                    string msgCommandId = msgNodeTemp.Attributes["commandId", G2SNsUri2] != null ? msgNodeTemp.Attributes["commandId", G2SNsUri2].Value : "";
                    string msgSessionId = msgNodeTemp.Attributes["sessionId", G2SNsUri2] != null ? msgNodeTemp.Attributes["sessionId", G2SNsUri2].Value : "0";
                    string msgDateTime = msgNodeTemp.Attributes["dateTime", G2SNsUri2].Value;
                    string msgRetry = msgNodeTemp.Attributes["sessionRetry", G2SNsUri2] != null ? msgNodeTemp.Attributes["sessionRetry", G2SNsUri2].Value : "false";

                    // If inbound queue is full, send an error message and exit
                    if (QueueFull) {
                        mainForm.AddToG2SMessagesListView(egmIndex, mainForm.StripNamespaces(msgClass, "", ":") + "." + mainForm.StripNamespaces(msgCommand, "", ":"),
                            msgDeviceId, msgCommandId, msgSessionId, "Received", msgDateTime, receivedMsg);
                        ServerSend(CreateG2SAckMsg("G2S_MSX006", "Inbound Command Queue Full"), "G2S_MSX006");
                        mainForm.AddToErrorsListView(egmIndex, "G2S_MXS006", "(host) Inbound Command Queue Full", msgDateTime, receivedMsg);
                        msx006 = true;
                        return;
                    }

                    // Update command to inbound queue
                    if (q != null)
                    {
                        q.commandId = Convert.ToInt32(msgCommandId);
                        q.sessionId = Convert.ToInt32(msgSessionId);
                        q.command = msgClass + "." + msgCommand;
                    }

                    #region validate hostId and egmId
                    if (hostInfo.Id != xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].Attributes["hostId", G2SNsUri2].Value) {
                        // if commsOnLine, update hostId
                        if (xmlMsg.GetElementsByTagName("commsOnLine", G2SNsUri2).Count == 1)
                        {
                            hostInfo.Id = xmlMsg.GetElementsByTagName("communications", G2SNsUri2)[0].Attributes["deviceId", G2SNsUri2].Value;
                            ClassIds.Clear();
                            SelectedClassId.Clear();
                            foreach (var className in classesImplemented.GetClassNames())
                            {
                                if (!ClassIds.ContainsKey(className))
                                {
                                    ClassIds.Add(className, new[] { Array.IndexOf(hostOwnedDevice, className) > -1 ? hostInfo.Id : "1" });
                                }
                                // If a host device, select the current host's device, otherwise select the first indexed deviceId
                                if (!SelectedClassId.ContainsKey(className))
                                {
                                    SelectedClassId.Add(className, Array.IndexOf(hostOwnedDevice, className) > -1
                                        ? ClassIds[className][Array.IndexOf(ClassIds[className], hostInfo.Id)]
                                        : SelectedClassId[className] = ClassIds[className][0]);
                                }
                            }
                        }
                        // hostId doesn't match, send MSX001 error
                        else
                        {
                            mainForm.AddToG2SMessagesListView(egmIndex, mainForm.StripNamespaces(msgClass, "", ":") + "." + mainForm.StripNamespaces(msgCommand, "", ":"),
                                msgDeviceId, msgCommandId, msgSessionId, "Received", msgDateTime, receivedMsg);
                            ServerSend(CreateG2SAckMsg("G2S_MSX001", "Incorrect hostId Specified"), "G2S_MSX001");
                            RemoveQueueItem(q);
                            return;
                        }
                    }
                    if (egmInfo.Id != xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].Attributes["egmId", G2SNsUri2].Value) {
                        mainForm.AddToG2SMessagesListView(egmIndex, mainForm.StripNamespaces(msgClass, "", ":") + "." + mainForm.StripNamespaces(msgCommand, "", ":"),
                            msgDeviceId, msgCommandId, msgSessionId, "Received", msgDateTime, receivedMsg);
                        ServerSend(CreateG2SAckMsg("G2S_MSX002", "Incorrect egmId Specified"), "G2S_MSX002");
                        RemoveQueueItem(q);
                        return;
                    }
                    #endregion

                    #region communicationsState=closed
                    if (communicationsState == CommState.Closed && xmlMsg.GetElementsByTagName("commsOnLine", G2SNsUri2).Count != 1) {
                        mainForm.AddToG2SMessagesListView(egmIndex, mainForm.StripNamespaces(msgClass, "", ":") + "." + mainForm.StripNamespaces(msgCommand, "", ":"),
                            msgDeviceId, msgCommandId, msgSessionId, "Received", msgDateTime, receivedMsg);
                        ServerSend(CreateG2SAckMsg("G2S_MSX003", "Communications Not Online"), "G2S_MSX003");
                        RemoveQueueItem(q);
                        return;
                    }
                    #endregion

                    #region validate commandId order
                    bool g2SAckSent = false;
                    int i;
                    int.TryParse(msgCommandId, out i);
                    // If g2sAcks are turned off, this may be a retry, decrement the expected egmCommandId just in case
                    if (!mainForm.CheckBoxSendG2SAck)
                    {
                        //--egmInfo.CommandId;
                    }
                    if ((communicationsState != CommState.Closed) && ((++egmInfo.CommandId) != i) && (mainForm.CheckBoxValidateCommandIds == true))

                    {
                        if (xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].ChildNodes.Count > 0)
                        {
                            mainForm.AddToG2SMessagesListView(egmIndex, mainForm.StripNamespaces(msgClass, "", ":") + "." + mainForm.StripNamespaces(msgCommand, "", ":"),
                                msgDeviceId, msgCommandId, msgSessionId, "Received", msgDateTime, receivedMsg);
                        }
                        if (modifiedG2SAck-- > 0)
                        {
                            if (eCode.Contains("APX"))
                                ServerSend(CreateG2SAckClassMsg(eCode, eText, msgClass, msgCommandId, msgDeviceId, msgSessionId), eCode);
                            else ServerSend(CreateG2SAckMsg(eCode, eText), eCode);
                            mainForm.G2SAckDecrement();
                            g2SAckSent = true;
                            msx006 = eCode.Contains("MSX006");
                        }
                        else
                        {
                            if (msgClass + msgCommand == g2SNs + ":communications" + g2SNs + ":commsOnLine")
                            {
                                ServerSend(CreateG2SAckMsg("", ""), "");
                                ApplicationLevel(xmlMsg, receivedMsg);
                                RemoveQueueItem(q);
                                return;
                            }
                            if (egmInfo.CommandId <= i || msx006)
                            {
                                egmInfo.CommandId = i;
                                msx006 = false;
                            }
                            else if (msgRetry != "true")
                            {
                                ServerSend(CreateG2SAckMsg("G2S_MSX007", "Commands Not In commandId Order"), "G2S_MSX007");
                                g2SAckSent = true;
                            }
                        }
                    }
                    #endregion

                    #region message valid at the message level
                    // if no command and class errorCode doesn't exist

                    // if message == spc.commitSpcLevelAdjustment - the prefixNS could be either ns1 or igtRemoteAdjust.  Use the same prefixNS as the received message for the spcAdjustLevelAck
                    // <ns1:adjustedLevel ns1:adjustedLevelAmt="1000" ns1:levelId="0"/>
                    if (xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].ChildNodes.Count > 0
                        && xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].Attributes["errorCode", G2SNsUri2] == null)
                    {
                        // command response
                        mainForm.AddToG2SMessagesListView(egmIndex, mainForm.StripNamespaces(msgClass, "", ":") + "." + mainForm.StripNamespaces(msgCommand, "", ":"),
                            msgDeviceId, msgCommandId, msgSessionId, "Received", msgDateTime, receivedMsg);

                        if (modifiedG2SAck-- > 0)
                        {
                            if (!g2SAckSent)
                            {
                                if (eCode.Contains("APX"))
                                    ServerSend(CreateG2SAckClassMsg(eCode, eText, msgClass, msgCommandId, msgDeviceId, msgSessionId), eCode);
                                else ServerSend(CreateG2SAckMsg(eCode, eText), eCode);
                            }
                            mainForm.G2SAckDecrement();
                            mainForm.AddToErrorsListView(egmIndex, eCode, "(host) " + eText, msgDateTime, receivedMsg);
                            if (eCode.Contains("MSX006"))
                            {
                                msx006 = true;
                            }
                        }
                        else
                        {
                            if (!g2SAckSent)
                            {
                                ServerSend(CreateG2SAckMsg("", ""), "");
                            }
                            // Process message
                            ApplicationLevel(xmlMsg, receivedMsg);
                        }
                    }
                    else
                    { // error response
                        mainForm.AddToG2SMessagesListView(egmIndex,
                            mainForm.StripNamespaces(msgClass, "", ":") + "." + xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].Attributes["errorCode", G2SNsUri2].Value,
                            msgDeviceId, msgCommandId, msgSessionId, "Received", msgDateTime, receivedMsg);

                        try
                        {
                            mainForm.AddToErrorsListView(egmIndex,
                              xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].Attributes["errorCode", G2SNsUri2].Value,
                              xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].Attributes["errorText", G2SNsUri2].Value,
                              msgDateTime, receivedMsg);
                            if (!g2SAckSent)
                            {
                                ServerSend(CreateG2SAckMsg("", ""), "");
                            }
                        }
                        catch
                        {
                            mainForm.AddToErrorsListView(egmIndex,
                                xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].Attributes["errorCode", G2SNsUri2].Value,
                                "<errorText not found>", msgDateTime, receivedMsg);
                            if (!g2SAckSent)
                            {
                                ServerSend(CreateG2SAckMsg("", ""), "");
                            }
                        }
                    }

                    // Remove command from queue
                    RemoveQueueItem(q);
                    #endregion
                }
            } catch (XmlException e)
            {
                if (!thrownException.Contains(e.GetType().ToString()))
                {
                    thrownException.Add(e.GetType().ToString());
                    MessageBox.Show(e.Message + "\n\nLine Number: " + e.LineNumber + "\n\n" + e.StackTrace + "\n\n" + e.InnerException, e.GetType().ToString());
                }
                mainForm.AddToG2SMessagesListView(egmIndex, "unknown.unknown", "", (++egmInfo.CommandId).ToString(), (++egmInfo.SessionId).ToString(), "Received", DateTime.UtcNow.ToString(DateTimeFormat), receivedMsg);
                ServerSend(CreateG2SAckMsg("G2S_MSX004", "Incomplete/Malformed XML"), "G2S_MSX004");
                RemoveQueueItem(q);
            }
        }

        /// <summary>
        /// Sends the commands to the EGM as a request, in one message, sent from the client port of the host.
        /// If the 'Send command to EGM's client port as well' is checked in the main form (main tab),
        /// it sends the commands from the server port of the host, as well.
        /// </summary>
        /// @Nic Herndon
        /// <param name="cls">List of class names (e.g., communications, communications).</param>
        /// <param name="cmd">List of command names (e.g., setKeepAlive, keepAlive).</param>
        /// <param name="command">List with the expanded commands (e.g., 
        ///     <![CDATA[
        ///     <communications><setKeepAlive interval="175000" /></communications>
        ///     <communications><keepAlive /></communications>).
        /// ]]>
        /// </param>
        /// <param name="namespaces"></param>
        /// <param name="multicastId"></param>
        public void SendCmd(List<string> cls, List<string> cmd, List<string> command, List<string> namespaces, string multicastId)
        {
            List<string> cid = new List<string>();
            List<string> newCmdList = new List<string>();

            string sid = (++hostInfo.SessionId).ToString();
            string msgOpen = "<?xml version=\"1.0\" encoding=\"" + msgEncodingValue + "\"?><g2s:g2sMessage";
            string msgClose = ""; string msg = "";

            msgOpen = namespaces.Aggregate(msgOpen, (current, ns) => current + (" " + ns));

            if (cls[0].Contains("Multicast"))
                msgClose += ">\n<g2s:g2sMulticast g2s:hostId=\"" + hostInfo.Id + "\" g2s:multicastId=\"" + multicastId +
                       "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(DateTimeFormat) + "\">\n";
            else
                msgClose += ">\n<g2s:g2sBody g2s:hostId=\"" + hostInfo.Id + "\" g2s:egmId=\"" + egmInfo.Id + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(DateTimeFormat) + "\">\n";
            msg = msgOpen + msgClose;

            for (int i = 0; i < cls.Count; i++)
            {
                newCmdList.Add(msgOpen + msgClose);

                // remove any new namespace prefixes from classes and commands
                cls[i] = mainForm.StripNamespaces(cls[i], "<", ":");
                cmd[i] = mainForm.StripNamespaces(cmd[i], "<", ":");

                try
                {
                    cid.Add((++hostInfo.CommandId).ToString());

                    if (cls[i].Contains("Multicast"))
                        command[i] = command[i].Insert(command[i].IndexOf(">"), " g2s:dateTime=\"" + DateTime.UtcNow.ToString(DateTimeFormat) + "\" g2s:commandId=\"" + cid[i] + "\"");
                    else
                    {
                        if (SelectedClassId != null && SelectedClassId.Count > 0)
                        {
                            string cmdDevId = "1";
                            if (i < cls.Count && SelectedClassId.ContainsKey(cls[i]))
                            {
                                cmdDevId = (SelectedClassId[cls[i]].Contains(" "))
                                    ? SelectedClassId[cls[i]].Split(' ')[0]
                                    : SelectedClassId[cls[i]];
                            }

                            if (!command[i].Contains("deviceId=") ||
                               command[i].IndexOf("deviceId=") > command[i].IndexOf(">"))
                                command[i] = command[i].Insert(command[i].IndexOf(">"), " g2s:deviceId=\"" + cmdDevId + "\"");
                            command[i] = command[i].Insert(command[i].IndexOf(">"), " g2s:dateTime=\"" + DateTime.UtcNow.ToString(DateTimeFormat) + "\" g2s:commandId=\"" + cid[i] + "\" g2s:sessionId=\"" + sid + "\"");

                            if (mainForm.ComboBoxSessionType != "[don't include]")
                            {
                                var sessionType = (mainForm.ComboBoxSessionType == "G2S_request" &&
                                                   classesImplemented.IsHostNotification(cls[i], cmd[i]))
                                    ? "G2S_notification"
                                    : mainForm.ComboBoxSessionType;
                                command[i] = command[i].Insert(command[i].IndexOf(">"), " g2s:sessionType=\"" + sessionType + "\"");
                            }
                            if (mainForm.ComboBoxSessionRetry != "[don't include]")
                                command[i] = command[i].Insert(command[i].IndexOf(">"), " g2s:sessionRetry=\"" + mainForm.ComboBoxSessionRetry + "\"");
                            if (mainForm.ComboBoxSessionMore != "[don't include]")
                                command[i] = command[i].Insert(command[i].IndexOf(">"), " g2s:sessionMore=\"" + mainForm.ComboBoxSessionMore + "\"");
                            if (mainForm.TextBoxTimeToLive != "")
                                command[i] = command[i].Insert(command[i].IndexOf(">"), " g2s:timeToLive=\"" + mainForm.TextBoxTimeToLive + "\"");
                        }
                    }

                    msg += command[i];
                     newCmdList[i] += command[i];
                   if (msg.Contains("g2sMulticast"))
                        newCmdList[i] += "\n</g2s:g2sMulticast>\n</g2s:g2sMessage>";
                    else
                        newCmdList[i] += "\n</g2s:g2sBody>\n</g2s:g2sMessage>";
                }
                catch (Exception exc)
                {
                    if (!thrownException.Contains(exc.GetType().ToString()))
                    {
                        thrownException.Add(exc.GetType().ToString());
                        //MessageBox.Show(command[i] + '\n' + '\n' + exc.ToString(), "Error", MessageBoxButtons.OK);
                    }
                }
            }

            if (msg.Contains("g2sMulticast"))
                msg += "\n</g2s:g2sMulticast>\n</g2s:g2sMessage>";
            else
                msg += "\n</g2s:g2sBody>\n</g2s:g2sMessage>";

            ClientSendMultipleCommandsRequest(cls, cmd, cid, sid, msg, newCmdList);
            if (SelectedClassId == null || SelectedClassId.Count == 0)
            {
                MessageBox.Show("The deviceId list is missing for the selected EGM. If you changed ports, please wait for the EGM to reconnect.",
                    "No current deviceIds", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (mainForm != null && mainForm.SendCmd2ClientCheckBox.Checked)
                ServerSendCmd(msg);
        }

        /// <summary>
        /// Sends the raw text to the EGM as a request, sent from the client port of the host.
        /// </summary>
        /// @Nic Herndon
        /// <param name="command">The command to send.</param>
        public void sendRaw(string command) {
            int cmdId, sessionId;
            string cmdFind = "commandId=\"";
            string sessionFind = "sessionId=\"";
            XmlDocument xmlMsg = new XmlDocument();
            string msgClass = "raw";
            string msgCommand = "raw";

            try {
                xmlMsg.LoadXml(command);
                if (xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].HasChildNodes) {
                    msgClass = "(raw) " + xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].Name;
                    msgCommand = xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].HasChildNodes ? xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].ChildNodes[0].Name : "raw";
                }
            } catch { }

            // Get raw commandId if greater than current hostCommandId
            int startLoc = command.IndexOf(cmdFind) + cmdFind.Length;
            int endLoc = command.IndexOf("\"", startLoc);
            int.TryParse(command.Substring(startLoc, endLoc - startLoc), out cmdId);
            if (cmdId > hostInfo.CommandId) {
                hostInfo.CommandId = cmdId;
            }

            // Get raw sessionId if greater than current hostSessionId
            startLoc = command.IndexOf(sessionFind) + sessionFind.Length;
            endLoc = command.IndexOf("\"", startLoc);
            int.TryParse(command.Substring(startLoc, endLoc - startLoc), out sessionId);
            ++hostInfo.SessionId;
            if (sessionId > hostInfo.SessionId) {
                hostInfo.SessionId = sessionId;
            }

            // Send command
            ClientSendRequest(msgClass, msgCommand, (hostInfo.SessionId).ToString(), command);
        }

        /// <summary>
        /// Send a raw SOAP message.
        /// </summary>
        /// <param name="command">The message to send.</param>
        public void SendRawSoapClassCommand(string command) {
            var xmlMsg = new XmlDocument();
            string msgClass = "raw";
            string msgCommand = "raw";
            string devId = "";
            string cmdId = "raw";
            string sessId = "raw";
            try {
                xmlMsg.LoadXml(command);
                if (xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].HasChildNodes) {
                    msgClass = xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].Name;
                    if (xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].HasChildNodes) {
                        XmlNode xnode = xmlMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].ChildNodes[0];
                        msgCommand = xnode.Name;
                        devId = xnode.Attributes["deviceId"] == null ? "" : xnode.Attributes["deviceId"].Value;
                        cmdId = xnode.Attributes["commandId"] == null ? "raw" : xnode.Attributes["commandId"].Value;
                        sessId = xnode.Attributes["sessionId"] == null ? "raw" : xnode.Attributes["sessionId"].Value;
                    }
                }
            } catch { }
            mainForm.AddToG2SMessagesListView(egmIndex, "raw (" + msgClass + "." + msgCommand + ")", devId, cmdId, sessId, "Sent", DateTime.UtcNow.ToString(DateTimeFormat), command);
            SendEncodedMessage(command);
        }

        /// <summary>
        /// Send a raw g2sAck message.
        /// </summary>
        /// <param name="msg">The message to send.</param>
        public void SendRawG2SAck(string msg)
        {
            if (mainForm != null)
                mainForm.AddToG2SMessagesListView(egmIndex, "raw(g2sAck)", "", "", "", "Sent", DateTime.UtcNow.ToString(DateTimeFormat), msg);
            SendEncodedG2SAck(msg);
        }

        /// <summary>
        /// When the user selects in the g2sAck tab an EGM, an error code and how many times the modified g2sAck to be sent
        /// it sets the errorCode, errorText of the following g2sAck to be sent to the EGM.
        /// </summary>
        /// <param name="errorCode">Error code to be placed in the g2sAck.</param>
        /// <param name="errorText">Error text to be placed in the g2sAck.</param>
        /// <param name="g2SAcks">Number of modified g2sAck to be sent to the EGM.</param>
        public void G2SAck(string errorCode, string errorText, int g2SAcks) {
            eCode = errorCode;
            eText = errorText;
            modifiedG2SAck = g2SAcks;
        }


        /// <summary>
        /// Resends the messages to the EGM by:
        /// - removing the HTTP headers and SOAP envelopes
        /// - updating the dateTime attribute value for the g2sBody and class elements
        /// - updating the commandId
        /// - placing the updated message in a SOAP envelope
        /// - adding the HTTP header
        /// - sending the updated message
        /// It also adds the resent commands to the Transactions list on the main form.
        /// </summary>
        /// <param name="msgs">Previously sent messages - complete with HTTP headers, SOAP envelopes, and G2S XML messages.</param>
        public void ResendMessage(List<string> msgs)
        {// This hasn't been updated to send websockets?
            foreach (string msg in msgs)
            {
                List<string> cmd = new List<string>(),
                             cmdId = new List<string>();

                XmlDocument soapEnvelope = new XmlDocument();
                soapEnvelope.LoadXml(msg);

                XmlDocument g2SMessage = new XmlDocument();
                g2SMessage.LoadXml(soapEnvelope.GetElementsByTagName("g2sRequest")[1].InnerText);

                string sessionId, devId = "";
                string dateTime = DateTime.UtcNow.ToString(DateTimeFormat);

                if (g2SMessage.GetElementsByTagName("g2sBody", G2SNsUri2)[0] != null) {
                    devId = g2SMessage.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].Attributes["deviceId", G2SNsUri2] != null
                        ? g2SMessage.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].Attributes["deviceId", G2SNsUri2].Value
                        : "";
                    sessionId = g2SMessage.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[0].Attributes["sessionId", G2SNsUri2].Value;
                    g2SMessage.GetElementsByTagName("g2sBody", G2SNsUri2)[0].Attributes["dateTimeSent", G2SNsUri2].Value = dateTime;
                } else {
                    devId = g2SMessage.GetElementsByTagName(g2SNs + ":g2sMulticast")[0].Attributes["deviceId", G2SNsUri2] != null
                        ? g2SMessage.GetElementsByTagName(g2SNs + ":g2sMulticast")[0].Attributes["deviceId", G2SNsUri2].Value
                        : "";
                    sessionId = null;
                    g2SMessage.GetElementsByTagName(g2SNs + ":g2sMulticast")[0].Attributes["dateTimeSent", G2SNsUri2].Value = dateTime;
                }

                XmlNodeList classNodeList = g2SMessage.GetElementsByTagName("g2sBody", G2SNsUri2)[0] != null
                    ? g2SMessage.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes
                    : g2SMessage.GetElementsByTagName("g2sMulticast", G2SNsUri2)[0].ChildNodes;
                foreach (XmlNode cls in classNodeList)
                {
                    cls.Attributes["g2s:dateTime"].Value = dateTime;
                    cmdId.Add((++hostInfo.CommandId).ToString());
                    cls.Attributes["g2s:commandId"].Value = cmdId.Last();

                    cmd.Add(mainForm.StripNamespaces(cls.Name, "", ":") + "." + mainForm.StripNamespaces(cls.ChildNodes[0].Name, "", ":"));
                }

                soapEnvelope.GetElementsByTagName("g2sRequest")[1].InnerText = g2SMessage.OuterXml;

                try
                {
                    for (int i = 0; i < cmd.Count; i++)
                    {
                        mainForm.AddToG2SMessagesListView(egmIndex, cmd[i], devId, cmdId[i], sessionId, "Sent", dateTime, soapEnvelope.OuterXml);
                        // Send g2sMessage.OuterXml if websockets - no SOAP ENV
                        if (webSocket != null && webSocket.State == WebSocketState.Open && Properties.Settings.Default.sendGsaTransportOptions)
                            SendEncodedMessage(g2SMessage.OuterXml);
                        else SendEncodedMessage(soapEnvelope.OuterXml);
                    }
                }
                catch (Exception e)
                {
                    if (!thrownException.Contains(e.GetType().ToString()))
                    {
                        thrownException.Add(e.GetType().ToString());
                    }
                }
            }
        }

        /// <summary>
        /// Recursive function to parse the xml host response from customXMLHostResponse()
        /// - autofills data from egm request
        /// </summary>
        public void ParseHostXml(XmlNode xNodeRxd, XmlNode xNodeResult)
        {
            if (xNodeResult.NodeType == XmlNodeType.Element && xNodeResult.Attributes.Count > 0)
            {
                foreach (XmlAttribute tempAttribute in xNodeResult.Attributes)
                {
                    if (tempAttribute.Value == "autofill")
                    {
                        // communications.igtVerificationVersion
                        if (tempAttribute.LocalName == "igtVerificationVersion")
                        {
                            tempAttribute.Value = xNodeRxd.Attributes["ns1:igtVerificationVersion"] != null
                                ? xNodeRxd.Attributes["ns1:igtVerificationVersion"].Value : string.Empty;
                        }
                        // communications.igtVerificationData
                        else if (tempAttribute.LocalName == "igtVerificationData")
                        {
                            var dataAttribute = xNodeRxd.Attributes["ns1:igtComments"];
                            tempAttribute.Value = dataAttribute == null || dataAttribute.Value.Contains("Error") ? "" : DispatcherUtility.Encrypt(xNodeRxd.Attributes["ns1:igtComments"].Value);
                        }
                        // Licensing Payload autofill
                        else if (xNodeResult.Name.Contains("payload"))
                        {
                            LicensingPayloadResponse(ref xNodeRxd, ref xNodeResult);
                        }
                        // igtLicensing.licenseId
                        else if (tempAttribute.LocalName == "licenseId")
                        {
                            tempAttribute.Value = xNodeRxd.Attributes["igtLicensing:licenseId"] != null
                                ? xNodeRxd.Attributes["igtLicensing:licenseId"].Value
                                : GetLicenseId(xNodeRxd.Attributes["igtLicensing:featureId"].Value);
                        }
                        // mediaDisplay tALC vs g2sHCI namespaces[
                        else if (tempAttribute.LocalName == "instructionId")
                        {
                            tempAttribute.Value = xNodeRxd.Attributes[tempAttribute.Name.Replace("g2sHCI", "tALC")] != null
                                ? xNodeRxd.Attributes[tempAttribute.Name.Replace("g2sHCI", "tALC")].Value
                                : string.Empty;
                        }
                        // NoteAcceptor gtk:redeemNote
                        else if (tempAttribute.NamespaceURI == "http://www.gtech.com/gtk/g2sExtensions")
                        {
                            // Default value is empty
                            tempAttribute.Value = string.Empty;

                            // hostCashableAmt
                            if (tempAttribute.LocalName == "hostCashableAmt")
                            {
                                // Check for baseCashableAmt and egmCashableAmt attributes
                                if (xNodeRxd.Attributes["g2sST:baseCashableAmt"] != null &&
                                    xNodeRxd.Attributes["g2sST:egmCashableAmt"] != null)
                                {
                                    var baseCashableAmt = xNodeRxd.Attributes["g2sST:baseCashableAmt"].Value;
                                    var egmCashableAmt = xNodeRxd.Attributes["g2sST:egmCashableAmt"].Value;
                                    long baseAmt, egmAmt;
                                    // Set the response hostCashableAmt to the sum of the base and egm cashable amounts
                                    if (Int64.TryParse(baseCashableAmt, out baseAmt) &&
                                        Int64.TryParse(egmCashableAmt, out egmAmt))
                                    {
                                        tempAttribute.Value = (baseAmt + egmAmt).ToString();
                                        break;
                                    }
                                }
                            }
                            // Look for gtk prefixed attributes
                            else if (xNodeRxd.Attributes[tempAttribute.Name] != null)
                            {
                                tempAttribute.Value = xNodeRxd.Attributes[tempAttribute.Name] != null
                                    ? xNodeRxd.Attributes[tempAttribute.Name].Value
                                    : string.Empty;
                            }
                            // Assume it's under g2sST instead.
                            else
                            {
                                tempAttribute.Value = xNodeRxd.Attributes[tempAttribute.Name.Replace("gtk", "g2sST")] != null
                                    ? xNodeRxd.Attributes[tempAttribute.Name.Replace("gtk", "g2sST")].Value
                                    : string.Empty;
                            }
                        }
                        // Player Context Pre 9C AIs
                        else if (tempAttribute.Name.Contains("igtPlayerContext:") || tempAttribute.Name.Contains("igtPC:"))
                        {
                            tempAttribute.Value = xNodeRxd.Attributes[tempAttribute.Name] != null
                                ? xNodeRxd.Attributes[tempAttribute.Name].Value
                                : xNodeRxd.Attributes[tempAttribute.Name.Replace("igtPC:", "igtPlayerContext:")] != null
                                    ? xNodeRxd.Attributes[tempAttribute.Name.Replace("igtPC:", "igtPlayerContext:")].Value
                                    : string.Empty;
                        }
                        // progressive.progWinAmt and progressive.progWinValue
                        else if (tempAttribute.LocalName == "progWinAmt" || tempAttribute.LocalName == "progWinSeq")
                        {
                            tempAttribute.Value = xNodeRxd.Attributes[tempAttribute.Name.Replace("Win", "Value")] != null
                                ? xNodeRxd.Attributes[tempAttribute.Name.Replace("Win", "Value")].Value : string.Empty;
                        }
                        // voucher.validationData.validationId
                        else if (xNodeResult.ParentNode.LocalName == "validationData" && tempAttribute.LocalName == "validationId")
                        {
                            // Remove child nodes if numValidationIds is null or 0
                            if (xNodeRxd.Attributes["numValidationIds", G2SNsUri2] == null ||
                               xNodeRxd.Attributes["numValidationIds", G2SNsUri2].Value == "0")
                            {
                                xNodeResult.ParentNode.RemoveChild(xNodeResult);
                            }
                            // Add in additional validationIds to match request
                            else
                            {
                                int requestNumVouchers;
                                if (Int32.TryParse(xNodeRxd.Attributes["numValidationIds", G2SNsUri2].Value, out requestNumVouchers))
                                {
                                    long voucherNumber = 123456789012340000;
                                    xNodeResult.Attributes["validationId", G2SNsUri2].Value = voucherNumber.ToString();
                                    for (int voucherCount = 1; voucherCount < requestNumVouchers; voucherCount++)
                                    {
                                        // Add another validationId and increment it
                                        XmlNode voucherTempNode = xNodeResult.CloneNode(false);
                                        voucherTempNode.Attributes["validationId", G2SNsUri2].Value = (voucherNumber + voucherCount).ToString();
                                        xNodeResult.ParentNode.AppendChild(voucherTempNode);
                                    }
                                }
                            }
                        }
                        // wat.authCashableAmt, wat.authPromoAmt, wat.authNonCashAmt
                        else if (tempAttribute.LocalName == "authCashableAmt" || tempAttribute.LocalName == "authPromoAmt" || tempAttribute.LocalName == "authNonCashAmt")
                        {
                            tempAttribute.Value = xNodeRxd.Attributes[tempAttribute.Name.Replace("auth", "req")] != null
                                ? xNodeRxd.Attributes[tempAttribute.Name.Replace("auth", "req")].Value : "0";
                        }
                        // Standard autofill attribute
                        else
                        {
                            tempAttribute.Value = xNodeRxd.Attributes[tempAttribute.Name] != null ? xNodeRxd.Attributes[tempAttribute.Name].Value : string.Empty;

                            if (xNodeRxd.Attributes[tempAttribute.Name] == null)
                            {
                                // Check for the attribute name matching regardless of the namespace. 
                                // The issue is the sending message has "ns1:requestId", and the return message has "GtkMR:requestId", so an empty string is being returned.
                                string[] temp = tempAttribute.Name.Split(':');//, 2);
                                // Take the second one, search for it in the message attributes
                                //tempAttribute.Value = 
                                //string[] words = text.Split(delimiterChars, 2);
                                //XmlNodeList t =  xNodeRxd.SelectNodes("descendant-or-self::*[contains(temp[1],'end')]");
                                //var result = xNodeRxd.SelectNodes.Where(i => i.Attributes().Select(m => m.Value.ToString()).FirstOrDefault().Contains(temp[1]));
                                if (temp.Count() == 2)
                                    for (int i = 0; i < xNodeRxd.Attributes.Count; i++)
                                    {
                                        if (xNodeRxd.Attributes[i].Name.Contains(temp[1]))
                                        {
                                            tempAttribute.Value = xNodeRxd.Attributes[xNodeRxd.Attributes[i].Name].Value;
                                            break;
                                        }
                                    }
                            }

                        }
                    }
                    else if (tempAttribute.Value == "egmId")
                    {
                        tempAttribute.Value = egmInfo.Id;
                    }
                }
            }

            if (xNodeResult.HasChildNodes) {
                foreach (XmlNode tempNode in xNodeResult.ChildNodes) {
                    ParseHostXml(xNodeRxd.HasChildNodes ? xNodeRxd.FirstChild : xNodeRxd, tempNode);
                }
            }
        }


        /// <summary>
        /// Overloaded function for licensing and security data
        /// Recursive function to parse the xml host response from customXMLHostResponse()
        /// - autofills data from egm request
        /// </summary>
        public void ParseHostXml(XmlNode xParentNodeRxd, XmlNode xNodeRxd, XmlNode xNodeResult) {
            // standard autofill of attribute
            if (xNodeResult.NodeType == XmlNodeType.Element && xNodeResult.Attributes.Count > 0) {
                foreach (var tempAttribute in xNodeResult.Attributes.Cast<XmlAttribute>().Where(tempAttribute => tempAttribute.Value == "autofill")) {
                    tempAttribute.Value = xNodeRxd.Attributes[tempAttribute.Name] != null
                        ? xNodeRxd.Attributes[tempAttribute.Name].Value : string.Empty;
                }
            }
            // autofill element value - such as licenseSecurityData.nonce
            else if (xNodeResult.HasChildNodes && xNodeResult.FirstChild.Value == "autofill") {
                try {
                    // check payload element first
                    XmlNode nextNode = xNodeRxd.NextSibling;
                    while (nextNode != null) {
                        foreach (var childNode in nextNode.ChildNodes.Cast<XmlNode>().Where(childNode => childNode.HasChildNodes && xNodeResult.Name == childNode.Name)) {
                            xNodeResult.FirstChild.Value = childNode.FirstChild.Value ?? string.Empty;
                            break;
                        }
                        if (xNodeResult.FirstChild.Value != "autofill") {
                            break;
                        }
                        nextNode = nextNode.NextSibling;
                    }
                    // if autofill value not found, check parent node values
                    if (xNodeResult.FirstChild.Value == "autofill" && xNodeResult.LocalName != "certificate"
                       && xParentNodeRxd.Attributes.Count > 0) {
                        foreach (XmlAttribute tempAttribute in xParentNodeRxd.Attributes) {
                            if (xNodeResult.LocalName == "licenseId") {
                                xNodeResult.FirstChild.Value =
                                    GetLicenseId(xParentNodeRxd.Attributes["igtLicensing:featureId"].Value);
                                break;
                            }
                            if (xNodeResult.LocalName == tempAttribute.LocalName) {
                                xNodeResult.FirstChild.Value = tempAttribute.Value;
                                break;
                            }
                        }
                    }
                } catch { }
            }

            if (xNodeResult.HasChildNodes) {
                foreach (XmlNode tempNode in xNodeResult.ChildNodes) {
                    ParseHostXml(xParentNodeRxd, xNodeRxd.HasChildNodes ? xNodeRxd.FirstChild : xNodeRxd, tempNode);
                }
            }
        }


        /// <summary>
        /// Recursive function to parse the xml host response from customXMLHostResponse()
        /// - autofills data from egm request
        /// - removes "not sent" commands from message
        /// Adds items to ref XmlNode from customXMLHostResponse()
        /// </summary>
        /// <param name="xNode">The current XmlNode to parse.</param>
        /// <param name="level">The number of times the funtion has been called.</param>
        /// <param name="xNodeMsg"></param>
        /// <param name="xNodeMain">The master XmlNode to which the parsed data is appended.</param>
        /// <param name="egmRequest">The EGM request command.</param>
        /// <param name="xMsg">The EGM xml request message.</param>
        public void ParseHostXml(XmlNode xNode, int level, XmlNode xNodeMsg, ref XmlNode xNodeMain, ref string egmRequest, ref XmlDocument xMsg) {
            if (xNode.NodeType == XmlNodeType.Element) {
                xNodeMain = Helper.AddG2SElement(xNode.Name, xNodeMain);
                if (level == 1) {
                    Helper.AddG2SAttribute("deviceId", SelectedClassId[xNode.Name], xNodeMain);
                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(DateTimeFormat), xNodeMain);
                    Helper.AddG2SAttribute("commandId", "cmdId", xNodeMain);
                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNodeMain);
                    Helper.AddG2SAttribute("sessionId", egmInfo.SessionId.ToString(), xNodeMain);
                    Helper.AddG2SAttribute("sessionMore", "false", xNodeMain);
                    Helper.AddG2SAttribute("sessionRetry", "false", xNodeMain);
                } else {
                    for (int i = 0; i < xNode.Attributes.Count; i++) {
                        string attName = xNode.Attributes.Item(i).Name;
                        string attValue = xNode.Attributes.Item(i).Value;
                        switch (attValue) {
                            case "autofill":
                                string attAutofillValue = xNodeMsg.Attributes[attName].Value;
                                Helper.AddG2SAttribute(attName, attAutofillValue, xNodeMain);
                                break;
                            case "not sent":
                                break;
                            case "egmId":
                                Helper.AddG2SAttribute(attName, egmInfo.Id, xNodeMain);
                                break;
                            default:
                                Helper.AddG2SAttribute(attName, attValue, xNodeMain);
                                break;
                        }
                    }
                }
            }
            if (xNode.HasChildNodes) {
                XmlNode xNodeWorking = xNode.FirstChild;
                if (level > 1) {
                    xNodeMsg = xNodeMsg.FirstChild;
                }
                while (xNodeWorking != null) {
                    ParseHostXml(xNodeWorking, level + 1, xNodeMsg, ref xNodeMain, ref egmRequest, ref xMsg);
                    xNodeWorking = xNodeWorking.NextSibling;
                    xNodeMain = xNodeMain.ParentNode;
                    if (level > 2) {
                        xNodeMsg = xNodeMsg.NextSibling;
                    }
                }
            }
        }

        /// <summary>
        /// Send class heartbeat to EGM.
        /// </summary>
        /// <param name="strClass">The class for which to send a heartbeat.</param>
        public void SendHostPing(string strClass) {
            if (communicationsState == CommState.OnLine) {
                var heartbeat = classesImplemented.HeartbeatsInCurrentMode().FirstOrDefault(h => h.Contains(strClass));
                if (heartbeat != null) {
                    strClass = strClass.Contains(":") ? strClass.Split(':')[1] : strClass;
                    var xdoc = new XmlDocument();
                    xdoc.LoadXml(heartbeat);
                    string cmd = xdoc.FirstChild.FirstChild.Name;
                    cmd = cmd.Contains(":") ? cmd.Split(':')[1] : cmd;

                    SendCmd(new List<string> { strClass }, new List<string> { cmd }, new List<string> { heartbeat },
                        new List<string> { "xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"" }, "");
                }
            }
        }

        /// <summary>
        /// Sent getOptionList for gamePlay
        /// </summary>
        public void GetGamePlayThemes() {
            if (communicationsState == CommState.OnLine) {
                boolGamePlayThemes = true;
                var script = "<g2s:optionConfig>"
                    + "<g2s:getOptionList g2s:deviceClass=\"G2S_gamePlay\" g2s:deviceId=\"-1\" g2s:optionGroupId=\"G2S_all\" "
                    + "g2s:optionId=\"G2S_gamePlayOptions\" g2s:optionDetail=\"false\"/>"
                    + "</g2s:optionConfig>";
                SendCmd(new List<string> { "optionConfig" }, new List<string> { "getOptionList" }, new List<string> { script },
                    new List<string> { "xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"" }, "");
            }
        }

        /// <summary>
        /// Get the supported denoms for all the gamePlay devices
        /// </summary>
        public void GetGamePlayDenoms() {
            if (communicationsState == CommState.OnLine) {
                if (ClassIds["gamePlay"].Any()) {
                    var continueSend = DialogResult.Yes;
                    // If more then 10 devices, confirm with user to continue sending all messages
                    if (ClassIds["gamePlay"].Count() > 10) {
                        continueSend = MessageBox.Show(
                            String.Format("This will cause {0} gamePlay.getGameDenoms messages to be sent for EGM {1}. "
                            + "Do you still wish to continue?\n\n"
                            + "Selecting \"No\" will allow you to manually send gamePlay.getGameDenoms for selected "
                            + "devices on this EGM instead of getting all device denoms at once.", ClassIds["gamePlay"].Count(), egmIP),
                            "EGM " + egmIP, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    }

                    if (continueSend == DialogResult.Yes) {
                        List<string> cls = new List<string>(),
                            cmd = new List<string>(),
                            script = new List<string>(),
                            nmsp = new List<string>();

                        nmsp.Add("xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"");
                        foreach (var devId in ClassIds["gamePlay"]) {
                            var devIdSend = devId.Contains(" ") ? devId.Substring(0, devId.IndexOf(" ")) : devId;
                            cls.Add("gamePlay");
                            cmd.Add("getGameDenoms");
                            script.Add("<g2s:gamePlay g2s:deviceId=\"" + devIdSend + "\"><g2s:getGameDenoms /></g2s:gamePlay>");
                        }
                        SendCmd(cls, cmd, script, nmsp, "");
                    }
                }
            }
        }

        /// <summary>
        /// Public function to return the supported denoms for a specific gamePlay device.
        /// </summary>
        /// <returns>An array containing supported denoms for the selected gamePlay device.</returns>
        public string[] GetGamePlayDeviceDenoms() {
            string devIdSend = SelectedClassId["gamePlay"].Contains(" ")
                ? SelectedClassId["gamePlay"].Substring(0, SelectedClassId["gamePlay"].IndexOf(" "))
                : SelectedClassId["gamePlay"];
            return gamePlayDenoms.ContainsKey(devIdSend) ? gamePlayDenoms[devIdSend] : null;
        }

        /// <summary>
        /// Sent getDescriptor for new schema.
        /// </summary>
        public void UpdateDeviceIds() {
            if (communicationsState == CommState.OnLine)
            {
                var script = "<g2s:communications>"
                    + "<g2s:getDescriptor g2s:deviceClass=\"G2S_all\" g2s:deviceId=\"-1\"/>"
                    + "</g2s:communications>";
                SendCmd(new List<string> { "communications" }, new List<string> { "getDescriptor" }, new List<string> { script },
                    new List<string> { "xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"" }, "");
            }
        }

        /// <summary>
        /// Get the namespace prefix
        /// </summary>
        /// <param name="doc"></param>
        public void GetG2SPrefix(XmlDocument doc)
        {
            try
            {
                if (doc.GetElementsByTagName("g2sMessage", G2SNsUri2).Count > 0)
                    g2SNs = doc.GetElementsByTagName("g2sMessage", G2SNsUri2)[0].GetPrefixOfNamespace(G2SNsUri2);
                else if (doc.GetElementsByTagName("g2sResponse", G2SNsUri2).Count > 0)
                    g2SNs = doc.GetElementsByTagName("g2sResponse", G2SNsUri2)[0].GetPrefixOfNamespace(G2SNsUri2);
                else if (g2SNs == "" && doc.DocumentElement.Name.Contains(":"))
                    g2SNs = doc.DocumentElement.Name.Split(':')[0];
                else
                    g2SNs = "g2s";
            }
            catch (Exception)
            {
                // Use default of "g2s"
                g2SNs = "g2s";
            }
        }

        /// <summary>
        /// Set the encoding attribute value text based on the current encoding selection
        /// </summary>
        /// <param name="encodeType">The content type of the selected encoding</param>
        public void SetEncodingContentType(MsgEncoding encodeType) {
            switch (encodeType) {
                // UTF-16le
                case MsgEncoding.Utf16:
                    msgEncodingType = "text/xml; charset=utf-16";
                    msgEncodingValue = "UTF-16";
                    break;
                // UTF-16be
                case MsgEncoding.Utf16Be:
                    msgEncodingType = "text/xml; charset=utf-16be";
                    msgEncodingValue = "UTF-16";
                    break;
                // UTF-8
                default:
                    msgEncodingType = "text/xml; charset=utf-8";
                    msgEncodingValue = "UTF-8";
                    break;
            }
        }

        #endregion Public Methods

        #region Private Methods

        private void RemoveQueueItem(QueueItem q) {
            try {
                if (mainForm.Queue != null && mainForm.Queue.Contains(q)) {
                    mainForm.Queue.Remove(q);
                }
            } catch (Exception) { }
        }

        /// <summary>
        /// Displays the g2sAcks received in the Transactions list.
        /// If the g2sAck contains an errorCode it also displays the message in the Errors list.
        /// If the message received on the client port is anything other than a g2sAck, it displays it in the Errors list.
        /// </summary>
        /// <param name="msg">'SOAP envelope + G2S XML message' received on the client port of the host.</param>
        private void ClientMessageLevel(string msg) {
            var xEnv = new XmlDocument();
            var xMsg = new XmlDocument();
            int egmIndex;

            xEnv.LoadXml(msg);
            GetG2SPrefix(xEnv);
            if (xEnv.GetElementsByTagName("g2sResponse", G2SNsUri).Count > 0) {
                // remove the envelope
                xMsg.LoadXml(xEnv.GetElementsByTagName("g2sResponse", G2SNsUri)[0].InnerText);
                foreach (XmlNode xNode in xMsg.GetElementsByTagName("g2sMessage", G2SNsUri2)[0].ChildNodes) {
                    egmIndex = mainForm.GetEgmHostIndex(xNode.Attributes["egmId", G2SNsUri2].Value, xNode.Attributes["hostId", G2SNsUri2].Value);
                    if (egmIndex == -1) {
                        MessageBox.Show("An EGM Host Index could not be found for this message data:\n\n"
                            + "EGM ID: " + xNode.Attributes["egmId", G2SNsUri2].Value
                            + "\nHost ID: " + xNode.Attributes["hostId", G2SNsUri2].Value
                            + "\n\n" + msg);
                        return;
                    }
                    switch (xNode.LocalName) {
                        case "g2sAck":
                            mainForm.AddToG2SMessagesListView(egmIndex,
                                (xNode.Attributes["errorCode", G2SNsUri2] == null) ? "g2sAck" : "g2sAck." + xNode.Attributes["errorCode", G2SNsUri2].Value,
                                "", "", "", "Received", xNode.Attributes["dateTimeSent", G2SNsUri2].Value, msg);
                            if (xNode.Attributes["errorCode", G2SNsUri2] != null) {
                                mainForm.AddToErrorsListView(egmIndex,
                                    xNode.Attributes["errorCode", G2SNsUri2].Value,
                                    (xNode.Attributes["errorText", G2SNsUri2] == null) ? "" : xNode.Attributes["errorText", G2SNsUri2].Value,
                                    xNode.Attributes["dateTimeSent", G2SNsUri2].Value, msg);
                            }
                            break;
                        default:    // should not receive any data other than g2sAcks
                            mainForm.AddToErrorsListView(egmIndex, xNode.Name, "", DateTime.UtcNow.ToString(DateTimeFormat), msg);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// If a request command requires a response command, this function sends the response and adds it to the Transactions list.
        /// In addition, when the command received is:
        /// - communications.commsOnLine it stores the location of the EGM in egmLocation.
        /// - communication.descriptorList it updates the device IDs in the Classes list.
        /// - eventHandler.eventReport it adds the message to the Events list.
        /// - optionConfig.optionList it loads the command in the optionList XML document.
        /// </summary>
        /// <param name="xMsg">The G2S message received.</param>
        /// <param name="msg"></param>
        private void ApplicationLevel(XmlDocument xMsg, string msg)
        {
            //xMsg = new XmlDocument();
            //xMsg.Load("testXml");

            XmlDocument xDoc = new XmlDocument();
            XmlNode xNode = xDoc.CreateXmlDeclaration("1.0", msgEncodingValue, null);
            xDoc.AppendChild(xNode);
            xNode = xDoc.CreateElement("g2s", "g2sMessage", "http://www.gamingstandards.com/g2s/schemas/v1.0.3");
            xDoc.AppendChild(xNode);

            GetG2SPrefix(xMsg);
            int classCount = xMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes.Count;
            for (int i = 0; i < classCount; i++)
            {    // go through all the classes/commands included in the message
                string cls = xMsg.GetElementsByTagName("g2sBody", G2SNsUri2)[0].ChildNodes[i].Name;
                string cmd = xMsg.GetElementsByTagName(cls)[0].ChildNodes[0].Name;

                // Fix for namespace change from igtPC to igtPlayerContext
                if (cmd.Contains("igtPlayerContext:"))
                {
                    cmd = cmd.Replace("igtPlayerContext:", "igtPC:");
                }

                egmInfo.SessionId = xMsg.GetElementsByTagName(cls)[0].Attributes["sessionId", G2SNsUri2] != null
                    ? Convert.ToInt32(xMsg.GetElementsByTagName(cls)[0].Attributes["sessionId", G2SNsUri2].Value)
                    : 0;

                int rspHostSessionId = xMsg.GetElementsByTagName(cls)[0].Attributes["sessionType", G2SNsUri2] == null
                    ? egmInfo.SessionId
                    : xMsg.GetElementsByTagName(cls)[0].Attributes["sessionType", G2SNsUri2].Value == "G2S_request"
                        ? egmInfo.SessionId
                        : hostInfo.SessionId;

                deviceId = xMsg.GetElementsByTagName(cls)[0].Attributes["deviceId", G2SNsUri2].Value;

                #region class isn't supported
                // if the class doesn't exist or isn't supported, return APX007 Class Not Supported
                if (!classesImplemented.GetSupportedStatus(mainForm.StripNamespaces(cls, "", ":"))) {
                    if (!xMsg.InnerXml.Contains("sessionType=\"G2S_response\"") && !xMsg.InnerXml.Contains("sessionType=\"G2S_notification\"")) {
                        xDoc.ChildNodes[1].RemoveAll();
                        xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                        Helper.AddG2SAttribute("hostId", hostInfo.Id, xNode);
                        Helper.AddG2SAttribute("egmId", egmInfo.Id, xNode);
                        Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(DateTimeFormat), xNode);
                        // Add namespace for non-g2s classes
                        if (xMsg.GetElementsByTagName(cls) != null &&
                           xMsg.GetElementsByTagName(cls)[0].Attributes["xmlns:" + cls.Split(':')[0]] != null) {
                            xNode = Helper.AddElement(cls.Split(':')[0],
                                xMsg.GetElementsByTagName(cls)[0].Attributes["xmlns:" + cls.Split(':')[0]].Value,
                                cls.Split(':')[1], xNode);
                        } else {
                            xNode = Helper.AddG2SElement(cls.Split(':')[1], xNode);
                        }
                        Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(DateTimeFormat), xNode);
                        Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                        Helper.AddG2SAttribute("errorCode", "G2S_APX007", xNode);
                        Helper.AddG2SAttribute("errorText", "Class Not Supported", xNode);
                        Helper.AddG2SAttribute("sessionId", rspHostSessionId.ToString(), xNode);
                        Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                        Helper.AddG2SAttribute("commandId", "cmdId", xNode);
                        ClientSendRequest(mainForm.StripNamespaces(cls, "", ":"), "G2S_APX007", rspHostSessionId.ToString(), xDoc.InnerXml);
                        return;
                    }
                }
                #endregion

                string newNSPrefixAttrib1 = "", newNSPrefixAttrib2 = "";
                string attribute1 = "adjustmentId", attribute2 = "transactionId";

                bool sendSetKeepAlive = false, updateNameSpace = false;
                string updateNameSpaceTag = "";
                string oldPrefix = "";
                string newPrefix = "";

                switch (mainForm.StripNamespaces(cmd, "", ":"))
                {
                    case "commitSpcLevelAdjustment":
                        // The egm will send the commitSpcLevelAdjustment. then the host's response should be the commitSpcLevelAdjustmentAck containing the same adumentId and transactionId.
                        // The prefix for those attributes could be different than the expected one and the response should match the prefix sent by the EGM in the commitSpcLevelAdjustment
                        // Testing for "commitSpcLevelAdjustment"
                        foreach (XmlNode n in xMsg.GetElementsByTagName(cmd)[0].Attributes)
                        {
                            if (n.Name.Contains(attribute1))
                                newNSPrefixAttrib1 = n.Name.Substring(0, n.Name.IndexOf(":"));
                            if (n.Name.Contains(attribute2))
                                newNSPrefixAttrib2 = n.Name.Substring(0, n.Name.IndexOf(":"));
                        }
                        break;
                    case "spcLevelReset":
                        /*spcLevelReset command expecting a response (spcLevelResetAck).  It looks like the host sim is using the device id that's selected in the spc class id.  
                         * However, the device that was hit was a different device.  
                         * Modify the auto response to use the same deviceId that was in the request from the egm/uc? */
                        break;
                    // The egm will send the authorizeMasterReset. then the host's response should be the masterResetStatus
                    // The prefix for those attributes could be different than the expected one and the response should match the prefix sent by the EGM in the authorizeMasterReset (GtkMR)
                    // Testing for "authorizeMasterReset"
                    case "authorizeMasterReset":
                        foreach (XmlNode n in xMsg.GetElementsByTagName(cmd)[0].Attributes)
                        {
                            if (n.Name.Contains(attribute1))
                                newNSPrefixAttrib1 = n.Name.Substring(0, n.Name.IndexOf(":"));
                            if (n.Name.Contains(attribute2))
                                newNSPrefixAttrib2 = n.Name.Substring(0, n.Name.IndexOf(":"));
                        }
                        break;
                    // The egm will send the authorizeMasterReset. then the host's response should be the masterResetStatus
                    // The prefix for those attributes could be different than the expected one and the response should match the prefix sent by the EGM in the authorizeMasterReset (GtkMR)
                    // Testing for "authorizeMasterReset"
                    case "masterReset":
                        foreach (XmlNode n in xMsg.GetElementsByTagName(cmd)[0].Attributes)
                        {
                            if (n.Name.Contains(attribute1))
                                newNSPrefixAttrib1 = n.Name.Substring(0, n.Name.IndexOf(":"));
                            if (n.Name.Contains(attribute2))
                                newNSPrefixAttrib2 = n.Name.Substring(0, n.Name.IndexOf(":"));
                        }
                        break;


                    case "gameAnalyticsStatus":
                        attribute1 = "gameAnalyticsId"; 
                        oldPrefix = "igtGameAnalytics";
                        foreach (XmlNode n in xMsg.GetElementsByTagName(cmd)[0].Attributes)
                        {
                            if (n.Name.Contains(attribute1))
                            {
                                newPrefix = n.Name.Substring(0, n.Name.IndexOf(":"));
                                updateNameSpace = true;
                            }
                        }
                        break;
                    case "commsClosing":
                        communicationsState = CommState.Closed;
                        break;
                    case "commHostList":
                        CommHostList = new XmlDocument();
                        CommHostList.LoadXml(xMsg.InnerXml);
                        break;
                    case "commsOnLine":
                        communicationsState = CommState.Opening;

                        egmLocation = xMsg.GetElementsByTagName(cmd)[0].Attributes["egmLocation", G2SNsUri2].Value;
                        egmInfo.CommandId = Convert.ToInt32(xMsg.GetElementsByTagName(cls)[0].Attributes["commandId", G2SNsUri2].Value);
                        break;
                    case "commsDisabled":
                        communicationsState = CommState.Sync;
                        break;
                    case "descriptorList":
                        #region descriptorList - update deviceIds when descriptorList command is received
                        DescriptorList = new XmlDocument();
                        DescriptorList.LoadXml(xMsg.InnerXml);

                        #region set class Ids
                        ClassIds.Clear();
                        foreach (XmlNode descriptor in xMsg.GetElementsByTagName("descriptorList", G2SNsUri2)[0].ChildNodes)
                        {
                            //System.Diagnostics.Debug.WriteLine("DEVICE ID: " + descriptor.Attributes["deviceId", G2SNsUri2].Value);

                            AddId(descriptor.Attributes["deviceClass", G2SNsUri2].Value.Substring(descriptor.Attributes["deviceClass", G2SNsUri2].Value.IndexOf("_") + 1),
                                descriptor.Attributes["deviceId", G2SNsUri2].Value);

                            //// addId(descriptor.Attributes["g2s:deviceClass"].Value.Substring(descriptor.Attributes["g2s:deviceClass"].Value.IndexOf("_") + 1), descriptor.Attributes["g2s:deviceId"].Value);
                            //if (descriptor.Attributes["g2s:deviceClass"] != null && descriptor.Attributes["g2s:deviceId"] != null)
                            //    AddId(descriptor.Attributes["g2s:deviceClass"].Value.Substring(4), descriptor.Attributes["g2s:deviceId"].Value);
                            if (descriptor.Attributes["g2s:productName"] != null && (descriptor.Attributes["g2s:productName"].Value == "UC" || descriptor.Attributes["g2s:productName"].Value == "EBP"))
                                sendSetKeepAlive = true;

                        }
                        foreach (string className in classesImplemented.GetClassNames())
                        {
                            // Add class device id
                            if (!ClassIds.ContainsKey(className))
                            {
                                ClassIds.Add(className,
                                    new[] { !className.Contains("Multicast")
                                        ? Array.IndexOf(hostOwnedDevice, className) > -1 ? hostInfo.Id : "1"
                                        : ClassIds.ContainsKey(className.Replace("Multicast", ""))
                                            ? ClassIds[className.Replace("Multicast", "")][0]
                                            : "1" }
                                    );
                            }
                            string selectedDevId;
                            if (Array.IndexOf(hostOwnedDevice, className) > -1 && ClassIds.ContainsKey(className) && Array.IndexOf(ClassIds[className], hostInfo.Id) > -1)
                                selectedDevId = ClassIds[className][Array.IndexOf(ClassIds[className], hostInfo.Id)];
                            else
                            {
                                // If the device id for this class was set previously, try to maintain that selection.
                                if (ClassIds[className].Contains<string>(SelectedClassId[className]))
                                    selectedDevId = SelectedClassId[className];
                                else
                                    selectedDevId = ClassIds[className][0];
                            }

                            if (!SelectedClassId.ContainsKey(className))
                                SelectedClassId.Add(className, selectedDevId);
                            else
                                SelectedClassId[className] = selectedDevId;
                        }
                        mainForm.UpdateClassIds(egmIndex);
                        break;
                    #endregion
                    #endregion
                    case "optionList":
                        OptionList = new XmlDocument();
                        OptionList.LoadXml(xMsg.InnerXml);
                        if (boolGamePlayThemes) {
                            UpdateGamePlayThemes(xMsg);
                        }
                        break;
                    case "eventReport":
                        string eventCodeText = "";
                        if (xMsg.GetElementsByTagName("eventReport", G2SNsUri2)[0].Attributes["eventText", G2SNsUri2] == null)
                        {
                            string tempText = classesImplemented.GetEventText(xMsg.GetElementsByTagName("eventReport", G2SNsUri2)[0].Attributes["eventCode", G2SNsUri2].Value);
                            if (!String.IsNullOrEmpty(tempText))
                            {
                                eventCodeText = tempText;
                            }
                        }
                        else
                        {
                            eventCodeText = xMsg.GetElementsByTagName("eventReport", G2SNsUri2)[0].Attributes["eventText", G2SNsUri2].Value;
                        }

                        mainForm.AddToEventsListView(egmIndex,
                            xMsg.GetElementsByTagName("eventReport", G2SNsUri2)[0].Attributes["deviceClass", G2SNsUri2].Value,
                            xMsg.GetElementsByTagName("eventReport", G2SNsUri2)[0].Attributes["deviceId", G2SNsUri2].Value,
                            xMsg.GetElementsByTagName("eventReport", G2SNsUri2)[0].Attributes["eventId", G2SNsUri2].Value,
                            xMsg.GetElementsByTagName("eventReport", G2SNsUri2)[0].Attributes["eventCode", G2SNsUri2].Value,
                            eventCodeText,
                            xMsg.GetElementsByTagName("eventReport", G2SNsUri2)[0].Attributes["eventDateTime", G2SNsUri2].Value,
                            msg);
                        break;
                    case "gamePlayProfile":
                        UpdateGamePlayThemes(xMsg);
                        break;
                    case "gameDenomList":
                        // Get all supported denoms and save them to the running denom list
                        List<string> gpDenomList = (from XmlNode gpDenomNode in xMsg.GetElementsByTagName("g2s:gameDenom") select gpDenomNode.Attributes["g2s:denomId"].Value).ToList();
                        // Delete existing denom list for device
                        if (gamePlayDenoms.Keys.Contains(deviceId)) {
                            gamePlayDenoms.Remove(deviceId);
                        }
                        // Add the supported denom list for the specified device
                        gamePlayDenoms.Add(deviceId, gpDenomList.ToArray());
                        gpDenomList.Clear();
                        break;
                }

                // Check if there is a host response to this command
                ClassCommandPair responsePair = classesImplemented.FindHostResponse(mainForm.StripNamespaces(cmd, "", ":"));

                if (!string.IsNullOrEmpty(responsePair.Class))
                {
                    // Check if the response is allowed to send
                    if (responsePair.SendResponse) {
                        XmlDocument xDocCustom = CustomXmlHostResponse(responsePair, xMsg);

                        // Outcome Generator message response
                        if (mainForm.StripNamespaces(cmd, "", ":") == "getCentralOutcome" && Properties.Settings.Default.chkUseOutcomeGenerator)
                        {
#region Outcome Generator

                            // get instance of OutcomeGen for game configuration
                            XmlNode getCentralOutcomeXmlNode = xMsg.GetElementsByTagName("getCentralOutcome", G2SNsUri2)[0];
                            string themeId = getCentralOutcomeXmlNode.Attributes["themeId", G2SNsUri2].Value;
                            string paytableId = getCentralOutcomeXmlNode.Attributes["paytableId", G2SNsUri2].Value;
                            string denomId = getCentralOutcomeXmlNode.Attributes["denomId", G2SNsUri2].Value;

                            OutcomeGen og = OutcomeGen.GetOutcomeGenerator(egmInfo.Id, themeId, paytableId, denomId);
                            OutcomeGen.GameInstance gameInstance = OutcomeGen.gameInstances[new Tuple<string, string>(egmInfo.Id, paytableId)];


                            // get outcome
                            string presentationData1 = getCentralOutcomeXmlNode.Attributes["gtk:egmPresentationData"].Value;
                            string wagerAmt = getCentralOutcomeXmlNode.Attributes["wagerAmt", G2SNsUri2].Value;
                            string egmCashableAmt = getCentralOutcomeXmlNode.Attributes["gtk:egmCashableAmt"].Value;
                            string transactionId = getCentralOutcomeXmlNode.Attributes["transactionId", G2SNsUri2].Value;

                            byte[] egmData = System.Convert.FromBase64String(presentationData1);
                            OutcomeGen.StandardOutput ogOutput = new OutcomeGen.StandardOutput();
                            OutcomeGen.StandardInput ogInput = new OutcomeGen.StandardInput() {
                                genConfigId = OutcomeGen.GetGenConfigId(egmInfo.Id, paytableId),
                                denom = uint.Parse(denomId) / 1000,
                                wagerAmount = uint.Parse(wagerAmt) / 1000,
                                currentBalance = uint.Parse(egmCashableAmt) / 1000
                            };

                            byte[] presentationData2 = { };
                            var presentationDataString = "";

#if DEBUG

                            ogOutput = new OutcomeGen.StandardOutput() {
                                balanceAfter = 4980,
                                denom = 1,
                                maxAward = 0,
                                totalWon = 0,
                                txnId = 4,
                                wager = 20
                            };


                            presentationDataString = ("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAABAAAAAAAAAAAAABA0gjAAAAAAEDJ4QAAAAAAQcAAA9aAAABAvKsAAAAAAEDX5AAAAAAAQMt8AAAAAAAAAAAAUxIAAAAA");

#else

                            try {
                                presentationData2 = og.GetCentralOutcome(egmInfo.Id, long.Parse(transactionId), ogInput, ref egmData, ref ogOutput);
                                presentationDataString = System.Convert.ToBase64String(presentationData2);
                            } catch (Exception e) {
                                MessageBox.Show(e.Message);
                            }
#endif

                            if (true) {
                                
                            }
                            else {
                                
                            }

                            var outcomeExtn = (XmlElement) xDocCustom.GetElementsByTagName("gtk:outcomeExtn")[0];
                            var gtknsuri = "http://www.gtech.com/gtk/g2sExtensions";

                            // set attributes in message and send
                            outcomeExtn.SetAttribute("hostPresentationData", gtknsuri, presentationDataString);
                            outcomeExtn.SetAttribute("outcomeValue", G2SNsUri2, "0");
                            outcomeExtn.SetAttribute("g2s:outcomeId", gameInstance.genConfigId.ToString());
                            outcomeExtn.SetAttribute("g2s:outcomeReference", "G2S_direct");
                            outcomeExtn.SetAttribute("gtk:hostCashableAmt", (ogOutput.balanceAfter * 1000).ToString());

                            ClientSendRequest(cls, responsePair.Response, (rspHostSessionId).ToString(),xDocCustom.InnerXml);
                        }
                        #endregion

                        // getDescriptor is actually a host request, but the simulator uses the EGM command commsStatus 
                        // to trigger getDescriptor to auto initiate communications.
                        // Only send getDescriptor if the comms are online, not in sync mode; (setCommsState.enable=true)
                        if (responsePair.Response == "getDescriptor" && msg.Contains("commsState=\"G2S_onLine\"")
                           && xDocCustom.GetElementsByTagName(g2SNs + ":communications").Count > 0)
                        {
                            // Only send if the response has been requested
                            if (mainForm.descriptorCheckBox && responsePair.SendResponse)
                            {
                                XmlNode bodyNode = xDocCustom.GetElementsByTagName(g2SNs + ":communications")[0];
                                bodyNode.Attributes.RemoveNamedItem(g2SNs + ":sessionType");
                                if (bodyNode.Attributes[g2SNs + ":sessionId"] != null)
                                {
                                    bodyNode.Attributes[g2SNs + ":sessionId"].Value = (++hostInfo.SessionId).ToString();
                                }
                                ClientSendRequest(cls, responsePair.Response, (hostInfo.SessionId).ToString(),
                                    xDocCustom.InnerXml, WebSocketMessage.DataType.Request);
                            }
                        }
                        // The incoming message is not a response or notification and the response is an ack
                        // else if?  Pull run script out of if - though it's commented out.
                        else if (!((xMsg.InnerXml.Contains("sessionType=\"G2S_response\"") ||
                               xMsg.InnerXml.Contains("sessionType=\"G2S_notification\""))
                              && responsePair.Response.Contains("Ack")))
                        {
                            string newInnerXml = xDocCustom.InnerXml;
                            if (updateNameSpace)
                            {



                                if (string.IsNullOrEmpty(newNSPrefixAttrib1) == false)
                                {
                                    int index = newInnerXml.IndexOf(attribute1);
                                    string temp = newInnerXml.Substring(0, index);
                                    index = temp.LastIndexOf(":");
                                    index = index - temp.LastIndexOf(" ");
                                    temp = temp.Substring(temp.LastIndexOf(" ") + 1, index - 1);
                                    newInnerXml = newInnerXml.Replace(temp + ":" + attribute1, newNSPrefixAttrib1 + ":" + attribute1);
                                }
                                if (string.IsNullOrEmpty(newNSPrefixAttrib2) == false)
                                {
                                    int index = newInnerXml.IndexOf(attribute2);
                                    string temp = newInnerXml.Substring(0, index);
                                    index = temp.LastIndexOf(":");
                                    index = index - temp.LastIndexOf(" ");
                                    temp = temp.Substring(temp.LastIndexOf(" ") + 1, index - 1);
                                    newInnerXml = newInnerXml.Replace(temp + ":" + attribute2, newNSPrefixAttrib2 + ":" + attribute2);
                                }

                                //var nsUri = "http://www.gamingstandards.com/g2s/schemas/v1.0.3/ExtADR/gameAnalytics";
                                //var g2sNsUri = "http://www.gamingstandards.com/g2s/schemas/v1.0.3";

                                //// Set up namespace manager
                                //XmlNamespaceManager nsmgr = new XmlNamespaceManager(xMsg.NameTable);
                                //nsmgr.AddNamespace("g2s", g2sNsUri);
                                //nsmgr.AddNamespace("igtGameAnalytics", nsUri);

                                //// Find the <gameAnalytics> node (regardless of prefix)
                                //XmlNode gaNode = xMsg.SelectSingleNode("//g2s:g2sBody/*[local-name()='gameAnalytics']", nsmgr);
                                //if (gaNode != null)
                                //{
                                //    // Create a new <g2sADR:gameAnalytics> element
                                //    XmlElement newGa = xMsg.CreateElement("g2sADR", "gameAnalytics", nsUri);

                                //    // Copy attributes
                                //    foreach (XmlAttribute attr in gaNode.Attributes)
                                //    {
                                //        newGa.SetAttribute(attr.Name, attr.NamespaceURI, attr.Value);
                                //    }

                                //    // Add namespace declarations
                                //    newGa.SetAttribute("xmlns:g2sADR", nsUri);
                                //    newGa.SetAttribute("xmlns:ns1", nsUri);

                                //    // Move and re-prefix children
                                //    foreach (XmlNode child in gaNode.ChildNodes)
                                //    {
                                //        if (child.LocalName == "gameAnalyticsStatusAck")
                                //        {
                                //            // Create <ns1:gameAnalyticsStatusAck>
                                //            XmlElement newChild = xMsg.CreateElement("ns1", "gameAnalyticsStatusAck", nsUri);
                                //            // Copy attributes if any
                                //            foreach (XmlAttribute attr in child.Attributes)
                                //                newChild.SetAttribute(attr.Name, attr.NamespaceURI, attr.Value);
                                //            newGa.AppendChild(newChild);
                                //        }
                                //        else
                                //        {
                                //            newGa.AppendChild(child.CloneNode(true));
                                //        }
                                //    }

                                //    // Replace the old node
                                //    gaNode.ParentNode.ReplaceChild(newGa, gaNode);
                                //}

                            }
                            ClientSendRequest(cls, responsePair.Response, (rspHostSessionId).ToString(), newInnerXml);

                        }
                        // When receiving commsOnline message, run startup script if one is selected
                        if (responsePair.Request == "commsOnLine" &&
                            !String.IsNullOrEmpty(Properties.Settings.Default.startupScriptPath))
                        {
                            //mainForm.runScript(Properties.Settings.Default.startupScriptPath, "run once", egmIndex);
                        }

                        if (responsePair.Response == "setCommState") {
                            communicationsState = CommState.OnLine;
                        }
                    }
                    #region if g2s:commsDisabled, setCommsState
                    if (cmd == g2SNs + ":commsDisabled" && mainForm.syncCheckBox && responsePair.SendResponse) {
                        xDoc.ChildNodes[1].RemoveAll();
                        xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                        Helper.AddG2SAttribute("hostId", hostInfo.Id, xNode);
                        Helper.AddG2SAttribute("egmId", egmInfo.Id, xNode);
                        Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(DateTimeFormat), xNode);
                        xNode = Helper.AddG2SElement("communications", xNode);
                        Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(DateTimeFormat), xNode);
                        Helper.AddG2SAttribute("deviceId", SelectedClassId["communications"], xNode);
                        Helper.AddG2SAttribute("sessionId", (++hostInfo.SessionId).ToString(), xNode);
                        Helper.AddG2SAttribute("sessionMore", "false", xNode);
                        Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                        Helper.AddG2SAttribute("sessionType", "G2S_request", xNode);
                        Helper.AddG2SAttribute("commandId", "cmdId", xNode);
                        xNode = Helper.AddG2SElement("setCommsState", xNode);
                        Helper.AddG2SAttribute("enable", "true", xNode);
                        Helper.AddG2SAttribute("disableText", "", xNode);
                        ClientSendRequest("communications", "setCommsState", hostInfo.SessionId.ToString(), xDoc.InnerXml, WebSocketMessage.DataType.Request);
                        communicationsState = CommState.OnLine;
                    }
                    #endregion
                }
            }
        }

        /// <summary>
        /// Sets HTTP header content length and envelopes the g2sAck in a 'response' envelope, adds the message to the Transactions list
        /// and the sends it to the EGM, from the server port of the host.
        /// </summary>
        /// <param name="g2SAck">The XML message that contains the g2sAck.</param>
        /// <param name="errorCode">The error code (e.g., G2S_MSX003).</param>
        private void ServerSend(string g2SAck, string errorCode)
        {
            if (mainForm.CheckBoxSendG2SAck)
            {

                string msg = "";
                string classCmd = "";
                
                if (webSocket != null && webSocket.State == WebSocketState.Open)
                {
                    // WS Transport Error
                    // G2S WebSocket, is unacknowledged unless there is an error
                    if (!String.IsNullOrWhiteSpace(errorCode))
                    {
                        // Extract error code and error text
                        int textStart = g2SAck.IndexOf(":errorText", 0) + 12;
                        List<char> g2sAckList = new List<char>(g2SAck);
                        int textEnd = g2SAck.IndexOf("\"", textStart);
                        string errorText = g2SAck.Substring(textStart, textEnd - textStart);

                        
                        // WS Transport Error
                        if (errorCode.Contains("XPT"))
                        {
                            XmlWriterSettings settings = new XmlWriterSettings();
                            settings.Encoding = new UTF8Encoding(false);
                            settings.Indent = true;
                            settings.NewLineOnAttributes = true;
                            MemoryStream stream = new MemoryStream();
                            using (XmlWriter writer = XmlWriter.Create(stream, settings)) {
                                writer.WriteStartDocument();
                                writer.WriteStartElement("ws", "gsaTransportError", "http://www.gamingstandards.com/xpt/schemas/websockets");
                                writer.WriteAttributeString("ws", "errorCode", null, errorCode);
                                writer.WriteAttributeString("ws", "errorText", null, errorText);
                                writer.WriteEndElement();
                                writer.WriteEndDocument();
                            }
                            msg = Encoding.UTF8.GetString(stream.ToArray());
                            classCmd = "gsaTransportError";
                            byte[] buffer = stream.ToArray();
                            stream.Close();
                            stream.Dispose();
                        } 
                        // Other G2S error
                        else
                        {
                            msg = g2SAck;
                            classCmd = "g2sAck";
                        }
                        

                        if (mainForm != null)
                        {
                            mainForm.AddToG2SMessagesListView(egmIndex, (errorCode == "") ? classCmd : classCmd + "." + errorCode, "", "", "", "Sent", DateTime.UtcNow.ToString(DateTimeFormat), msg);
                        }
                        SendEncodedG2SAck(msg);
                    }
                } 
                // SOAP
                else
                {
                    msg = "<?xml version=\"1.0\" encoding=\"" + msgEncodingValue + "\"?>"
                        + "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\""
                        + " xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">"
                        + "<SOAP-ENV:Body>"
                        + "<g2sResponse xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\">"
                        + SecurityElement.Escape(g2SAck)
                        + "</g2sResponse>\n"
                        + "</SOAP-ENV:Body>\n"
                        + "</SOAP-ENV:Envelope>";

                    if (mainForm != null)
                    {
                        mainForm.AddToG2SMessagesListView(egmIndex, (errorCode == "") ? "g2sAck" : "g2sAck." + errorCode, "", "", "", "Sent", DateTime.UtcNow.ToString(DateTimeFormat), msg);
                    }
                    SendEncodedG2SAck(msg);
                }
            }
        }

        /// <summary>
        /// Sends the commands to the EGM as a request, in one message, sent from the server port of the host.
        /// It adds the SOAP envelope and sets the HTTP header content length.
        /// </summary>
        /// @Nic Herndon
        /// <param name="commands">G2S XML message containing the commands.</param>
        private void ServerSendCmd(string commands)
        {
            // Escape the special characters in the message and update commandId="cmdId" with the current commandId
            string msg = "<?xml version=\"1.0\" encoding=\"" + msgEncodingValue + "\"?>" +
                         "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" " +
                         "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
                         "<SOAP-ENV:Body><g2sRequest xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\"><g2sRequest>" +
                         commands.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("commandId=\"cmdId\"", "commandId=\"" + (++hostInfo.SessionId) + "\"") +
                         "</g2sRequest><g2sEgmId>" + egmInfo.Id + "</g2sEgmId>" +
                         "<g2sHostId>" + hostInfo.Id + "</g2sHostId></g2sRequest></SOAP-ENV:Body></SOAP-ENV:Envelope>";

            try {
                byte[] buffer = GetEncodedByteBuffer(msg);
                serverResponse.ContentType = msgEncodingType;
                //serverResponse.OutputStream.Write(buffer, 0, buffer.Length);
                serverResponse.ContentLength64 = buffer.Length;
                Stream output = serverResponse.OutputStream;
                output.Write(buffer, 0, buffer.Length);
                output.Close();
            } catch (IOException ioe) {
                if (!thrownException.Contains(ioe.GetType().ToString())) {
                    thrownException.Add(ioe.GetType().ToString());
                    MessageBox.Show(ioe.Message + "\n\n" + ioe.StackTrace);
                }
            } catch (NullReferenceException nre) {
                if (!thrownException.Contains(nre.GetType().ToString())) {
                    thrownException.Add(nre.GetType().ToString());
                    MessageBox.Show(nre.Message + "\n\n" + nre.StackTrace);
                }
            } catch (InvalidOperationException iope) {
                if (!thrownException.Contains(iope.GetType().ToString())) {
                    thrownException.Add(iope.GetType().ToString());
                    // Don't show the user this error. It's dumb and doesn't seem to affect anything.
                    //MessageBox.Show(iope.Message + "\n\n" + iope.StackTrace);
                }
            }
        }

        /// <summary>
        /// Sets HTTP header content length and envelopes the g2sMessage in a 'request' envelope, adds the message to the Transactions list
        /// and then sends it to the EGM from the client port of the host.
        /// </summary>
        /// <param name="cls">Name of the class (e.g., communications).</param>
        /// <param name="cmd">Name of the command (e.g., keepAliveAck).</param>
        /// <param name="sessionId">Session Id.</param>
        /// <param name="command">The whole command (e.g., 
        ///     <![CDATA[
        ///         <?xml version="1.0" encoding="UTF-8"?>
        ///         <g2s:g2sMessage xmlns:g2s="http://www.gamingstandards.com/g2s/schemas/v1.0.3">
        ///             <g2s:g2sBody g2s:hostId="777" g2s:egmId="IGT_20" g2s:dateTimeSent="2008-09-10T16:55:50">
        ///                 <g2s:communications g2s:commandId="13" g2s:dateTime="2008-09-10T16:55:50" g2s:deviceId="777" g2s:sessionId="3499" 
        ///                     g2s:sessionMore="false" g2s:sessionRetry="false" g2s:sessionType="G2S_response">
        ///                     <g2s:keepAliveAck />
        ///                 </g2s:communications>
        ///             </g2s:g2sBody>
        ///         </g2s:g2sMessage>).
        ///     ]]>
        /// </param>
        private string ClientSendRequest(string cls, string cmd, string sessionId, string command, WebSocketMessage.DataType messageType = WebSocketMessage.DataType.Request)
        {
            string commandId = "";
            if (command.Contains("commandId=\"cmdId\"")) {
                commandId = GetMessageCommandId(command).ToString();
            } else {
                int startPos = command.IndexOf("\"", command.IndexOf("commandId="));
                commandId = command.Substring(startPos, command.IndexOf("\"", startPos) - startPos);
            }

            string devId = "";
            System.Text.RegularExpressions.Match match = System.Text.RegularExpressions.Regex.Match(command, "deviceId=\"+(\\d+)\"", System.Text.RegularExpressions.RegexOptions.Compiled);
            if (match.Success)
                devId = match.Groups[1].Value;

            
            // WS
            string msg = command.Replace("commandId=\"cmdId\"", "commandId=\"" + commandId + "\"");
            // SOAP
            if ((webSocket == null) || (!Properties.Settings.Default.sendGsaTransportOptions))
            {
                msg = "<?xml version=\"1.0\" encoding=\"" + msgEncodingValue + "\"?>" +
                         "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" " +
                         "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
                         "<SOAP-ENV:Body><g2sRequest xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\"><g2sRequest>" +
                         command.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                         "</g2sRequest><g2sEgmId>" + egmInfo.Id + "</g2sEgmId>" +
                         "<g2sHostId>" + hostInfo.Id + "</g2sHostId></g2sRequest></SOAP-ENV:Body></SOAP-ENV:Envelope>";
            }
            
            try {
                if (mainForm != null) {
                    mainForm.AddToG2SMessagesListView(egmIndex, cls + "." + cmd, devId, commandId, sessionId, "Sent", DateTime.UtcNow.ToString(DateTimeFormat), msg);
                }
                SendEncodedMessage(msg, messageType);
            } catch (Exception) { }
            return commandId;
        }

        /// <summary>
        /// Sets HTTP header content length and envelopes the g2sMessage in a 'request' envelope, adds the command(s) to the Transactions list
        /// and the sends the message to the EGM from the client port of the host.
        /// </summary>
        /// <param name="cls">Names of the classes (e.g., communications, communications)</param>
        /// <param name="cmd">Names of the commands (e.g., setKeepAlive, keepAlive).</param>
        /// <param name="cmdId">Command Ids.</param>
        /// <param name="sessionId">Session Id.</param>
        /// <param name="commands">All the commands concatenated (e.g., 
        ///     <![CDATA[
        ///         <?xml version="1.0" encoding="UTF-8"?>
        ///         <g2s:g2sMessage xmlns:g2s="http://www.gamingstandards.com/g2s/schemas/v1.0.3">
        ///             <g2s:g2sBody g2s:hostId="777" g2s:egmId="IGT_20" g2s:dateTimeSent="2008-09-10T17:24:16">
        ///                 <g2s:communications g2s:deviceId="777" g2s:dateTime="2008-09-10T17:24:16" g2s:commandId="15" g2s:sessionId="3" 
        ///                     g2s:sessionType="G2S_request" g2s:sessionRetry="false" g2s:sessionMore="false">
        ///                     <g2s:setKeepAlive g2s:interval="295000" />
        ///                 </g2s:communications>
        ///                 <g2s:communications g2s:deviceId="777" g2s:dateTime="2008-09-10T17:24:16" g2s:commandId="16" g2s:sessionId="3" 
        ///                     g2s:sessionType="G2S_request" g2s:sessionRetry="false" g2s:sessionMore="false">
        ///                     <g2s:keepAlive />
        ///                 </g2s:communications>
        ///             </g2s:g2sBody>
        ///         </g2s:g2sMessage>).
        ///     ]]>
        /// </param>
        /// //ORIGINAL
        //private void ClientSendMultipleCommandsRequest(List<string> cls, List<string> cmd, List<string> cmdId, string sessionId, string commands, List<string> c)
        //{
        //    //string msg = "<?xml version=\"1.0\" encoding=\"" + msgEncodingValue + "\"?>" +
        //    //        "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" " +
        //    //        "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
        //    //        "<SOAP-ENV:Body><g2sRequest xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\"><g2sRequest>" +
        //    //        commands.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
        //    //        "</g2sRequest><g2sEgmId>" + egmInfo.Id + "</g2sEgmId>" +
        //    //        "<g2sHostId>" + hostInfo.Id + "</g2sHostId></g2sRequest></SOAP-ENV:Body></SOAP-ENV:Envelope>";

        //    // Process each individual command
        //    //for (int j = 0; j < commands.Count(); j++)
        //    {
        //        // WS
        //        string msg = commands.Replace("commandId=\"cmdId\"", "commandId=\"" + hostInfo.CommandId + "\"");
        //        // SOAP
        //        if ((webSocket == null) || (!Properties.Settings.Default.sendGsaTransportOptions))
        //        {
        //            msg = "<?xml version=\"1.0\" encoding=\"" + msgEncodingValue + "\"?>" +
        //                     "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" " +
        //                     "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
        //                     "<SOAP-ENV:Body><g2sRequest xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\"><g2sRequest>" +
        //                     commands.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
        //                     "</g2sRequest><g2sEgmId>" + egmInfo.Id + "</g2sEgmId>" +
        //                     "<g2sHostId>" + hostInfo.Id + "</g2sHostId></g2sRequest></SOAP-ENV:Body></SOAP-ENV:Envelope>";
        //        }


        //        try
        //        {
        //            for (int i = 0; i < cls.Count; i++)
        //            {
        //                string devId = "";
        //                System.Text.RegularExpressions.Match match = System.Text.RegularExpressions.Regex.Match(msg, "deviceId=\"+(\\d+)\"", System.Text.RegularExpressions.RegexOptions.Compiled);
        //                if (match.Success)
        //                    devId = match.Groups[1].Value;

        //                mainForm.AddToG2SMessagesListView(egmIndex, cls[i] + "." + cmd[i], devId, cmdId[i], sessionId, "Sent", DateTime.UtcNow.ToString(DateTimeFormat), msg);
        //            }
        //            SendEncodedMessage(msg);
        //        }
        //        catch (NullReferenceException)
        //        {
        //        }
        //    }
        //}

        private void ClientSendMultipleCommandsRequest(List<string> cls, List<string> cmd, List<string> cmdId, string sessionId, string commands, List<string> commandList)
        {
            //string msg = "<?xml version=\"1.0\" encoding=\"" + msgEncodingValue + "\"?>" +
            //        "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" " +
            //        "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
            //        "<SOAP-ENV:Body><g2sRequest xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\"><g2sRequest>" +
            //        commands.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
            //        "</g2sRequest><g2sEgmId>" + egmInfo.Id + "</g2sEgmId>" +
            //        "<g2sHostId>" + hostInfo.Id + "</g2sHostId></g2sRequest></SOAP-ENV:Body></SOAP-ENV:Envelope>";

            // Process each individual command
            //for (int j = 0; j < commands.Count(); j++)
            for (int i = 0; i < commandList.Count; i++)
            {
                {
                    // WS
                    //string msg = commands.Replace("commandId=\"cmdId\"", "commandId=\"" + hostInfo.CommandId + "\"");
                    string msg = commandList[i].Replace("commandId=\"cmdId\"", "commandId=\"" + hostInfo.CommandId + "\"");
                    // SOAP
                    if ((webSocket == null) || (!Properties.Settings.Default.sendGsaTransportOptions))
                    {
                        //msg += ">\n<g2s:g2sBody g2s:hostId=\"" + hostInfo.Id + "\" g2s:egmId=\"" + egmInfo.Id + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(DateTimeFormat) + "\">\n";

                        msg = "<?xml version=\"1.0\" encoding=\"" + msgEncodingValue + "\"?>" +
                                 "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" " +
                                 "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
                                 "<SOAP-ENV:Body><g2sRequest xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\"><g2sRequest>" +
                                 commandList[i].Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                                 "</g2sRequest><g2sEgmId>" + egmInfo.Id + "</g2sEgmId>" +
                                 "<g2sHostId>" + hostInfo.Id + "</g2sHostId></g2sRequest></SOAP-ENV:Body></SOAP-ENV:Envelope>";
                    }


                    try
                    {
                        string devId = "";
                        System.Text.RegularExpressions.Match match = System.Text.RegularExpressions.Regex.Match(msg, "deviceId=\"+(\\d+)\"", System.Text.RegularExpressions.RegexOptions.Compiled);
                        if (match.Success)
                            devId = match.Groups[1].Value;

                        mainForm.AddToG2SMessagesListView(egmIndex, cls[i] + "." + cmd[i], devId, cmdId[i], sessionId, "Sent", DateTime.UtcNow.ToString(DateTimeFormat), msg);
                        SendEncodedMessage(msg);
                    }
                    catch (NullReferenceException)
                    {
                    }
                }
            }
        }

        /*
                        // editable responses
                    default:
                        bool sendSetKeepAlive = false;
                        if (cls == "communications")
                        {
                            switch (cmd)
                            {
                                case "commsClosing":
                                    communicationsState = "closed";
                                    break;
                                case "commsOnLine":
                                    communicationsState = "opening";
                                    string eLoc = xmlMsg.GetElementsByTagName(cmd, nsUri)[0].Attributes["g2s:egmLocation"].Value;
                                    if (egmLocation.ContainsKey(egmId))
                                        egmLocation[egmId] = eLoc;
                                    else
                                        egmLocation.Add(egmId, eLoc);
                                    egmCommandId = System.Convert.ToInt32(xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:commandId"].Value);
                                    clientRequest = (HttpWebRequest)WebRequest.Create(egmLocation[egmId]);
                                    clientRequest.Method = "POST";
                                    clientRequest.ContentType = "text/xml; charset=utf-8";
                                    clientRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip, deflate");
                                    clientRequest.Headers.Add("SOAPAction", "http://G2S.gamingstandards.com/SendG2SMessage");
                                    break;
                                case "commsDisabled":
                                    communicationsState = "sync";
                                    break;
                                case "descriptorList":
                                    #region set class Ids
                                    classIds = new Dictionary<string, string[]>();
                                    foreach (XmlNode descriptor in classNodes[i].ChildNodes[0].ChildNodes)
                                    {
                                        // addId(descriptor.Attributes["g2s:deviceClass"].Value.Substring(descriptor.Attributes["g2s:deviceClass"].Value.IndexOf("_") + 1), descriptor.Attributes["g2s:deviceId"].Value);
                                        if (descriptor.Attributes["g2s:deviceClass"] != null && descriptor.Attributes["g2s:deviceId"] != null)
                                          addId(descriptor.Attributes["g2s:deviceClass"].Value.Substring(4), descriptor.Attributes["g2s:deviceId"].Value);
                                        if (descriptor.Attributes["g2s:productName"] != null && (descriptor.Attributes["g2s:productName"].Value == "UC" || descriptor.Attributes["g2s:productName"].Value == "EBP"))
                                            sendSetKeepAlive = true;
 
                                    }
        ----
        if (mainForm.RequestResponse.ContainsKey(prefix + ":" + cmd))
                        {
                            string response = mainForm.RequestResponse[prefix + ":" + cmd].Split(':')[1];
                            if (mainForm.responses.ContainsKey(prefix + ":" + cmd))
                                response = mainForm.RequestResponse[prefix + ":" + cmd];
                            //MessageBox.Show(mainForm.sendResponse[cls, nsUri.Split(':')[1]].ToString());
                            if (mainForm.sendResponse[cls] && mainForm.sendResponse[cmd])
                            {
                                //xDocCustom = customXMLHostResponse(cmd, cmd + " - " + response, xmlMsg);
                                xDocCustom = customXMLHostResponse(cmd, response, xmlMsg);
                                if (response == "getDescriptor")
                                {
                                    xDocCustom.InnerXml = xDocCustom.InnerXml.Replace("g2s:sessionType=\"G2S_response\"", "");
                                    clientSendRequest(cls, response, (hostCommandId[egmId]).ToString(), (hostSessionId).ToString(), xDocCustom.InnerXml);
                                }
                                else if (response == "setKeepAlive")
                                {
                                    xDocCustom.InnerXml = xDocCustom.InnerXml.Replace("g2s:sessionType=\"G2S_response\"", "");
                                    if (sendSetKeepAlive)
                                        clientSendRequest(cls, response, (hostCommandId[egmId]).ToString(), (hostSessionId).ToString(), xDocCustom.InnerXml);
                                    else
                                        --hostCommandId[egmId]; //after customXMLHostResponse, hostCommandId increments by 1.
                                }
        -----
        in the reponseDetails.xml
 
  <g2s:communications request="g2s:descriptorList">
<g2s:setKeepAlive g2s:interval="90000" />
</g2s:communications>
 
and finally responsesImplemented.xml:
 
    <pair request="g2s:descriptorList" response="g2s:setKeepAlive" checkBoxState="Checked" />
 

*/        /// <summary>
          /// Updates the list of IDs for classes by adding the ID to the list of IDs for the specified class.
          /// </summary>
          /// <param name="cls">The class to have the IDs updated.</param>
          /// <param name="id">Additional ID for the class.</param>
        private void AddId(string cls, string id)
        {
            // If a multicast device, try to use the base class deviceId
            if (cls.Contains("Multicast"))
            {
                id = ClassIds.ContainsKey(cls.Replace("Multicast", ""))
                    ? ClassIds[cls.Replace("Multicast", "")][0]
                    : "1";
            }

            if (!ClassIds.ContainsKey(cls))
            {
                // add the class to the dictionary and 'attach' the ID to the class
                ClassIds.Add(cls, new[] { id });
            }
            else
            {
                // if there are no IDs 'attached' to this class
                if (ClassIds[cls] == null)
                {
                    ClassIds[cls] = new[] { id };
                }
                // if there are other IDs 'attached' to this class
                else
                {
                    var oldIds = ClassIds[cls];
                    var newIds = new string[oldIds.Length + 1];
                    var i = 0;
                    foreach (var oldId in oldIds)
                    {
                        newIds[i++] = oldId;
                    }
                    newIds[i] = id;
                    ClassIds[cls] = newIds;
                }
            }
        }

        /// <summary>
        /// Parses the response details.xml item for the requested host response. Uses parseHostXml to:
        /// - autofill data from egm request
        /// - remove "not sent" commands from message
        /// - populate desired information
        /// Returns and XmlDocument
        /// </summary>
        /// <param name="commandPair">The class, request, and response command names.</param>
        /// <param name="xMsg">The EGM xml request message.</param>
        private XmlDocument CustomXmlHostResponse(ClassCommandPair commandPair, XmlDocument xMsg)
        {
            var xDoc = new XmlDocument();
            XmlNode xNode = xDoc.CreateXmlDeclaration("1.0", msgEncodingValue, null);
            xDoc.AppendChild(xNode);
            xNode = xDoc.CreateElement("g2s", "g2sMessage", "http://www.gamingstandards.com/g2s/schemas/v1.0.3");
            xDoc.AppendChild(xNode);
            xDoc.ChildNodes[1].RemoveAll();
            xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
            Helper.AddG2SAttribute("hostId", hostInfo.Id, xNode);
            Helper.AddG2SAttribute("egmId", egmInfo.Id, xNode);
            Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(DateTimeFormat), xNode);

            try
            {
                var responseXml = classesImplemented.GetResponseXml(commandPair.Class, commandPair.Response);
                if (!string.IsNullOrEmpty(responseXml))
                {
                    using (var savedResponse = new XmlTextReader(new StringReader(responseXml)))
                    {
                        savedResponse.Read();
                        var nodeSavedResponse = xDoc.ReadNode(savedResponse);
                        xNode.AppendChild(nodeSavedResponse);
                        Helper.AddG2SAttribute("deviceId",
                            mainForm.ManualOverrideClassDeviceId()
                                ? deviceId
                                : SelectedClassId[xNode.FirstChild.Name.Split(':')[1]],
                            xNode.FirstChild);
                        Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(DateTimeFormat), xNode.FirstChild);
                        if (commandPair.Response != "getDescriptor")
                        {
                            Helper.AddG2SAttribute("sessionType", "G2S_response", xNode.FirstChild);
                        }
                        Helper.AddG2SAttribute("sessionId", egmInfo.SessionId.ToString(), xNode.FirstChild);
                        Helper.AddG2SAttribute("sessionMore", "false", xNode.FirstChild);
                        Helper.AddG2SAttribute("sessionRetry", "false", xNode.FirstChild);
                        Helper.AddG2SAttribute("commandId", "cmdId", xNode.FirstChild);

                        ParseHostXml(xMsg.GetElementsByTagName("g2sMessage", G2SNsUri2)[0],
                            xDoc.GetElementsByTagName("g2sMessage", G2SNsUri2)[0]);
                    }
                }
            } catch (Exception e)
            {
                if (!thrownException.Contains(e.GetType().ToString()))
                {
                    //thrownException.Add(e.GetType().ToString());
                    MessageBox.Show(e.Message + "\n\n" + e.StackTrace);
                }
            }
            return xDoc;
        }

        /// <summary>
        /// Decode license payload value, create a payload response, encode payload response value
        /// </summary>
        /// <param name="xNodeRxd">The request command.</param>
        /// <param name="xNodeResult">The response command.</param>
        private void LicensingPayloadResponse(ref XmlNode xNodeRxd, ref XmlNode xNodeResult) {
            XmlDocument payloadRequest = new XmlDocument(),
                payloadSecurityData = new XmlDocument();

            payloadRequest.PreserveWhitespace = true;
            payloadSecurityData.PreserveWhitespace = true;

            // decode request
            payloadRequest.LoadXml(payload.Base64DecodeBinary(xNodeRxd.Attributes[0].Value).Replace("\\\"", "\""));

            var commandPair = classesImplemented.FindHostResponse(payloadRequest.DocumentElement.Name);
            // if response is not configured or it should not be sent, return
            if (string.IsNullOrEmpty(commandPair.Class) || !commandPair.SendResponse) {
                return;
            }

            // Get the reesponse and add the namespace declarations
            var xmlString = payload.FormatXml2(commandPair.ResponseXml);
            // The stored XML response is invalid
            if (string.IsNullOrEmpty(xmlString)) {
                return;
            }

            payloadSecurityData.LoadXml(xmlString);

            // Get rid of class level element if present
            if (!payloadSecurityData.DocumentElement.Name.Contains("Payload")) {
                payloadSecurityData.LoadXml(payloadSecurityData.DocumentElement.InnerXml);
            }

            // loop through each element and attribute and populate autofills
            foreach (XmlNode tempNode in payloadSecurityData.ChildNodes) {
                ParseHostXml(xNodeRxd.ParentNode,
                    payloadRequest.HasChildNodes ? payloadRequest.FirstChild : payloadRequest, tempNode);
            }

            // sign and verify XML
            payload.SignDocument(payloadSecurityData);
            if (payload.VerifyDocument(payloadSecurityData)) {
                string formatCmd = payload.FormatXml(payloadSecurityData.OuterXml);
                xNodeResult.Attributes[0].Value = payload.Base64EncodeString(formatCmd);
            }
        }

        /// <summary>
        /// getLicenseId
        /// Dictionary of featureId and licenseId
        /// </summary>
        /// <param name="featureId"></param>
        /// <returns></returns>
        private string GetLicenseId(string featureId) {
            if (!payload.LicenseIds.ContainsKey(featureId)) {
                // add licenseId to dictionary
                payload.LicenseIds.Add(featureId, (payload.LicenseIds.Count + 1).ToString());

                // add licenseId to xml doc
                var doc = new XmlDocument { PreserveWhitespace = true };
                doc.AppendChild(doc.CreateXmlDeclaration("1.0", msgEncodingValue, null));
                doc.AppendChild(doc.CreateElement("HostLicenses"));
                foreach (var key in payload.LicenseIds.Keys) {
                    XmlElement elem = doc.CreateElement("HostLicense");
                    elem.SetAttribute("featureId", key);
                    elem.SetAttribute("licenseId", payload.LicenseIds[key]);
                    doc.ChildNodes[1].AppendChild(elem);
                }
                doc.Save(payload.FileLicenses);
            }
            return payload.LicenseIds[featureId];
        }

        /// <summary>
        /// Update the gamePlay deviceId list item to include the available paytable data
        /// </summary>
        /// <param name="gamePlayDeviceXml"></param>
        private void UpdateGamePlayThemes(XmlNode gamePlayDeviceXml) {
            try {
                var xdoc = XDocument.Load(new StringReader(gamePlayDeviceXml.InnerXml));
                XNamespace ns = "http://www.gamingstandards.com/g2s/schemas/v1.0.3";

                // The incoming xml document is from optionConfig
                if (gamePlayDeviceXml.InnerXml.Contains("deviceOptions")) {
                    // Get the deviceId, themeId, and paytableId from each deviceOptions element
                    var gpDeviceList = from dev in xdoc.Root.Descendants(ns + "deviceOptions")
                                       where dev.Attribute(ns + "deviceClass").Value == "G2S_gamePlay"
                                       select new {
                                           deviceId = dev.Attribute(ns + "deviceId").Value,
                                           themeId = dev.Descendants(ns + "stringValue").Any()
                                               ? " - " +
                                                 dev.Descendants(ns + "stringValue")
                                                     .First(t => t.Attribute(ns + "paramId").Value == "G2S_themeId")
                                                     .Value.Remove(0, 4)
                                               : "",
                                           paytableId = dev.Descendants(ns + "stringValue").Any()
                                               ? " - " +
                                                 dev.Descendants(ns + "stringValue")
                                                     .First(t => t.Attribute(ns + "paramId").Value == "G2S_paytableId")
                                                     .Value.Remove(0, 4)
                                               : ""
                                       };
                    // Update all deviceIds in the class list.
                    foreach (var gpDev in gpDeviceList) {
                        var classDeviceKey = getClassDeviceKey(ClassIds["gamePlay"], gpDev.deviceId);
                        if (classDeviceKey > -1) {
                            ClassIds["gamePlay"][classDeviceKey] = gpDev.deviceId + gpDev.themeId + gpDev.paytableId;
                        }
                    }
                }

                // The incoming xml document is from gamePlayProfile
                else if (gamePlayDeviceXml.InnerXml.Contains("gamePlayProfile")) {
                    // Get the deviceId, themeId, paytableId, and payback from the gamePlayProfile
                    var gpDevice = (from dev in xdoc.Root.Descendants(ns + "gamePlayProfile")
                                    select new {
                                        deviceId = dev.Parent.Attribute(ns + "deviceId").Value,
                                        themeId = " - " + dev.Attribute(ns + "themeId").Value.Remove(0, 4),
                                        paytableId = " - " + dev.Attribute(ns + "paytableId").Value.Remove(0, 4),
                                        payback = (dev.Descendants(ns + "wagerCategoryItem").Any()
                                                   &&
                                                   dev.Descendants(ns + "wagerCategoryItem")
                                                       .First()
                                                       .Attribute(ns + "theoPaybackPct") != null)
                                            ? dev.Descendants(ns + "wagerCategoryItem")
                                                .First()
                                                .Attribute(ns + "theoPaybackPct")
                                                .Value
                                            : ""
                                    }).FirstOrDefault();
                    // Update the gamePlay deviceId
                    if (gpDevice != null) {
                        int result;
                        var payback = gpDevice.payback;
                        if (int.TryParse(gpDevice.payback, out result)) {
                            payback = String.Format(" - {0}%", Math.Round(result / 100.00, 2));
                        }

                        var classDeviceKey = getClassDeviceKey(ClassIds["gamePlay"], gpDevice.deviceId);
                        if (classDeviceKey > -1) {
                            ClassIds["gamePlay"][classDeviceKey] = gpDevice.deviceId + gpDevice.themeId +
                                                                   gpDevice.paytableId + payback;
                        }
                    }
                }

                mainForm.UpdateClassIds(egmIndex);
                boolGamePlayThemes = false;

            } catch (Exception) { }
        }

        /// <summary>
        /// getClassDeviceKey takes the string array of a class devices and searches for the matching deviceId value
        /// </summary>
        /// <param name="classList">string array of class deviceIds</param>
        /// <param name="devId">the deviceId of the desired key</param>
        /// <returns></returns>
        private int getClassDeviceKey(string[] classList, string devId) {
            return Array.FindIndex(classList, c => c.Split(' ')[0] == devId);
        }

        /// <summary>
        /// Either generate or find the commandId for a message
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        private int GetMessageCommandId(string msg)
        {
            int cmdId = 0;
            if (msg.Contains("cmdId"))
            {
                cmdId = ++hostInfo.CommandId;
            } else if (msg.Contains("commandId"))
            {
                int startLoc = msg.IndexOf("\"", msg.IndexOf("commandId"));
                Int32.TryParse(msg.Substring(startLoc, msg.IndexOf("\"", startLoc) - startLoc), out cmdId);
            }
            return cmdId;
        }

        /// <summary>
        /// Send encoded message via SOAP XML
        /// </summary>
        /// <param name="msg"></param>
        private void SendEncodedMessage(string msg, WebSocketMessage.DataType messageType = WebSocketMessage.DataType.Request)
        {
            try
            {
                if (msg.Contains("cmdId"))
                {
                    //msg = msg.Replace("commandId=\"cmdId\"", "commandId=\"" + GetMessageCommandId(msg) + "\"");
                    msg = msg.Replace("commandId=\"cmdId\"", "commandId=\"" + hostInfo.CommandId + "\"");
                }
                byte[] buffer = GetEncodedByteBuffer(msg);
                //MessageBox.Show(BitConverter.ToString(buffer));

                if (buffer.Length > 0)
                {

                    if (webSocket != null && webSocket.State == WebSocketState.Open)
                        SendWebSocketAsync(buffer, messageType);
                    else
                    {
                        // HTTP SOAP
                        clientRequest = (HttpWebRequest)WebRequest.Create(egmLocation);
                        clientRequest.ContentType = msgEncodingType;
                        clientRequest.ContentLength = buffer.Length;
                        clientRequest.Method = "POST";
                        clientRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip, deflate");
                        clientRequest.Headers.Add("SOAPAction", "http://G2S.gamingstandards.com/SendG2SMessage");
                        if (Properties.Settings.Default.chkUsingSSL)
                        {
                            clientRequest.ClientCertificates = sslCert;
                        }
                        using (Stream reqStream = clientRequest.GetRequestStream())
                        {
                            reqStream.Write(buffer, 0, buffer.Length);
                            reqStream.Flush();
                            reqStream.Close();
                        }

                        // Get the g2sAck response
                        RequestState myRequestState = new RequestState { Request = clientRequest };

                        using (WebResponse response = clientRequest.GetResponse())
                        {
                            using (Stream responseStream = response.GetResponseStream())
                            {
                                if (responseStream != null)
                                {
                                    using (StreamReader sr = new StreamReader(responseStream))
                                    {
                                        myRequestState.StreamResponse = responseStream;
                                        ClientMessageLevel(sr.ReadToEnd());
                                        response.Close();
                                        myRequestState.Dispose();
                                    }
                                }
                            }
                        }

                        // Create instance of request state to prevent ProtocolViolationException in HttpServer.cs retrieveIncomingRequest
                        //clientRequest.BeginGetResponse(new AsyncCallback(ClientReceive), myRequestState);
                    }
                }
            }
#region catch
            catch (IOException eIO) {
                if (!thrownException.Contains(eIO.GetType().ToString())) {
                    thrownException.Add(eIO.GetType().ToString());
                    //System.Windows.Forms.MessageBox.Show(eIO.Message + "\n\n" + eIO.StackTrace);
                }
            } catch (NullReferenceException eNR) {
                if (!thrownException.Contains(eNR.GetType().ToString())) {
                    thrownException.Add(eNR.GetType().ToString());
                    //System.Windows.Forms.MessageBox.Show(eNR.Message + "\n\n" + eNR.StackTrace);
                }
            } catch (InvalidOperationException eIOp) {
                if (!thrownException.Contains(eIOp.GetType().ToString())) {
                    thrownException.Add(eIOp.GetType().ToString());
                    //System.Windows.Forms.MessageBox.Show(eIOp.Message + "\n\n" + eIOp.StackTrace);
                }
            }
#endregion catch
        }

        /// <summary>
        /// Gets the g2sAck from EGM and passes it to the clientMessageLevel.
        /// </summary>
        private void ClientReceive(IAsyncResult ar)
        {
            RequestState myRequestState = (RequestState)ar.AsyncState;
            HttpWebRequest clientReq = myRequestState.Request;

            try {
                using (myRequestState.Response = (HttpWebResponse)clientReq.EndGetResponse(ar)) {
                    using (Stream responseStream = myRequestState.Response.GetResponseStream()) {
                        using (StreamReader sr = new StreamReader(responseStream)) {
                            myRequestState.StreamResponse = responseStream;
                            ClientMessageLevel(sr.ReadToEnd());
                            myRequestState.Response.GetResponseStream().Close();
                            myRequestState.Dispose();
                        }
                    }
                }
            } catch (WebException) { }
        }

        /// <summary>
        /// Send encoded g2SAck via SOAP XML
        /// </summary>
        /// <param name="msg"></param>
        private void SendEncodedG2SAck(string msg)
        {
            try
            {
                byte[] buffer = GetEncodedByteBuffer(msg);
                if (serverResponse != null) {
                    serverResponse.ContentLength64 = buffer.Length;
                    serverResponse.ContentType = msgEncodingType;

                    // HTTP 403 error.
                    if (msg.Contains("HTTP_403"))
                    {
                        serverResponse.StatusCode = (int)HttpStatusCode.Forbidden;
                        serverResponse.StatusDescription = "403 Forbidden";
                    }

                    //serverResponse.OutputStream.Write(buffer, 0, buffer.Length);
                    Stream output = serverResponse.OutputStream;
                    output.Write(buffer, 0, buffer.Length);
                    output.Close();
                }
                else if (webSocket != null && webSocket.State == WebSocketState.Open)
                {
                    WebSocketMessage.DataType type = msg.Contains("gsaTransportError") ? WebSocketMessage.DataType.Error : WebSocketMessage.DataType.Response;
                    SendWebSocketAsync(buffer, type);
                }

            }
            catch (IOException eIO)
            {
                if (!thrownException.Contains(eIO.GetType().ToString()))
                {
                    thrownException.Add(eIO.GetType().ToString());
                    //System.Windows.Forms.MessageBox.Show(eIO.Message + "\n\n" + eIO.StackTrace);
                }
            }
            catch (NullReferenceException eNR) {
                if (!thrownException.Contains(eNR.GetType().ToString())) {
                    thrownException.Add(eNR.GetType().ToString());
                    //System.Windows.Forms.MessageBox.Show(eNR.Message + "\n\n" + eNR.StackTrace);
                }
            } catch (InvalidOperationException eIOp) {
                if (!thrownException.Contains(eIOp.GetType().ToString())) {
                    thrownException.Add(eIOp.GetType().ToString());
                    //System.Windows.Forms.MessageBox.Show(eIOp.Message + "\n\n" + eIOp.StackTrace);
                }
            }
        }

        /// <summary>
        /// Create the SOAP Envelope wrapper with the expected encoding attribute value for a string message
        /// </summary>
        /// <param name="msgContents">The body of the message inside the SOAP Envelope</param>
        /// <returns>The message with a SOAP Envelope</returns>
        private string WrapSoapEnvelope(string msgContents)
        {
            string message = "<?xml version=\"1.0\" encoding=\"" + msgEncodingValue + "\"?>"
                + "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:SOAP-ENC=\"http://schemas.xmlsoap.org/soap/encoding/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:g2s=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\">"
                + "<SOAP-ENV:Body>"
                + msgContents
                + "</SOAP-ENV:Body>"
                + "</SOAP-ENV:Envelope>";
            return message;
        }

        /// <summary>
        /// Create a g2sAck message with optional errorCode and errorText values
        /// </summary>
        /// <param name="errorCode">Optional errorCode value</param>
        /// <param name="errorText">Optional errorText value</param>
        /// <returns>The g2sAck message string</returns>
        private string CreateG2SAckMsg(string errorCode, string errorText)
        {
            string msg = String.Format(
                    "<?xml version=\"1.0\" encoding=\"{0}\"?>"
                    + "<g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\">"
                    + "<g2s:g2sAck g2s:hostId=\"{1}\" g2s:egmId=\"{2}\" g2s:dateTimeSent=\"{3}\"{4}{5} />"
                    + "</g2s:g2sMessage>",
                msgEncodingValue,
                (hostInfo.Id == "") ? "1" : hostInfo.Id,
                (egmInfo.Id == "") ? "IGT_00000000" : egmInfo.Id,
                DateTime.UtcNow.ToString(DateTimeFormat),
                (errorCode.Length > 0) ? " g2s:errorCode=\"" + errorCode + "\"" : "",
                (errorText.Length > 0) ? " g2s:errorText=\"" + errorText + "\"" : "");

            return msg;
        }

        private string CreateG2SAckClassMsg(string errorCode, string errorText, string className, string commandId, string deviceId, string sessionId)
        {
            string msg = String.Format(
                    "<?xml version=\"1.0\" encoding=\"{0}\"?>"
                    + "<g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\">"
                    + "<" + className + " g2s:commandId=\"" + commandId + "\" g2s:hostId=\"{1}\" g2s:egmId=\"{2}\" g2s:dateTimeSent=\"{3}\"{4}{5} g2s:deviceId=\"" + deviceId + "\" g2s:sessionId=\"" + sessionId + "\" g2s:sessionType=\"G2S_response\" />"
                    + "</g2s:g2sMessage>",
                msgEncodingValue,
                (hostInfo.Id == "") ? "1" : hostInfo.Id,
                (egmInfo.Id == "") ? "IGT_00000000" : egmInfo.Id,
                DateTime.UtcNow.ToString(DateTimeFormat),
                (errorCode.Length > 0) ? " g2s:errorCode=\"" + errorCode + "\"" : "",
                (errorText.Length > 0) ? " g2s:errorText=\"" + errorText + "\"" : "");
            //    <g2s:optionConfig g2s:commandId="251" g2s:dateTime="" g2s:deviceId="1" g2s:errorCode="G2S_APX999" g2s:errorText="" g2s:sessionId="4" g2s:sessionType="G2S_response"/>
            return msg;
        }


        /// <summary>
        /// Convert the properly encoded byte array for the message parameter
        /// </summary>
        /// <param name="msg">The message to be encoded</param>
        /// <returns>The encoded byte array</returns>
        private byte[] GetEncodedByteBuffer(string msg) {
            byte[] buffer;
            // UTF-8
            if (msgEncodingValue == "UTF-8") {
                // Convert message to UTF-8 bytes
                buffer = System.Text.Encoding.UTF8.GetBytes(msg);
                string str = System.Text.Encoding.UTF8.GetString(buffer);
            }
            // UTF-16
            else {
                // Flag to determine if little endian or big endian
                bool leFlag = (msgEncodingValue == "UTF-16");
                var unicode = leFlag ? System.Text.Encoding.Unicode : System.Text.Encoding.BigEndianUnicode;
                // Get preamble
                byte[] preamble = unicode.GetPreamble();
                // Convert message to bytes according to encoding
                byte[] message = leFlag ? System.Text.Encoding.Unicode.GetBytes(msg) : System.Text.Encoding.BigEndianUnicode.GetBytes(msg);
                // Create lists of byte arrays for concatenation
                var listP = new List<byte>(preamble);
                var listM = new List<byte>(message);
                // Concatenate preamble and message bytes
                listP.AddRange(listM);
                // Copy list to byte array
                buffer = listP.ToArray();
                if (mainForm.ShowByteArray) {
                    MessageBox.Show(BitConverter.ToString(buffer), String.Format("UTF-16{0} byte array", leFlag ? "le" : "be"));
                }
            }

            return buffer;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="type"></param>
        private async void SendWebSocketAsync(byte[] body, WebSocketMessage.DataType type)
        {
            byte[] framePrefix = new byte[3];
            byte[] messagePrefix;

            if (webSocket != null)
            {
                // Encode with previous websocketmessage encoding type if type is a request
                // If not a request, only encode as xml
                // prefix
                // Version - GSA transport spec version v2.0 - 0b0001
                // Session - Server to Client - 0b1
                switch (type)
                {
                    case WebSocketMessage.DataType.Request:
                        // Type - Request - 0b000
                        framePrefix[0] = 0 | 0b00011000;
                        break;
                    case WebSocketMessage.DataType.Response:

                        // Type - Response - 0b001
                        framePrefix[0] = 0 | 0b00011001;
                        break;
                    case WebSocketMessage.DataType.Error:
                        // Type - Error - 0b010
                        framePrefix[0] = 0 | 0b00011010;
                        break;
                }
                // Reversing messageId Bytes because multi-byte values are send in network byte order, big endian
                // Convert messageId to byte[] and increment
                byte[] messageIdBytes = BitConverter.GetBytes(webSocketMessageIdCounter++).Reverse().ToArray();
                messageIdBytes.CopyTo(framePrefix, 1);

                // if not request, messagePrefix contains correlationid equal to the messageId of the last message.
                if (type != WebSocketMessage.DataType.Request)
                {
                    messagePrefix = BitConverter.GetBytes(lastWebSocketMessage.MessageId).Reverse().ToArray();
                }
                else
                {
                    // encoding
                    messagePrefix = new byte[1] { 0b00000000 };
                    if (lastWebSocketMessage.MsgEncoding == WebSocketMessage.EncodingType.xmlGzip)
                    {
                        messagePrefix = new byte[1] { 0b00010000 };
                        using (MemoryStream ms = new MemoryStream()) {
                            using (GZipStream zs = new GZipStream(ms, CompressionMode.Compress))
                            {
                                zs.Write(body, 0, body.Length);
                            }
                            body = ms.ToArray();
                        }
                    }
                }

                // send message over websocket
                byte[] sendBuffer = framePrefix.Concat(messagePrefix).Concat(body).ToArray();
                await webSocket.SendAsync(new ArraySegment<byte>(sendBuffer), WebSocketMessageType.Binary, true, CancellationToken.None);
            }
        }
#endregion Private Methods

    }

    /// <summary>
    /// Class to store the state of the request.
    /// </summary>
    public class RequestState : IDisposable {
        /// <summary>
        /// Buffer size.
        /// </summary>
        const int BufferSize = 1024;

        /// <summary>
        /// String builder for the request data.
        /// </summary>
        public System.Text.StringBuilder RequestData;

        /// <summary>
        /// Byte array of the buffer.
        /// </summary>
        public byte[] BufferRead;

        /// <summary>
        /// Web request.
        /// </summary>
        public HttpWebRequest Request;

        /// <summary>
        /// Web response.
        /// </summary>
        public HttpWebResponse Response;

        /// <summary>
        /// Response stream.
        /// </summary>
        public Stream StreamResponse;

        /// <summary>
        /// Constructor.
        /// </summary>
        public RequestState() {
            BufferRead = new byte[BufferSize];
            RequestData = new System.Text.StringBuilder("");
            Request = null;
            StreamResponse = null;
        }

        /// <summary>
        /// Cleanup.
        /// </summary>
        public void Dispose() {
            RequestData.Clear();
            Request = null;
            StreamResponse = null;
        }
    }
}