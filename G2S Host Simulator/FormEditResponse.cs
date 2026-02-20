using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using XmlSchemaDoc;
using G2S_Host_Simulator.ProtocolObjects;

namespace G2S_Host_Simulator
{
    public partial class FormEditResponse : Form
    {
        #region Private Fields

        /// <summary>
        /// Running list of current responses.
        /// </summary>
        private readonly XmlDocument responseDetails = new XmlDocument();

        /// <summary>
        /// The response command under edit.
        /// </summary>
        private string responseCommand;

        /// <summary>
        /// The corresponding request command.
        /// </summary>
        private string requestCmd;

        /// <summary>
        /// The class level xml node.
        /// </summary>
        private XmlNode classLevelAttrNode;

        /// <summary>
        /// Boolean flag if this is a host ping and not a request-response pair.
        /// </summary>
        private bool hostPingFlag;

        /// <summary>
        /// Instance of Protocol Implemented.
        /// </summary>
        private readonly ProtocolImplemented classesImplemented;

        /// <summary>
        /// Reference to the XmlSchemaList object.
        /// </summary>
        private readonly XmlSchemaList schemaList;

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Initializes form and the XMLEditor.
        /// </summary>
        public FormEditResponse()
        {
            InitializeComponent();

            // Initialize the XMLEditor
            classesImplemented = ProtocolImplemented.Instance;
            schemaList = XmlSchemaList.Instance;

            var schemaPath = Path.Combine(Application.StartupPath,
                classesImplemented.SchemaMode == SchemaMode.Italy ? "schemasItaly" : "schemas");
            XMLEditor.InitializeControl(classesImplemented.GetHostCommandList(), classesImplemented.GetNamespaceList(), schemaPath, true);
            XMLEditor.SetSchemaMode((int)classesImplemented.SchemaMode);

            responseDetails.InsertBefore(responseDetails.CreateXmlDeclaration("1.0", "UTF-8", null), responseDetails.DocumentElement);
            var root = responseDetails.CreateElement("responseDetails");
            responseDetails.AppendChild(root);

            // Loop through each class and response
            foreach(var cls in classesImplemented.ClassesInCurrentMode())
            {
                foreach(var resp in classesImplemented.ResponsesInCurrentMode(cls.Name))
                {
                    AddXmlFragment(classesImplemented.GetResponseXml(cls.Name, resp.Name));
                }
            }

            // Add host heartbeats
            foreach(var heartbeat in classesImplemented.HeartbeatsInCurrentMode())
            {
                AddXmlFragment(heartbeat);
            }
        }

        /// <summary>
        /// Instructs the XMLEditor to display the indicated response.
        /// </summary>
        /// <param name="cls">Class name.</param>
        /// <param name="reqResCmd">Response name.</param>
        public void SetCommand(string cls, string reqResCmd)
        {
            // This is a request-response pair.
            if(reqResCmd.Contains("-"))
            {
                requestCmd = reqResCmd.Split('-')[0].Trim();
                responseCommand = reqResCmd.Split('-')[1].Trim();
            }
            // This is a host ping.
            else
            {
                hostPingFlag = true;
                requestCmd = "";
                responseCommand = reqResCmd;
            }

            try
            {
                classLevelAttrNode = GetCommandNode(responseCommand);
                if(classLevelAttrNode == null || classLevelAttrNode.ParentNode == null)
                {
                    MessageBox.Show(responseCommand + " was not found in the response details.");
                }
                else
                {
                    XMLEditor.Command((classLevelAttrNode.ParentNode));
                }
            }
            catch(Exception e)
            {
                MessageBox.Show(String.Format("There was an error find the request: {0}\n\n{1}\n{2}", reqResCmd, e.Message, e.StackTrace));
            }
        }

        /// <summary>
        /// Create an XmlNode for the class element.
        /// </summary>
        /// <param name="cls">Class name.</param>
        /// <returns>XmlNode for the class element.</returns>
        public XmlNode ConvertToNode(string cls)
        {
            var tempDoc = new XmlDocument();
            tempDoc.LoadXml("<" + GetNamespace(cls) + "/>");
            XmlNode tempNode = tempDoc.FirstChild;
            if (!hostPingFlag)
            {
                Helper.AddAttribute(null, null, "request", requestCmd, tempNode);
            }

            return tempNode;
        }

        /// <summary>
        /// Append the list of namespaces to the class name.
        /// </summary>
        /// <param name="cls">The name of the class.</param>
        /// <returns>[Class] [List of namespaces]</returns>
        public string GetNamespace(string cls)
        {
            var doc = schemaList.GetSchemaFromClass(cls.Split(':')[1]);
            if (doc != null)
            {
                var xmlAttributeCollection = doc.GetElementsByTagName("xs:schema")[0].Attributes;
                if(xmlAttributeCollection != null)
                {
                    cls = xmlAttributeCollection.Cast<XmlAttribute>()
                        .Where(attr => attr.Name.Contains("xmlns:"))
                        .Aggregate(cls, (current, attr) => current + String.Format(" {0}=\"{1}\"", attr.Name, attr.Value));
                }
            }
            return cls;
        }

        /// <summary>
        /// Gets and returns the response elements and attributes of the indicated response.
        /// </summary>
        /// <param name="cls">G2S class.</param>
        /// <param name="cmd">Response command (e.g., verificationResultAck).</param>
        /// <returns>Xml of response in string form, e.g.,
        ///     <![CDATA[ <g2s:gat><g2s:verificationResultAck g2s:transactionId="" g2s:verificationId=""><g2s:componentAck g2s:componentId="" g2s:passed="true" /></g2s:verificationResultAck></g2s:gat> ]]>
        /// </returns>
        public string GetCommand(string cls, string cmd)
        {
            var xcmdVal = String.Empty;
            var tempNode = GetCommandNode(cmd.Split('-')[1].Trim());

            // Correction for schema reading of igtLicensingSecurityData:licenseResponsePayload
            if (tempNode != null)
            {
                xcmdVal = xG2SCmd(tempNode);
                if(xcmdVal.Contains("licenseResponsePayload"))
                {
                    xcmdVal = xcmdVal.Replace("igtLicensing:", "igtLicensingSecurityData:");
                }
            }

            return String.Format("<{0}>{1}</{2}>", 
                GetNamespace(cls), 
                (tempNode != null && !string.IsNullOrEmpty(xcmdVal)) ? xcmdVal : cmd.Split('-')[1].Trim(), 
                cls);
        }


        /// <summary>
        /// Gets and returns the response elements and attributes of the indicated response.
        /// </summary>
        /// <param name="cls">G2S class name.</param>
        /// <param name="cmd">Response name (e.g., verificationResultAck).</param>
        /// <returns>Xml of the error in string form, e.g., 
        ///     <![CDATA[ <g2s:gat><g2s:verificationResultAck g2s:transactionId="" g2s:verificationId=""><g2s:componentAck g2s:componentId="" g2s:passed="true" /></g2s:verificationResultAck></g2s:gat> ]]>
        /// </returns>
        public string GetError(string cls, string cmd)
        {
            var response = cmd.Split('-')[0].Trim();
            var tempNode = GetCommandNode(cmd.Split('-')[1].Trim()) != null 
                ? GetCommandNode(cmd.Split('-')[1].Trim()).ParentNode 
                : null;
            return (tempNode != null && tempNode.ParentNode != null)
                ? tempNode.OuterXml.Substring(tempNode.OuterXml.IndexOf('<'), tempNode.OuterXml.IndexOf('>') + 1).Replace(">", "/>").Replace("request=\"" + response + "\"", string.Empty)
                :string.Empty;
        }
        
        /// <summary>
        /// Get the command node of the string.
        /// </summary>
        /// <param name="respCmd">The response command.</param>
        /// <returns>The found response command node.</returns>
        public XmlNode GetCommandNode(string respCmd)
        {
            var nodeList = responseDetails.GetElementsByTagName(respCmd);
            return (nodeList.Count > 0) ? nodeList[0] : null;
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Add an Xml response or heartbeat node to the XmlDocument.
        /// </summary>
        /// <param name="nodeToAdd">String value of the xml node.</param>
        private void AddXmlFragment(string nodeToAdd)
        {
            try
            {
                var root = responseDetails.DocumentElement;
                var respCmdFrag = responseDetails.CreateDocumentFragment();
                respCmdFrag.InnerXml = nodeToAdd;

                // Consolidate namespace declarations
                if(root != null && respCmdFrag.FirstChild.Attributes != null)
                {
                    var toRemove = new List<XmlAttribute>();
                    // Loop through each namespace attribute in the response xml
                    foreach(var attr in respCmdFrag.FirstChild.Attributes.Cast<XmlAttribute>()
                        .Where(attr => attr.Name.Contains("xmlns")))
                    {
                        // Add the namespace declaration to the root if it hasn't been already
                        if(!root.HasAttribute(attr.Name))
                        {
                            root.SetAttribute(attr.Name, attr.Value);
                        }
                        // Mark the namespace attribute in the fragment for removal
                        toRemove.Add(attr);
                    }
                    // Remove all namespace declarations from the response xml fragment
                    foreach(var attr in toRemove)
                    {
                        respCmdFrag.FirstChild.Attributes.Remove(attr);
                    }
                }
                // Add the response to the xml
                if(root != null)
                {
                    root.AppendChild(respCmdFrag);
                }
            }
            catch(Exception) { }
        }

        /// <summary>
        /// Update a class level attribute.
        /// </summary>
        /// <param name="tempNode">The xml node to update.</param>
        /// <param name="tempNodeClassLvl">The xml node containing the new value.</param>
        /// <param name="attrName">The name of the attribute to update.</param>
        private void UpdateClassLevelAttribute(XmlNode tempNode, XmlNode tempNodeClassLvl, string attrName)
        {
            if(tempNode.Attributes != null && tempNode.Attributes[attrName] != null && tempNodeClassLvl.Attributes != null)
            {
                if(tempNodeClassLvl.Attributes[attrName] != null && tempNodeClassLvl.Attributes[attrName].Value != "[don't include]")
                {
                    tempNode.Attributes[attrName].Value = tempNodeClassLvl.Attributes[attrName].Value;
                }
                else
                {
                    tempNode.Attributes.Remove(tempNodeClassLvl.Attributes[attrName]);
                }
            }
            else if(tempNodeClassLvl.Attributes != null && tempNode.Attributes != null
                && (tempNodeClassLvl.Attributes[attrName] != null && tempNodeClassLvl.Attributes[attrName].Value != "[don't include]"))
            {
                if(attrName.Contains("g2s"))
                {
                    tempNode.Attributes.Append(responseDetails.CreateAttribute(attrName,
                        "http://www.gamingstandards.com/g2s/schemas/v1.0.3"));
                }
                else
                {
                    tempNode.Attributes.Append(responseDetails.CreateAttribute(attrName));
                }
                tempNode.Attributes[attrName].Value = tempNodeClassLvl.Attributes[attrName].Value;
            }
        }

        /// <summary>
        /// Save any changes to the protocol instance.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonOkClick(object sender, EventArgs e)
        {
            // if any changes have been made to the response
            var lastData = GetCommandNode(responseCommand).ParentNode;

            if(lastData != null 
                && (XMLEditor.g2sCmd.ChildNodes[1].InnerXml != lastData.OuterXml || ConvertToNode(lastData.Name) != classLevelAttrNode))
            {
                var newNode = responseDetails.ImportNode(XMLEditor.g2sCmd.ChildNodes[1].FirstChild, true);

                // Fix igtLicensingSecurityData.licenseResponsePayload namespace error from schema
                if (newNode.FirstChild.LocalName == "licenseResponsePayload")
                {
                    var tDoc = new XmlDocument();
                    tDoc.LoadXml(newNode.OuterXml
                        .Replace(" xmlns:igtLicensing=\"http://g2s.igt.com/licensing/v1.0.0\"", "")
                        .Replace("igtLicensing:", "igtLicensingSecurityData:"));
                    newNode = responseDetails.ImportNode(tDoc.DocumentElement, true);
                }

                var tempNodeClassLevel = responseDetails.ImportNode(ConvertToNode(lastData.Name), true);

                UpdateClassLevelAttribute(newNode, tempNodeClassLevel, "request");
                UpdateClassLevelAttribute(newNode, tempNodeClassLevel, "g2s:sessionType");
                UpdateClassLevelAttribute(newNode, tempNodeClassLevel, "g2s:sessionMore");
                UpdateClassLevelAttribute(newNode, tempNodeClassLevel, "g2s:sessionRetry");
                UpdateClassLevelAttribute(newNode, tempNodeClassLevel, "g2s:errorCode");
                UpdateClassLevelAttribute(newNode, tempNodeClassLevel, "g2s:errorText");

                var oldNode = GetCommandNode(responseCommand).ParentNode;

                try
                {
                    if(responseDetails.DocumentElement != null && oldNode != null)
                    {
                        responseDetails.DocumentElement.ReplaceChild(newNode, oldNode);

                        // Remove namespace prefixes, if they exist
                        var className = tempNodeClassLevel.Name.Contains(':')
                            ? tempNodeClassLevel.Name.Substring(tempNodeClassLevel.Name.IndexOf(':') + 1)
                            : tempNodeClassLevel.Name;
                        var responseName = responseCommand.Contains(':')
                            ? responseCommand.Substring(responseCommand.IndexOf(':') + 1)
                            : responseCommand;
                        
                        if(classesImplemented.ContainsKey(className))
                        {
                            // Strip namespace declarations from the command string
                            var rgx = new Regex(@" xmlns:[a-zA-Z0-9-]*=\""[a-zA-Z0-9\./:]*\""");
                            var strippedCmd = rgx.Replace(newNode.InnerXml, "");

                            // Update the class heartbeat
                            if(hostPingFlag)
                            {
                                classesImplemented[className].Heartbeat = strippedCmd;
                            }
                                // Update the response
                            else if(classesImplemented[className].Responses.Contains(responseName))
                            {
                                classesImplemented[className].Responses[responseName].ResponseXml = strippedCmd;
                            }
                            classesImplemented[className].ClassChanged = true;
                            classesImplemented.SaveClassXml(true);
                        }
                    }
                }
                catch(Exception exception)
                {
                    MessageBox.Show(exception.Message);
                }
            }
        }

        /// <summary>
        /// Recursively adds and returns the response elements, attributes, and attributes' .
        /// </summary>
        /// <param name="xcmd">Reference to the XML node of the response to be edited.</param>
        /// <returns>e.g., 
        ///     <![CDATA[ <g2s:gat><g2s:verificationResultAck g2s:transactionId="" g2s:verificationId=""><g2s:componentAck g2s:componentId="" g2s:passed="true" /></g2s:verificationResultAck></g2s:gat> ]]>
        /// </returns>
        private string xG2SCmd(XmlNode xcmd)
        {
            if (xcmd == null)
                return "";

            string cmd = "";
            switch (xcmd.NodeType)
            {
                case XmlNodeType.Element:
                    cmd += "<" + xcmd.Name;
                    if(xcmd.Attributes != null)
                    {
                        cmd = xcmd.Attributes.Cast<XmlAttribute>().Aggregate(cmd, (current, a) => current + xG2SCmd(a));
                    }
                    if(xcmd.ChildNodes.Count != 0)
                    {
                        cmd += ">";
                        cmd = xcmd.ChildNodes.Cast<XmlNode>().Aggregate(cmd, (current, n) => current + xG2SCmd(n));
                        // try to get only element values while ignoring innerXML with characters '<', ':', '>'
                        if(xcmd.InnerXml != "" && !xcmd.InnerXml.Contains("<")
                           && !xcmd.InnerXml.Contains(":") && !xcmd.InnerXml.Contains(">"))
                        {
                            cmd += xcmd.InnerXml;
                        }
                        cmd += "</" + xcmd.Name + ">";
                    }
                    else
                    {
                        cmd += " />";
                    }
                    break;
                case XmlNodeType.Attribute:
                    cmd += " " + xcmd.Name + "=\"" + System.Security.SecurityElement.Escape(xcmd.Value) + "\"";
                    break;
            }                
            return cmd;
        }

        /*
        /// <summary>
        /// Recursively adds and returns the response elements, attributes, and attributes' values.
        /// </summary>
        /// <param name="">Reference to the XML node of the response to be edited.</param>
        /// <returns>e.g., <gat><verificationResultAck transactionId="" verificationId=""><componentAck componentId="" passed="true" /></verificationResultAck></gat></returns>
        private string xCmd(XmlNode xcmd)
        {
            string cmd = "";
            switch (xcmd.NodeType)
            {
                case XmlNodeType.Element:
                    cmd += "<" + xcmd.Name;
                    foreach (XmlAttribute a in xcmd.Attributes)
                        cmd += xCmd(a);
                    if (xcmd.ChildNodes.Count != 0)
                    {
                        cmd += ">";
                        foreach (XmlNode n in xcmd.ChildNodes)
                            cmd += xCmd(n);
                        cmd += "</" + xcmd.Name + ">";
                    }
                    else
                        cmd += " />";
                    break;
                case XmlNodeType.Attribute:
                    cmd += " " + xcmd.Name + "=\"" + xcmd.Value + "\"";
                    break;
            }
            return cmd;
        }
        
        /// <summary>
        /// Disables the Send Command, Cancel, and Edit Command buttons.
        /// </summary>
        private void XMLEditor_OnBeginEditing(object sender, EventArgs e)
        {
            buttonCancel.Enabled = buttonOK.Enabled = false;
        }

        /// <summary>
        /// Enables the Send Command, Cancel, and Edit Command buttons.
        /// </summary>
        private void XMLEditor_OnEndEditing(object sender, EventArgs e)
        {
            buttonCancel.Enabled = buttonOK.Enabled = true;
        }
        */

        #endregion Private Methods
    }
}
