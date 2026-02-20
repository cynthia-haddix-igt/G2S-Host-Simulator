using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Xml;

namespace G2S_Host_Simulator {
    public partial class FormEditResponse : Form {
        private string cmd,                         // response to be edited
                       appPath;                     // path to the folder containing the 'response details.xml' file.
        public XmlDocument responseDetails;         // 'response details.xml'

        /// <summary>
        /// Initializes form and the XMLEditor, subscribes to the events OnBeginEditing and OnEndEditing, and loads the 'response details.xml'
        /// into responseDetails.
        /// </summary>
        /// <param name="classCommands">(G2S class, (command1, command2, ...)) pairs of class names and host commands implemented</param>
        /// <param name="schema">(G2S class name, reference to its associate XML schema loaded in memory)</param>
        /// <param name="nameSpace">(reference to XML schema loaded in memory, its associated namespace)</param>
        /// <param name="appPath">Path to the folder containing the 'response details.xml' file.</param>
        public FormEditResponse(Dictionary<string, string[]> classCommands, Dictionary<string, XmlDocument> schema, Dictionary<XmlDocument, string> nameSpace, string appPath) {
            InitializeComponent();
            XMLEditor.InitializeControl(classCommands, schema, nameSpace, Application.StartupPath);
            XMLEditor.OnBeginEditing += new XMLEditor.UserControlXMLEditor.BeginEditing(XMLEditor_OnBeginEditing);
            XMLEditor.OnEndEditing += new XMLEditor.UserControlXMLEditor.EndEditing(XMLEditor_OnEndEditing);
            responseDetails = new XmlDocument();
            this.appPath = appPath;
            responseDetails.Load(appPath + "/response details.xml");
            
        }

        /// <summary>
        /// Instructs the XMLEditor to display the indicated response.
        /// </summary>
        /// <param name="cmd">Response name.</param>
        public void setCommand(string cmd) {
            this.cmd = cmd;
            XMLEditor.Command(responseDetails.GetElementsByTagName(cmd)[0].ParentNode);
        }

        /// <summary>
        /// Gets and returns the response elements and attributes of the indicated response.
        /// </summary>
        /// <param name="cmd">Response name (e.g., verificationResultAck).</param>
        /// <returns>e.g., <g2s:gat><g2s:verificationResultAck g2s:transactionId="" g2s:verificationId=""><g2s:componentAck g2s:componentId="" g2s:passed="true" /></g2s:verificationResultAck></g2s:gat></returns>
        public string getCommand(string cmd) {
        
            return     xG2SCmd(responseDetails.GetElementsByTagName(cmd)[0].ParentNode);
                
        }

        /// <summary>
        /// If any changes have been applied to the response, it saves the changes in 'response details.xml' file.
        /// </summary>
        private void buttonOK_Click(object sender, EventArgs e) {
            // if any changes have been made to the response
            if (XMLEditor.g2sCmd.ChildNodes[1].InnerXml.Replace(" xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"", "").Replace("g2s:", "") !=
                responseDetails.GetElementsByTagName(cmd)[0].ParentNode.OuterXml) {
                string respDetails = "<?xml version=\"1.0\" encoding=\"utf-8\"?><responseDetails>";
                foreach (XmlNode xcls in responseDetails.ChildNodes[1].ChildNodes) {
                    respDetails += "<" + xcls.Name + ">";
                    foreach (XmlNode xcmd in xcls.ChildNodes) {
                        if (xcmd.Name != cmd)
                            respDetails += xCmd(xcmd);
                        else
                            respDetails += xCmd(XMLEditor.g2sCmd.ChildNodes[1].ChildNodes[0].ChildNodes[0]).Replace("g2s:", "");
                    }
                    respDetails += "</" + xcls.Name + ">";
                }
                respDetails += "</responseDetails>";
                responseDetails = new XmlDocument();
                responseDetails.LoadXml(respDetails);

                FileStream scriptFile = new FileStream(appPath + "/response details.xml", FileMode.Truncate, FileAccess.ReadWrite);
                scriptFile.Write(Encoding.ASCII.GetBytes(responseDetails.InnerXml), 0, responseDetails.InnerXml.Length);
                scriptFile.Close();
            }
        }

        /// <summary>
        /// Recursively adds and returns the response elements, attributes, and attributes' values.
        /// </summary>
        /// <param name="xcmd">Reference to the XML node of the response to be edited.</param>
        /// <returns>e.g., <gat><verificationResultAck transactionId="" verificationId=""><componentAck componentId="" passed="true" /></verificationResultAck></gat></returns>
        private string xCmd(XmlNode xcmd) {
            string cmd = "";
            switch (xcmd.NodeType) {
                case XmlNodeType.Element:
                    cmd += "<" + xcmd.Name;
                    foreach (XmlAttribute a in xcmd.Attributes)
                        cmd += xCmd(a);
                    if (xcmd.ChildNodes.Count != 0) {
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
        /// Recursively adds and returns the response elements, attributes, and attributes' values along with the g2s namespace.
        /// </summary>
        /// <param name="xcmd">Reference to the XML node of the response to be edited.</param>
        /// <returns>e.g., <g2s:gat><g2s:verificationResultAck g2s:transactionId="" g2s:verificationId=""><g2s:componentAck g2s:componentId="" g2s:passed="true" /></g2s:verificationResultAck></g2s:gat></returns>
        private string xG2SCmd(XmlNode xcmd) {
            string cmd = "";
            switch (xcmd.NodeType) {
                case XmlNodeType.Element:
                    cmd += "<g2s:" + xcmd.Name;
                    foreach (XmlAttribute a in xcmd.Attributes)
                        cmd += xG2SCmd(a);
                    if (xcmd.ChildNodes.Count != 0) {
                        cmd += ">";
                        foreach (XmlNode n in xcmd.ChildNodes)
                            cmd += xG2SCmd(n);
                        cmd += "</g2s:" + xcmd.Name + ">";
                    }
                    else
                        cmd += " />";
                    break;
                case XmlNodeType.Attribute:
                    cmd += " g2s:" + xcmd.Name + "=\"" + xcmd.Value + "\"";
                    break;
            }
            return cmd;
        }

        /// <summary>
        /// Disables the Send Command, Cancel, and Edit Command buttons.
        /// </summary>
        private void XMLEditor_OnBeginEditing(object sender, EventArgs e) {
            buttonCancel.Enabled = buttonOK.Enabled = false;
        }

        /// <summary>
        /// Enables the Send Command, Cancel, and Edit Command buttons.
        /// </summary>
        private void XMLEditor_OnEndEditing(object sender, EventArgs e) {
            buttonCancel.Enabled = buttonOK.Enabled = true;
        }
    }
}