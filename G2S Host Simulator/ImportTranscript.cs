using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using G2S_Host_Simulator.ProtocolObjects;

namespace G2S_Host_Simulator
{
    public partial class ImportTranscript : Form
    {
        #region Private Fields

        /// <summary>
        /// Background worker.
        /// </summary>
        private readonly BackgroundWorker bgwImport;
        
        /// <summary>
        /// Delegate for ProgressChanged.
        /// </summary>
        /// <param name="info">Progress information.</param>
        private delegate void ProgressChanged(UiProgress info);

        /// <summary>
        /// Delegate for CopyError.
        /// </summary>
        /// <param name="err">Error information.</param>
        private delegate void CopyError(UiError err);

        /// <summary>
        /// Reference to ProgressChanged delegate.
        /// </summary>
        private readonly ProgressChanged onChange;

        /// <summary>
        /// Reference to CopyError delegate.
        /// </summary>
        private readonly CopyError onError;

        /// <summary>
        /// Reference to the main form.
        /// </summary>
        private G2SHostSimMainForm mainForm;

        /// <summary>
        /// Xml declaration for all strings.
        /// </summary>
        private const string XmlDeclaration = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>";

        /// <summary>
        /// G2S SOAP URL.
        /// </summary>
        private const string G2SSoapUri = "http://www.gamingstandards.com/wsdl/g2s/v1.0";

        /// <summary>
        /// G2S Message URL.
        /// </summary>
        private const string G2SMessageUri = "http://www.gamingstandards.com/g2s/schemas/v1.0.3";

        /// <summary>
        /// Various flags for message information.
        /// </summary>
        private string g2SNs = "g2s", egmId = "", egmIp = "", hostId = "", connectDate = "Not Connected", importFilename = "";
        private bool selectEgm, cancelImportFlag, zippedFile, rtfFile;

        /// <summary>
        /// List of EGMs found.
        /// </summary>
        private List<EgmHostItem> egmHostMaster;

        /// <summary>
        /// Index of current EGM.
        /// </summary>
        private int egmIndex = -1;

        /// <summary>
        /// Instance of Protocol Implemented.
        /// </summary>
        private readonly ProtocolImplemented classesImplemented;

        /// <summary>
        /// Import file messages - None, Soap messages, G2S XML messages.
        /// </summary>
        private enum MessageType { None, Soap, Xml }

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Initialize progress bar form and create background worker to import the transcripts
        /// </summary>
        /// <param name="mainForm">The main form.</param>
        public ImportTranscript(G2SHostSimMainForm mainForm)
        {
            InitializeComponent();
            classesImplemented = ProtocolImplemented.Instance;

            // Create and configure background worker
            bgwImport = new BackgroundWorker();
            bgwImport.DoWork += ImportDoWork;
            bgwImport.RunWorkerCompleted += ImportRunWorkerCompleted;
            bgwImport.WorkerSupportsCancellation = true;
            onChange += ImportProgressChanged;
            onError += ImportError;
            pbProgress.Value = 0;
            lblProgress.Text = "Waiting for file selection";

            // Get passed form and command data
            this.mainForm = mainForm;

            // Select transcript to import
            importFilename = SelectFile();

            // Show Progress Bar
            Location = new System.Drawing.Point(this.mainForm.Location.X + (this.mainForm.Width / 2) - (Width / 2), this.mainForm.Location.Y + (this.mainForm.Height / 2));
            StartPosition = FormStartPosition.Manual;
            Show();

            // Import file
            bgwImport.RunWorkerAsync();
            btnCancel.Enabled = true;
        }

        #endregion Public Methods

        #region Background Worker Functions

        /// <summary>
        /// Background worker function to import transcripts
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ImportDoWork(object sender, DoWorkEventArgs e)
        {
            var line = new StringBuilder();
            long linenum = 0;
            Regex regexSoapEnd = new Regex(""),
                regexSoap = new Regex("");
            var msgType = MessageType.None;
            var soapMsgElement = "";

            // If transcript filename is empty, return
            if(importFilename == "")
            {
                return;
            }

            var ext = importFilename.Substring(importFilename.LastIndexOf("."));

            // If the extension is a .zip, return
            if(ext == "zip")
            {
                MessageBox.Show(".zip files are not supported at this time. Recommended file types are txt, rtf, or gz.");
                return;
            }
            try
            {
                // If a .gz file, decompress it
                if (ext == ".gz")
                {
                    var zip = new zipFile();
                    importFilename = zip.Decompress(importFilename);
                    zippedFile = true;
                }

                // If .rtf file, remove formatting to make a text file
                if (ext == ".rtf")
                {
                    var rtfBox = new RichTextBox {Visible = false};
                    rtfBox.LoadFile(importFilename);
                    var fi = new FileInfo(importFilename);
                    importFilename = Path.Combine(Application.StartupPath, "tmp", fi.Name.Replace(".rtf", ".txt"));
                    rtfBox.SaveFile(importFilename, RichTextBoxStreamType.PlainText);
                    rtfFile = true;
                }
            }
            catch (Exception fileException)
            {
                MessageBox.Show(fileException.Message + "\n" + fileException.InnerException + "\n" + fileException.Source);
            }
            
            // Determine if SOAP messages are present
            if (CheckForMessage(new Regex("<([^>]*):Envelope(.*)>"), importFilename))
            {
                msgType = MessageType.Soap;
                soapMsgElement = "Envelope";
            }
            // Determine if G2S XML messages are present
            else if (CheckForMessage(new Regex("<([^>]*):g2sMessage(.*)>"), importFilename))
            {
                msgType = MessageType.Xml;
                soapMsgElement = "g2sMessage";
            }
            // Configure regular expressions for elements
            var regStart = new Regex("<(?<prefix>\\w+[-]\\w+)|(?<prefix>\\w+):" + soapMsgElement);
            
            // If either a SOAP or XML message, continue
            if(msgType == MessageType.None)
            {
                // File does not contain expected soap or xml messages
                throw new InvalidFile("File does not contain the expected G2S SOAP envelopes or G2S XML messages.");
            }
            
            long maxlines = File.ReadLines(importFilename).Count();
            using(var reader = new StreamReader(importFilename))
            {
                try
                {
                    // Read first line
                    var templine = reader.ReadLine();
                    line.Append(templine);
                    linenum++;
                    var closeTagFound = false;
                    do
                    {
                        // If the line is not empty, process it
                        if(line.ToString().Trim().Count() != 0)
                        {
                            // Loop through lines until closing tag is found
                            while(!closeTagFound)
                            {
                                // Check if the process was cancelled
                                if(bgwImport.CancellationPending)
                                {
                                    reader.Dispose();
                                    e.Cancel = true;
                                    cancelImportFlag = true;
                                    return;
                                }

                                // Get namespace prefix and configure closing and full regex formulas
                                if(regexSoapEnd.ToString() == "")
                                {
                                    var m = regStart.Match(line.ToString());
                                    if(m.Success)
                                    {
                                        var prefix = m.Groups["prefix"].Value;
                                        regexSoapEnd = new Regex("(.*)</" + prefix + ":" + soapMsgElement + ">",
                                            RegexOptions.Compiled);
                                        regexSoap = new Regex(
                                                "<" + prefix + ":" + soapMsgElement + "(.*?)>(.*?)</" + prefix + ":" +
                                                soapMsgElement + ">", RegexOptions.Compiled);
                                    }
                                }

                                var newline = reader.ReadLine();
                                // Read in next line, update progress at intervals
                                if(newline != null)
                                {
                                    // The closing tag in in the newly read line
                                    if(regexSoapEnd.ToString() != "" && regexSoapEnd.IsMatch(newline))
                                    {
                                        closeTagFound = true;
                                    }
                                    // Add a space if the first character is a continuation of the previous line
                                    if(newline.Any() && (newline[0] != ' ' || (newline.TrimStart())[0] != '<'))
                                    {
                                        line.Append(" ");
                                    }
                                    // Append newly read line to current set of lines for message
                                    line.Append(newline);
                                    linenum++;
                                }
                                // End of file found, cancel file import
                                else
                                {
                                    // If the file end has been reached, stopped checking for the SOAP messages
                                    line.Clear();
                                    // If no SOAP messages were found in the file, notify the user of an invalid file
                                    if(egmId == "")
                                    {
                                        throw new InvalidFile(
                                            "File does not contain the expected G2S SOAP envelopes or G2S XML messages.");
                                    }
                                    reader.Dispose();
                                    return;
                                }
                            }
                            
                            // Update progress bar
                            BeginInvoke(onChange, new object[] {new UiProgress(linenum, maxlines, "Parsing current message...")});

                            // Get all SOAP messages within the line
                            foreach(Match soapLine in regexSoap.Matches(line.ToString()))
                            {
                                // Parse each SOAP message and add to the Host Simulator Transactions Pane
                                ParseAndAddMessage(soapLine.Value, msgType);
                                // Check if the process was cancelled
                                if(bgwImport.CancellationPending)
                                {
                                    reader.Dispose();
                                    e.Cancel = true;
                                    cancelImportFlag = true;
                                    return;
                                }
                            }
                        }

                        // Get the next line and reset message variables
                        line.Clear();
                        templine = reader.ReadLine();
                        line.Append(templine);
                        linenum++;
                        closeTagFound = false;
                        regexSoapEnd = new Regex("");
                        regexSoap = new Regex("");
                    } while(templine != null);
                }
                catch(Exception ex)
                {
                    var err = new UiError(ex);
                    Invoke(onError, new object[] {err});
                    DeleteTempFiles();
                }
            }
            DeleteTempFiles();
        }

        /// <summary>
        /// Update the progress bar and label to notify the user of the progress
        /// </summary>
        /// <param name="info"></param>
        private void ImportProgressChanged(UiProgress info)
        {
            // Update the progress bar location and the progress label
            pbProgress.Value = (int)(100.0 * info.Lines / info.Maxlines);
            lblProgress.Text = info.Progress;

            // Select the current EGM in the main form connected EGMs list, if it hasn't been already
            if (!selectEgm && egmIndex >= 0)
            {
                mainForm.ImportTranscriptsUpdateEgm(egmIndex, ((cancelImportFlag) ? "remove" : "add"));
                selectEgm = true;
            }
        }

        /// <summary>
        /// Display an error message to the user
        /// </summary>
        /// <param name="err"></param>
        private void ImportError(UiError err)
        {
            string msg = string.Format("Error importing file\n\n{0}", err.Msg);
            err.Result = MessageBox.Show(msg, "Import error", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
            DeleteTempFiles();
        }

        /// <summary>
        /// The background worker has completed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ImportRunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            CancelImport();
        }

        /// <summary>
        /// Delete the temporary decompressed file
        /// </summary>
        private void DeleteTempFiles()
        {
            // only delete if a temp file was created
            if (zippedFile || rtfFile)
            {
                try
                {
                    var fi = new FileInfo(importFilename);
                    fi.Delete();
                }
                catch (Exception)
                {
                    if(zippedFile)
                    {
                        MessageBox.Show("The temporary file extracted from the .gz file could not be deleted by the G2S Host Simulator.\n\nFile: " + importFilename);
                    }
                    else if(rtfFile)
                    {
                        MessageBox.Show("The temporary text file created from the .rtf file could not be deleted by the G2S Host Simulator.\n\nFile: " + importFilename);
                    }
                }
            }
        }

        #endregion Background Worker Functions

        #region Private Methods

        /// <summary>
        /// The cancel button was pressed, end the import and clean up memory
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCancelClick(object sender, EventArgs e)
        {
            CancelImport();
        }

        /// <summary>
        /// Dispose of forms and release all memory on cancel or completion
        /// </summary>
        private void CancelImport()
        {
            pbProgress.Value = 0;
            lblProgress.Text = "File import " + ((cancelImportFlag) ? "cancelled" : "completed");
            mainForm.ImportTranscriptsUpdateEgm(egmIndex, ((cancelImportFlag) ? "remove" : "add"));
            bgwImport.CancelAsync();
            btnCancel.Enabled = false;
            bgwImport.Dispose();
            Dispose();
        }

        #endregion Private Methods

        #region Import Functions

        /// <summary>
        /// Select the file to import
        /// </summary>
        /// <returns>File name of the selected file</returns>
        private static string SelectFile()
        {
            // Prompt to select import file
            var fdlg = new OpenFileDialog
            {
                Title = "Import Transcript",
                InitialDirectory = Path.Combine(Application.StartupPath, "logs"),
                Filter = "Preferred Files|*.txt;*.rtf;*.gz|All Files|*.*",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            return (fdlg.ShowDialog() == DialogResult.OK) ? fdlg.FileName : "";
        }

        /// <summary>
        /// Parse and Add the G2S Message to the Host Simulator Transactions pane
        /// </summary>
        /// <param name="soapMsg">The message to parse</param>
        /// <param name="msgType"></param>
        private void ParseAndAddMessage(string soapMsg, MessageType msgType)
        {
            var msgCommand = "";
            var xmlEnv = new XmlDocument();
            var xmlMsg = new XmlDocument();
            string[] error = {"", ""};

            try
            {
                #region Add SOAP Envelope to G2S XML Message and load into XmlDocument
                // Add SOAP envelope if non-existent
                StringWriter sw;
                XmlTextWriter tx;
                if (msgType == MessageType.Xml)
                {
                    var xmlTemp = new XmlDocument();
                    var soapTemp = new XmlDocument();
                    const string uriTemp = "SOAP-ENV";
                    const string g2STemp = "http://www.gamingstandards.com/wsdl/g2s/v1.0";
                    var vars = new string[2];  // { hostId, egmId }

                    xmlTemp.LoadXml(Regex.Replace(soapMsg, "<\\?[^\\?>]+\\?>", ""));

                    // Get hostId and egmId from XML
                    // If g2sBody exists in the g2sMessage, i.e. a class-level message
                    if (xmlTemp.GetElementsByTagName("g2sBody", G2SMessageUri).Count > 0)
                    {
                        var xmlAttributeCollection = xmlTemp.GetElementsByTagName("g2sBody", G2SMessageUri)[0].Attributes;
                        if (xmlAttributeCollection != null)
                        {
                            if(xmlAttributeCollection["hostId", G2SMessageUri] != null)
                            {
                                vars[0] = xmlAttributeCollection["hostId", G2SMessageUri].Value;
                            }
                            if(xmlAttributeCollection["egmId", G2SMessageUri] != null)
                            {
                                vars[1] = xmlAttributeCollection["egmId", G2SMessageUri].Value;
                            }
                        }
                    }
                    // If g2sAck exists in the g2sMessage, i.e. application-level message
                    else if (xmlTemp.GetElementsByTagName("g2sAck", G2SMessageUri).Count > 0)
                    {
                        var xmlAttributeCollection = xmlTemp.GetElementsByTagName("g2sAck", G2SMessageUri)[0].Attributes;
                        if(xmlAttributeCollection != null)
                        {
                            if(xmlAttributeCollection["hostId", G2SMessageUri] != null)
                            {
                                vars[0] = xmlAttributeCollection["hostId", G2SMessageUri].Value;
                            }
                            if(xmlAttributeCollection["egmId", G2SMessageUri] != null)
                            {
                                vars[1] = xmlAttributeCollection["egmId", G2SMessageUri].Value;
                            }
                        }
                    }
                    // Otherwise, we have no idea what this message is
                    else
                    {
                        vars[0] = "";
                        vars[1] = "";
                    }

                    soapTemp.AppendChild(soapTemp.CreateXmlDeclaration("1.0", "UTF-8", null));
                    XmlElement soapRoot = soapTemp.CreateElement("Envelope");
                    soapRoot.SetAttribute("xmlns:" + uriTemp, "http://schemas.xmlsoap.org/soap/envelope/");
                    soapRoot.SetAttribute("xmlns:xsd", "http://www.w3.org/2001/XMLSchema");
                    soapRoot.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
                    XmlNode soapBody = soapTemp.CreateElement(uriTemp, "Body", G2SSoapUri);

                    // Set up request soap envelope
                    if (xmlTemp.GetElementsByTagName("g2sBody", G2SMessageUri).Count > 0)
                    {
                        // Create g2sRequest node
                        XmlNode soapRequest = soapTemp.CreateElement("g2sRequest", g2STemp);
                        // Create inner g2sRequest node
                        XmlNode soapInners = soapTemp.CreateElement("g2sRequest", g2STemp);
                        soapInners.InnerXml = soapMsg;
                        soapRequest.AppendChild(soapInners);
                        // Create inner g2sEgmId node
                        soapInners = soapTemp.CreateElement("g2sEgmId", g2STemp);
                        soapInners.InnerText = vars[1];
                        soapRequest.AppendChild(soapInners);
                        // Create inner g2sHostId node
                        soapInners = soapTemp.CreateElement("g2sHostId", g2STemp);
                        soapInners.InnerText = vars[0];
                        soapRequest.AppendChild(soapInners);
                        // Add request node to parent node
                        soapBody.AppendChild(soapRequest);
                    }
                   // Set up response soap envelope
                    else
                    {
                        // Create response node
                        var soapResponse = soapTemp.CreateElement("g2sResponse", g2STemp);
                        soapResponse.InnerXml = soapMsg;
                        soapBody.AppendChild(soapResponse);
                    }
                    
                    // Add body to root element
                    soapRoot.AppendChild(soapBody);
                    // Add root to soap message xml document
                    soapTemp.AppendChild(soapRoot);

                    // Update soapMsg to include the SOAP envelope
                    using (sw = new StringWriter())
                    {
                        using(tx = new XmlTextWriter(sw))
                        {
                            soapTemp.WriteTo(tx);
                            soapMsg = sw.ToString();
                        }
                    }

                    xmlEnv = soapTemp;
                }
                #endregion Add SOAP Envelope to G2S XML Message and load into XmlDocument
                #region Load SOAP message into XmlDocument
                // Load XML with SOAP message
                else
                {
                    // Load the message into an XML document
                    xmlEnv.LoadXml(Regex.Replace(soapMsg, "<\\?[^\\?>]+\\?>", ""));
                }
                #endregion Load SOAP message into XmlDocument

                // Get EgmId and HostId from SOAP message
                // Reset the egmIndex
                egmIndex = -1;
                // Get the EgmID from the SOAP message and add "_Import" to the end
                egmId = getInnerXml("g2sEgmId", ref xmlEnv, 1);
                if (egmId == "")
                {
                    Match match = Regex.Match(soapMsg, "egmId=\"(.*?)\"");
                    egmId = match.Value.Replace("egmId=", "").Replace("\"", "") + "_Import";
                }
                else
                {
                    egmId += "_Import";
                }
                
                // Get the HostId from the SOAP message
                hostId = getInnerXml("g2sHostId", ref xmlEnv, 1);
                // Find the hostId in the message
                if (hostId == "")
                {
                    var match = Regex.Match(xmlEnv.InnerXml, "hostId=\"+(\\d+)\"", RegexOptions.Compiled);
                    if (match.Success)
                        hostId = match.Groups[1].Value;
                }

                // If the message reports an EgmId, set up the EgmIP as Imported NOW()
                if (egmId != "")
                {
                    DateTime importTime = DateTime.Now;
                    if (egmIp == "")
                        egmIp = "Imported " + importTime;
                }

                // Get index of EGM Host connection
                if(egmId != null && hostId != null)
                {
                    egmIndex = mainForm.EgmHostList.FindIndex(h => h != null && (h.EgmId == egmId && h.HostId == hostId));
                }
                
                // Create an EGM Host connection if one does not exist
                if (egmIndex == -1)
                {
                    var tempHost = new Host(ref mainForm, egmIp);
                    egmIndex = mainForm.AddEgm(egmId, egmIp, hostId, connectDate, tempHost);
                    egmHostMaster = mainForm.EgmHostList;
                    mainForm.ImportTranscriptsUpdateEgm(egmIndex, "add");
                }

                // Get the G2S Message from the SOAP message
                string g2SMessage = getInnerXml("g2sMessage", ref xmlEnv, 2);
                if (g2SMessage == "")
                {
                    // Escaped characters already in soap message
                    var temp = new XmlDocument();
                    temp.LoadXml(xmlEnv.InnerXml);
                    if (temp.GetElementsByTagName("g2sRequest", G2SSoapUri).Count > 0)
                    {
                        g2SMessage = temp.GetElementsByTagName("g2sRequest", G2SSoapUri)[temp.GetElementsByTagName("g2sRequest", G2SSoapUri).Count - 1].InnerText;
                    }
                    else if (temp.GetElementsByTagName("g2sResponse", G2SSoapUri).Count > 0)
                    {
                        g2SMessage = temp.GetElementsByTagName("g2sResponse", G2SSoapUri)[temp.GetElementsByTagName("g2sResponse", G2SSoapUri).Count - 1].InnerText;
                    }
                    else if (temp.GetElementsByTagName("g2sMulticast", G2SSoapUri).Count > 0)
                    {
                        g2SMessage = temp.GetElementsByTagName("g2sMulticast", G2SSoapUri)[temp.GetElementsByTagName("g2sMulticast", G2SSoapUri).Count - 1].InnerText;
                    }
                }
                else
                {
                    // Unescaped characters in soap message - escape them
                    var nodeHtmlEscape = xmlEnv.GetElementsByTagName("g2sMessage", G2SMessageUri)[xmlEnv.GetElementsByTagName("g2sMessage", G2SMessageUri).Count - 1].ParentNode;
                    if(nodeHtmlEscape != null)
                    {
                        nodeHtmlEscape.InnerText = XmlDeclaration + nodeHtmlEscape.InnerXml;
                    }
                }

                // Proceed with message, only if a host exists, or one can be created
                if (egmIndex > -1)
                {
                    // if the G2S message isn't empty, add the message to the Host Simulator Transactions pane
                    if (g2SMessage != "")
                    {
                        // Load the G2S message into an xml document
                        xmlMsg.LoadXml(g2SMessage);
                        // Get the message namespace
                        try
                        {
                            GetG2SPrefix(xmlMsg);
                        }
                        // The message is invalid; return
                        catch(Exception)
                        {
                            return;
                        }

                        // Create an XmlNodeList for the message currently being processed
                        XmlNodeList elementList;
                        if(g2SMessage.Contains("g2sAck"))
                        {
                            elementList = xmlMsg.GetElementsByTagName("g2sAck", G2SMessageUri);
                        }
                        else
                        {
                            elementList = xmlMsg.InnerXml.Contains("g2sBody")
                                ? xmlMsg.GetElementsByTagName("g2sBody", G2SMessageUri)[0].ChildNodes
                                : xmlMsg.GetElementsByTagName("g2sMulticast", G2SMessageUri)[0].ChildNodes;
                        }

                        // Parse each g2s command within the message
                        foreach(XmlNode element in elementList)
                        {
                            // Get data from g2sAck messages
                            var msgClass = "";
                            var msgDeviceId = "";
                            var msgCommandId = "";
                            var msgSessionId = "";
                            var msgDateTime = "";

                            #region g2sAck
                            if(g2SMessage.Contains("g2sAck"))
                            {
                                if(element.Attributes != null)
                                {
                                    msgClass = element.Name;
                                    if(element.Attributes["errorCode", G2SMessageUri] != null 
                                        && element.Attributes["errorCode", G2SMessageUri].Value != "G2S_none")
                                    {
                                        msgCommand = element.Attributes["errorCode", G2SMessageUri].Value;
                                        error[0] = msgCommand;
                                        error[1] = element.Attributes["errorText", G2SMessageUri] != null
                                            ? element.Attributes["errorText", G2SMessageUri].Value
                                            : "";
                                    }
                                    else
                                    {
                                        msgCommand = "";
                                    }
                                    msgDeviceId = "";
                                    msgCommandId = "";
                                    msgSessionId = "";
                                    msgDateTime = element.Attributes["dateTimeSent", G2SMessageUri] != null
                                        ? element.Attributes["dateTimeSent", G2SMessageUri].Value
                                        : "";
                                }
                            }
                            #endregion g2sAck

                            #region G2S command
                            // Get data from G2S commands
                            else
                            {
                                // if a malformed message with a g2sBody but no child nodes, exit now
                                if(element == null)
                                {
                                    if(egmIndex > -1 && !cancelImportFlag)
                                    {
                                        mainForm.AddToG2SMessagesListView(egmIndex, "Error Processing Message", "", "",
                                            "", "", "", xmlMsg.InnerXml);
                                    }
                                    return;
                                }

                                if(element.Attributes != null)
                                {
                                    msgClass = element.Name;

                                    // Get command or errorCode for class
                                    if(element.HasChildNodes)
                                    {
                                        msgCommand = element.ChildNodes[0].Name;
                                    }
                                    else if(element.Attributes["errorCode", G2SMessageUri] != null)
                                    {
                                        msgCommand = element.Attributes["errorCode", G2SMessageUri].Value;
                                        error[0] = msgCommand;
                                        error[1] = element.Attributes["errorText", G2SMessageUri] != null
                                            ? element.Attributes["errorText", G2SMessageUri].Value
                                            : "";
                                    }
                                    else
                                    {
                                        msgCommand = "";
                                    }
                                    msgDeviceId = element.Attributes["deviceId", G2SMessageUri] != null
                                        ? element.Attributes["deviceId", G2SMessageUri].Value
                                        : "";
                                    msgCommandId = element.Attributes["commandId", G2SMessageUri] != null
                                        ? element.Attributes["commandId", G2SMessageUri].Value
                                        : "";
                                    msgSessionId = element.Attributes["sessionId", G2SMessageUri] != null
                                        ? element.Attributes["sessionId", G2SMessageUri].Value
                                        : "";
                                    msgDateTime = element.Attributes["dateTime", G2SMessageUri].Value;
                                }
                            }
                            #endregion G2S command

                            // Set message direction
                            var msgDirection = (classesImplemented.IsHostCommand(msgCommand, msgClass))
                                ? "Sent"
                                : "Received";

                            // Re-encode the G2S Message within the SOAP message for proper viewing in the G2S Host Simulator
                            using(sw = new StringWriter())
                            {
                                using(tx = new XmlTextWriter(sw))
                                {
                                    xmlEnv.WriteTo(tx);
                                    soapMsg = sw.ToString().Contains(XmlDeclaration)
                                        ? sw.ToString()
                                        : XmlDeclaration + sw;
                                }
                                sw.Flush();
                            }

                            // Add the message to the G2S Host Simulator Transactions pane if the process hasn't been cancelled
                            if(!cancelImportFlag && egmIndex > -1)
                            {
                                // Add to messages pane
                                mainForm.AddToG2SMessagesListView(egmIndex,
                                    msgClass + ((msgCommand != "") ? "." : "") + msgCommand,
                                    msgDeviceId, msgCommandId, msgSessionId, msgDirection, msgDateTime, soapMsg);

                                // Add to event pane if an eventHandler.eventReport
                                if(msgClass.Replace(g2SNs + ":", "") == "eventHandler" &&
                                   msgCommand.Replace(g2SNs + ":", "") == "eventReport")
                                {
                                    mainForm.AddToEventsListView(egmIndex,
                                        xmlMsg.GetElementsByTagName("eventReport", G2SMessageUri)[0].Attributes[
                                            "deviceClass", G2SMessageUri].Value,
                                        xmlMsg.GetElementsByTagName("eventReport", G2SMessageUri)[0].Attributes[
                                            "deviceId", G2SMessageUri].Value,
                                        xmlMsg.GetElementsByTagName("eventReport", G2SMessageUri)[0].Attributes[
                                            "eventId", G2SMessageUri].Value,
                                        xmlMsg.GetElementsByTagName("eventReport", G2SMessageUri)[0].Attributes[
                                            "eventCode", G2SMessageUri].Value,
                                        (xmlMsg.GetElementsByTagName("eventReport", G2SMessageUri)[0].Attributes[
                                            "eventText", G2SMessageUri] == null)
                                            ? classesImplemented.GetEventText(
                                                xmlMsg.GetElementsByTagName("eventReport", G2SMessageUri)[0].Attributes[
                                                    "eventCode", G2SMessageUri].Value)
                                            : xmlMsg.GetElementsByTagName("eventReport", G2SMessageUri)[0].Attributes[
                                                "eventText", G2SMessageUri].Value,
                                        xmlMsg.GetElementsByTagName("eventReport", G2SMessageUri)[0].Attributes[
                                            "eventDateTime", G2SMessageUri].Value,
                                        soapMsg);
                                }

                                // Add to error pane if an error
                                if(error[0].Length > 0)
                                {
                                    mainForm.AddToErrorsListView(egmIndex, error[0], error[1], msgDateTime, soapMsg);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message + "\n\n" + e.StackTrace);
                if(egmIndex > -1 && !cancelImportFlag)
                {
                    mainForm.AddToG2SMessagesListView(egmIndex, "Error Processing Message", "", "", "", "", "", soapMsg);
                }
            }
        }

        /// <summary>
        /// Get inner text of an xml element
        /// </summary>
        /// <param name="element">Name of the desired element</param>
        /// <param name="xmlEnv">Xml Document</param>
        /// <param name="data">1 - Inner Text; 2 - Inner XML</param>
        /// <returns>Desired text or xml values</returns>
        private string getInnerXml(string element, ref XmlDocument xmlEnv, int data)
        {
            switch (data)
            {
                // Get InnerText of selected element in sent xml document
                case 1:
                    if(xmlEnv.GetElementsByTagName(element, G2SSoapUri).Count > 0)
                    {
                        return xmlEnv.GetElementsByTagName(element, G2SSoapUri)[0].InnerText;
                    }
                    if(xmlEnv.GetElementsByTagName(element, G2SMessageUri).Count > 0)
                    {
                        return xmlEnv.GetElementsByTagName(element, G2SMessageUri)[0].InnerText;
                    }
                    break;
                // Get InnerXML of selected element in sent xml document
                case 2:
                    if(xmlEnv.GetElementsByTagName(element, G2SSoapUri).Count > 0)
                    {
                        return xmlEnv.GetElementsByTagName(element, G2SSoapUri)[0].InnerXml;
                    }
                    if(xmlEnv.GetElementsByTagName(element, G2SMessageUri).Count > 0)
                    {
                        return xmlEnv.GetElementsByTagName(element, G2SMessageUri)[0].InnerXml;
                    }
                    break;

            }
            return "";
        }

        /// <summary>
        /// Get the namespace prefix
        /// </summary>
        /// <param name="doc">XML document</param>
        public void GetG2SPrefix(XmlDocument doc)
        {
            if(doc.DocumentElement != null)
            {
                var attr = doc.DocumentElement.Attributes.Cast<XmlAttribute>().FirstOrDefault(a => a.Value.Contains("www.gamingstandards.com"));
                if (attr != null)
                {
                    g2SNs = attr.LocalName;
                }
            }
        }

        /// <summary>
        /// Check the file to find regString, such as Envelope or g2sMessage, to determine if file can be imported
        /// </summary>
        /// <param name="regString">Regular Expression patter to find</param>
        /// <param name="f">File name of potential imported file</param>
        /// <returns></returns>
        static bool CheckForMessage(Regex regString, string f)
        {
            bool found = false;
            using (var r = new StreamReader(f))
            {
                string line;
                while ((line = r.ReadLine()) != null)
                {
                    // Search for regular expression, break upon success
                    if (regString.IsMatch(line))
                    {
                        found = true;
                        break;
                    }
                }
                r.Close();
                r.Dispose();
            }
            return found;
        }
        #endregion Import Functions

        #region Helper Classes

        /// <summary>
        /// Class to report progress
        /// </summary>
        private class UiProgress
        {
            public UiProgress(long lines, long maxlines, string progress)
            {
                Lines = lines;
                Maxlines = maxlines;
                Progress = progress;
            }
            public readonly long Lines;
            public readonly long Maxlines;
            public readonly string Progress;
        }


        /// <summary>
        /// Class to report exception
        /// </summary>
        private class UiError
        {
            public UiError(Exception ex)
            {
                Msg = ex.Message; Result = DialogResult.Cancel;
            }
            public readonly string Msg;
            public DialogResult Result;
        }

        /// <summary>
        /// Custom exception to throw at will when errors occur during import
        /// </summary>
        class InvalidFile : ApplicationException
        {
            public InvalidFile(string message) : base(message) { }
        }

        #endregion Helper Classes
    }
}
