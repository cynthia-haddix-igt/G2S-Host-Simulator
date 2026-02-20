using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using G2S_Host_Simulator.ProtocolObjects;

namespace G2S_Host_Simulator
{
    public partial class FormLicensePayload : Form
    {
        #region Private Fields

        /// <summary>
        /// Payload object.
        /// </summary>
        private readonly LicensePayload payload = new LicensePayload();

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Constructor.
        /// </summary>
        public FormLicensePayload()
        {
            InitializeComponent();
            
            // Get commands for Licensing Security Data
            var payloadClass = ProtocolImplemented.Instance["igtLicensingSecurityData"];
            var payCmds = payloadClass.Requests.Select(r => r.Name).ToList();
            payCmds.AddRange(payloadClass.Requests.Select(r => r.EgmResponse).ToList());
            payCmds.AddRange(payloadClass.Responses.Select(r => r.Name).ToList());
            payCmds.AddRange(payloadClass.Responses.Select(r => r.EgmRequest).ToList());
            var payloadCommands = new Dictionary<string, string[]> { { "igtLicensingSecurityData", payCmds.ToArray() } };

            var namespaces = ProtocolImplemented.Instance.GetNamespaceList();
            foreach(var val in payloadCommands["igtLicensingSecurityData"]
                .Where(val => !namespaces.ContainsKey("igtLicensingSecurityData." + val)))
            {
                namespaces.Add("igtLicensingSecurityData." + val, "igtLicensingSecurityData");
            }

            // Initialize XMLEditor
            var schemaPath = Path.Combine(Application.StartupPath,
                ProtocolImplemented.Instance.SchemaMode == SchemaMode.Italy ? "schemasItaly" : "schemas");
            XMLEditor.InitializeControl(payloadCommands, namespaces, schemaPath, false);
            XMLEditor.SetSchemaMode((int)ProtocolImplemented.Instance.SchemaMode);
            XMLEditor.editClassOrCommandNode = true;
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Sign and encode XML from XMLEditor
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEncodeXML_Click(object sender, EventArgs e)
        {
            var namespaces = new List<string>();

            // Get generated XML command as a string
            if(XMLEditor.g2sCmd.DocumentElement != null)
            {
                foreach(XmlAttribute attr in XMLEditor.g2sCmd.DocumentElement.Attributes.Cast<XmlAttribute>()
                    .Where(attr => attr.Name.Contains("xmlns:") && !namespaces.Contains(String.Format("{0}=\"{1}\"", attr.Name, attr.Value))))
                {
                    namespaces.Add(String.Format("{0}=\"{1}\"", attr.Name, attr.Value));
                }
            }
            var cmd = XMLEditor.g2sCmd.ChildNodes[1].ChildNodes[0].InnerXml;

            // Sign generated XML command
            var cmdXml = new XmlDocument();
            cmdXml.Load(new System.IO.StringReader(cmd));
            payload.SignDocument(cmdXml);

            // Verify signed XML command and place in textboxes
            if (payload.VerifyDocument(cmdXml))
            {
                // Combine all namespaces into the first element
                var tempNode = cmdXml.FirstChild;
                cmd = cmdXml.OuterXml;
                var formatCmd = payload.FormatXml(cmd);
                var nsList = "";
                foreach (string ns in namespaces)
                {
                    if(formatCmd.IndexOf(ns) > -1)
                    {
                        nsList += " " + ns;
                    }
                    formatCmd = formatCmd.Replace(ns, "");
                }
                formatCmd = formatCmd.Replace("<" + tempNode.Name, "<" + tempNode.Name + nsList);

                // Update textboxes to signed and encypted values
                txtRegularXML.Text = "";
                DisplayMessage(formatCmd);
                txtEncodedXML.Text = payload.Base64EncodeString(txtRegularXML.Text);
                Clipboard.SetText(string.IsNullOrEmpty(txtEncodedXML.Text) ? " " : txtEncodedXML.Text);
                txtEncodedXML.SelectAll();
                txtEncodedXML.Focus();
                lblCopiedXML.Visible = true;
                tmrCopiedText.Start();
            }
            else
            {
                // Update textboxes with error message
                txtRegularXML.Text = "There was an error verifying the digital signature of the XML.";
                txtEncodedXML.Text = "";
            }

            namespaces.Clear();
        }

        /// <summary>
        /// Load generic certificate onto clipboard
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnGetCert_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(payload.getPublicCert(true));
        }

        /// <summary>
        /// Encode XML in the signed XML textbox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEncodeText_Click(object sender, EventArgs e)
        {
            txtEncodedXML.Text = payload.Base64EncodeString(txtRegularXML.Text);
        }

        /// <summary>
        /// Decode encrypted textbox into signed textbox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDecodeText_Click(object sender, EventArgs e)
        {
            txtRegularXML.Text = "";
            DisplayMessage(payload.Base64DecodeBinary(txtEncodedXML.Text).IndexOf("\r") > 0 
                ? payload.Base64DecodeBinary(txtEncodedXML.Text) 
                : payload.Base64DecodeBinary(txtEncodedXML.Text).Replace("\n", "\r\n")
                );
        }

        /// <summary>
        /// Select all text in Signed XML
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSignedSelectAll_Click(object sender, EventArgs e)
        {
            txtRegularXML.SelectAll();
            txtRegularXML.Focus();
        }

        /// <summary>
        /// Select all text in Encoded XML
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEncodedSelectAll_Click(object sender, EventArgs e)
        {
            txtEncodedXML.SelectAll();
            txtEncodedXML.Focus();
        }

        /// <summary>
        /// Copy all text in Signed XML
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSignedCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(string.IsNullOrEmpty(txtRegularXML.Text) ? " " : txtRegularXML.Text);
            txtRegularXML.SelectAll();
            txtRegularXML.Focus();
        }

        /// <summary>
        /// Copy all text in Encoded XML
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEncodedCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(string.IsNullOrEmpty(txtEncodedXML.Text) ? " " : txtEncodedXML.Text);
            txtEncodedXML.SelectAll();
            txtEncodedXML.Focus();
        }

        /// <summary>
        /// Clear all text in Signed XML
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSignedClear_Click(object sender, EventArgs e)
        {
            txtRegularXML.Clear();
        }

        /// <summary>
        /// Clear all text in Encoded XML
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEncodedClear_Click(object sender, EventArgs e)
        {
            txtEncodedXML.Clear();
        }

        /// <summary>
        /// Hide form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mnuClose_Click(object sender, EventArgs e)
        {
            ActiveForm.Hide();
        }

        /// <summary>
        /// Hide form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormLicensePayload_FormClosing(object sender, FormClosingEventArgs e)
        {
            ActiveForm.Hide();
            e.Cancel = true;
        }

        /// <summary>
        /// Hide copied text
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tmrCopiedText_Tick(object sender, EventArgs e)
        {
            lblCopiedXML.Visible = false;
            tmrCopiedText.Stop();
        }

        #endregion Private Methods

        #region Format Signed XML

        /// <summary>
        /// Display message in textbox.
        /// </summary>
        /// <param name="sMsg">The xml string to display.</param>
        private void DisplayMessage(string sMsg)
        {
            var xMsg = new XmlDocument();
            try
            {
                xMsg.LoadXml(sMsg);
                foreach(XmlNode x in xMsg.ChildNodes)
                {
                    DisplayNode(x, "");
                }
            }
            catch (XmlException)
            {
                txtRegularXML.AppendText(sMsg);
            }
        }

        /// <summary>
        /// Color code XML nodes.
        /// </summary>
        /// <param name="xNode">The XML node to display.</param>
        /// <param name="indent">The indention.</param>
        private void DisplayNode(XmlNode xNode, string indent)
        {
            switch (xNode.NodeType)
            {
                case XmlNodeType.XmlDeclaration:
                    #region XmlDeclaration
                    txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = "<?";
                    txtRegularXML.SelectionColor = Color.Brown; txtRegularXML.SelectedText = "xml ";
                    txtRegularXML.SelectionColor = Color.Red; txtRegularXML.SelectedText = "version";
                    txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = "=";
                    txtRegularXML.SelectionColor = Color.Black; txtRegularXML.SelectedText = "\"";
                    int sIndex = xNode.Value.IndexOf("\"");
                    int eIndex = xNode.Value.IndexOf("\"", sIndex + 1);
                    txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = xNode.Value.Substring(sIndex + 1, eIndex - sIndex - 1);
                    txtRegularXML.SelectionColor = Color.Black; txtRegularXML.SelectedText = "\" ";
                    txtRegularXML.SelectionColor = Color.Red; txtRegularXML.SelectedText = "encoding";
                    txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = "=";
                    txtRegularXML.SelectionColor = Color.Black; txtRegularXML.SelectedText = "\"";
                    sIndex = xNode.Value.IndexOf("\"", eIndex + 1);
                    eIndex = xNode.Value.IndexOf("\"", sIndex + 1);
                    txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = xNode.Value.Substring(sIndex + 1, eIndex - sIndex - 1);
                    txtRegularXML.SelectionColor = Color.Black; txtRegularXML.SelectedText = "\"";
                    txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = "?>\n";
                    break;
                    #endregion
                case XmlNodeType.Element:
                    #region Element
                    txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = indent + "<";
                    txtRegularXML.SelectionColor = Color.Brown; txtRegularXML.SelectedText = xNode.Name;
                    if (xNode.Attributes != null)
                        foreach (XmlAttribute a in xNode.Attributes)
                            DisplayNode(a, indent);
                    int element = 0;        // 0 - empty, 1 - has subelements, 2 - has text, 3 - has text and subelements
                    foreach (XmlNode n in xNode.ChildNodes)
                    {
                        // if this element has subelements
                        switch(n.NodeType)
                        {
                            case XmlNodeType.Element:
                                switch(element)
                                {
                                    case 0:
                                        element = 1;
                                        break;
                                    case 2:
                                        element = 3;
                                        break;
                                }
                                break;
                            case XmlNodeType.Text:
                                switch(element)
                                {
                                    case 0:
                                        element = 2;
                                        break;
                                    case 1:
                                        element = 3;
                                        break;
                                }
                                break;
                        }
                    }
                    // if this element has text
                    if (element > 1)
                    {
                        txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = ">";
                        // display the text
                        foreach(XmlNode n in from XmlNode n in xNode.ChildNodes where n.NodeType == XmlNodeType.Text select n)
                        {
                            DisplayNode(n, indent);
                        }
                        // if this element has subelements, as well
                        if (element > 2)
                        {
                            txtRegularXML.SelectedText = "\n";
                            // display the subelements
                            foreach(XmlNode n in from XmlNode n in xNode.ChildNodes where n.NodeType == XmlNodeType.Element select n)
                            {
                                DisplayNode(n, indent + "  ");
                            }
                            txtRegularXML.SelectedText = indent;
                        }
                        txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = "</";
                        txtRegularXML.SelectionColor = Color.Brown; txtRegularXML.SelectedText = xNode.Name;
                        txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = ">\n";
                    }
                    // if this element has only subelements
                    else if (element == 1)
                    {
                        txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = ">\n";
                        // display the subelements
                        foreach(XmlNode n in from XmlNode n in xNode.ChildNodes where n.NodeType == XmlNodeType.Element select n)
                        {
                            DisplayNode(n, indent + "  ");
                        }
                        txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = indent + "</";
                        txtRegularXML.SelectionColor = Color.Brown; txtRegularXML.SelectedText = xNode.Name;
                        txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = ">\n";
                    }
                    // if this element has no subelements and no text
                    else
                    {
                        txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = "/>\n";
                    }
                    break;
                    #endregion
                case XmlNodeType.Attribute:
                    #region Attribute
                    txtRegularXML.SelectionColor = Color.Red; txtRegularXML.SelectedText = " " + xNode.Name;
                    txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = "=";
                    txtRegularXML.SelectionColor = Color.Black; txtRegularXML.SelectedText = "\"";
                    txtRegularXML.SelectionColor = Color.Blue; txtRegularXML.SelectedText = xNode.Value;
                    txtRegularXML.SelectionColor = Color.Black; txtRegularXML.SelectedText = "\"";
                    break;
                    #endregion
                case XmlNodeType.Text:
                    #region Text
                    txtRegularXML.SelectionColor = Color.Black; txtRegularXML.SelectedText = xNode.InnerText;
                    break;
                    #endregion
            }
        }

        #endregion Format Signed XML

        /*
        #region XMLEditor Functions

        //-----------------------------------------
        // Function for XMLEditor
        private XmlNode AddElement(string elementName, XmlNode parent)
        {
            XmlNode node = parent.OwnerDocument.CreateElement(elementName);
            parent.AppendChild(node);
            return node;
        }

        //-----------------------------------------
        // Function for XMLEditor
        private void AddAttribute(string attributeName, string attributeValue, XmlNode parent)
        {
            XmlAttribute attribute = parent.OwnerDocument.CreateAttribute(attributeName);
            attribute.Value = attributeValue;
            parent.Attributes.Append(attribute);
        }

        //-----------------------------------------
        // Function for XMLEditor - Enable "Sign" button on edit begin
        private void XMLEditor_OnBeginEditing(object sender, EventArgs e)
        {
            btnEncodeXML.Enabled = false;
        }

        //-----------------------------------------
        // Function for XMLEditor - Disable "Sign" button on edit end
        private void XMLEditor_OnEndEditing(object sender, EventArgs e)
        {
            btnEncodeXML.Enabled = true;
        }
        #endregion XMLEditor Functions
        */
    }
}
