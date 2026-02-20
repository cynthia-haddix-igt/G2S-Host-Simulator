using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

namespace G2S_Host_Simulator 
{
    public partial class DisplayMessageForm : Form
    {
        #region Private Fields

        /// <summary>
        /// List of messages to be displayed.
        /// </summary>
        private List<string> sMsgs;

        /// <summary>
        /// Reference to the main form.
        /// </summary>
        private G2SHostSimMainForm mainForm;

        /// <summary>
        /// Start index of find.
        /// </summary>
        private int start;

        /// <summary>
        /// Found text index
        /// </summary>
        private int indexOfSearchText;

        /// <summary>
        /// Loop search from end
        /// </summary>
        private bool searchLoop;

        /// <summary>
        /// G2S namespace URI.
        /// </summary>
        private string g2sSoapURI = "http://www.gamingstandards.com/wsdl/g2s/v1.0";

        /// <summary>
        /// Calling ListView window.
        /// </summary>
        LvName callerLV;

        /// <summary>
        /// Flag to state whether a search is actively in progress.
        /// </summary>
        private bool searching;

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Initialiezes the component and determines if the combined lenght of the messages is greater than 100000 characters.
        /// If the length is greater it disables the XML message view, otherwise all three views are available. It invokes radioButton_Enter.
        /// </summary>
        /// <param name="msgs">List of messages to be displayed.</param>
        /// <param name="formRef">Reference to the main form.</param>
        /// <param name="callingLv">The ListView from which the message came.</param>
        public DisplayMessageForm(List<string> msgs, G2SHostSimMainForm formRef, LvName callingLv)
        {
            InitializeComponent();
            sMsgs = msgs;
            mainForm = formRef;
            callerLV = callingLv;
            DisplayMessages();
        }

        /// <summary>
        /// Enable or disable the Previous button.
        /// </summary>
        /// <param name="prevDisabled">Boolean flag to toggle button.</param>
        public void PrevButtonDisabled(bool prevDisabled)
        {
            PrevButton.Enabled = !prevDisabled;
        }

        /// <summary>
        /// Enable or disable the Next button.
        /// </summary>
        /// <param name="nextDisabled">Boolean flag to toggle button.</param>
        public void NextButtonDisabled(bool nextDisabled)
        {
            NextButton.Enabled = !nextDisabled;
        }

        /// <summary>
        /// Search the richtextbox for string, given the start and end points
        /// </summary>
        /// <param name="txtToSearch">string to find</param>
        /// <param name="searchStart">start position</param>
        /// <param name="searchEnd">end position</param>
        /// <returns></returns>
        public int FindMyText(string txtToSearch, int searchStart, int searchEnd)
        {
            if(searchStart > 0 && searchEnd > 0 && indexOfSearchText >= 0)
            {
                richTextBox1.Undo();
            }

            int retVal = -1;
            if(searchStart >= 0 && indexOfSearchText >= 0 && (searchEnd > searchStart || searchEnd == -1))
            {
                indexOfSearchText = richTextBox1.Find(txtToSearch, searchStart, searchEnd, RichTextBoxFinds.None);
                retVal = indexOfSearchText;
            }
            return retVal;
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Display the selected messages.
        /// </summary>
        private void DisplayMessages()
        {
            Cursor = Cursors.Arrow;

            // Determine if the combined length of the messages is greater than 100000 characters
            int msgsLength = 0;
            foreach (string msg in sMsgs)
            {
                msgsLength += msg.Length;
                if(msgsLength > 100000)
                {
                    break;
                }
            }

            // View set to XML message
            if (Properties.Settings.Default.radioViewMessageXML)
            {
                // If the combined lenght of the messasges is greater than 100000 characters
                // then set the view to XML message + SOAP envelope and disable the XML message radio button
                // otherwise color and format the XML messages before displaying them
                if(msgsLength > 100000)
                {
                    xmlRadioButton.Checked = false;
                    xmlSoapRadioButton.Checked = true;
                    xmlRadioButton.Enabled = false;
                    radioButton_Enter(xmlSoapRadioButton, null);
                }
                else
                {
                    radioButton_Enter(xmlRadioButton, null);
                }
            }
            // View set to XML message + SOAP envelope
            else if (Properties.Settings.Default.radioViewMessageSOAP_XML)
            {
                // Enable/disable the XML message radio button based on the lenght of msgs
                xmlRadioButton.Enabled = (msgsLength <= 100000);
                // Color and format the messages before displaying them
                radioButton_Enter(xmlSoapRadioButton, null);
            }
        }

        /// <summary>
        /// Clear messages on form close
        /// </summary>
        private void DisplayMessageForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            sMsgs.Clear();
            sMsgs = null;
        }

        /// <summary>
        /// Process Alt-P for previous message and Alt-N for next message
        /// </summary>
        private void DisplayMessageForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode.ToString() == "P")
            {
                if(PrevButton.Enabled)
                {
                    PrevButton_Click(PrevButton, null);
                }
                e.Handled = true;
            }
            else if (e.Alt && e.KeyCode.ToString() == "N")
            {
                if(NextButton.Enabled)
                {
                    NextButton_Click(NextButton, null);
                }
                e.Handled = true;
            }
        }
        
        /// <summary>
        /// Updates the bound settings to indicate the last selected radio button.
        /// If the view is set to XML message + SOAP envelope + HTTP header append each message to the rich text box.
        /// Otherwise, it passes each SOAP/XML message to displayMessage function to format and color it.
        /// </summary>
        private void radioButton_Enter(object sender, EventArgs e) 
        {
            // Update the settings to indicate the last selected radio button
            Properties.Settings.Default.radioViewMessageSOAP_XML = sender.Equals(xmlSoapRadioButton);
            Properties.Settings.Default.radioViewMessageXML = sender.Equals(xmlRadioButton);

            Cursor = Cursors.WaitCursor;
            // Pull focus away to prevent scrolling
            lblFind.Focus();
            richTextBox1.Clear();

            // Display messages in XML message + SOAP envelope view
            if (xmlSoapRadioButton.Checked)
            {
                richTextBox1.WordWrap = false;
                foreach(string msg in sMsgs.Where(msg => msg.Contains("<?xml")))
                {
                    DisplayMessage(msg);
                    // Place vertical space between messages
                    richTextBox1.AppendText("\n\n");
                }
            }
            // display messages in XML message view
            else if (xmlRadioButton.Checked) 
            {
                XmlDocument xEnv = new XmlDocument();
                richTextBox1.WordWrap = false;
                foreach(string msg in sMsgs.Where(msg => msg.Contains("<?xml")))
                {
                    try
                    {
                        xEnv.LoadXml(msg);
                    }
                    catch (XmlException ex) {
                        Console.WriteLine(ex.ToString());
                        return;
                    }
                        
                    // Pass the G2S message to displayMessage
                    if (!xEnv.InnerXml.Contains("<SOAP-ENV:Envelope")) {
                        // If no SOAP env (websocket), display message whole
                        DisplayMessage(msg);
                        richTextBox1.AppendText("\n\n");
                    }
                    else if (xEnv.GetElementsByTagName("g2sRequest", g2sSoapURI)[1] != null)
                    {
                        DisplayMessage(xEnv.GetElementsByTagName("g2sRequest", g2sSoapURI)[1].InnerText);
                        // Place vertical space between messages
                        richTextBox1.AppendText("\n\n");
                    }
                    else if (xEnv.GetElementsByTagName("g2sResponse", g2sSoapURI)[0] != null)
                    {
                        DisplayMessage(xEnv.GetElementsByTagName("g2sResponse", g2sSoapURI)[0].InnerText);
                        // Place vertical space between messages
                        richTextBox1.AppendText("\n\n");
                    }
                }
            }

            // Return focus
            richTextBox1.Focus();
            Cursor = Cursors.Arrow;
        }

        /// <summary>
        /// Displays the messages with XML colors and indentation if the messages do not contain malformed XML.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sMsg">XML messages to display</param>
        private void DisplayMessage(string sMsg)
        {
            var xMsg = new XmlDocument();
            try 
            {
                // Convert string to linq xml
                var doc = XDocument.Parse(sMsg);

                // Alphabetize attributes if requested
                if (alphabetizeMenuItem.Checked)
                {
                    // Loop through elements
                    foreach (XElement elem in doc.Descendants())
                    {
                        // Sort attributes alphabetically
                        var attr = elem.Attributes().ToList();
                        elem.Attributes().Remove();
                        attr.Sort((a, b) => a.Name.LocalName.CompareTo(b.Name.LocalName));
                        elem.Add(attr);
                    }
                }

                using(var xmlReader = doc.CreateReader())
                {
                    xMsg.Load(xmlReader);
                }

                // Display Declaration
                DisplayNode(xMsg.CreateXmlDeclaration("1.0", "UTF-8", null), "");

                lblFind.Focus();
                // Display each node
                foreach(XmlNode x in xMsg.ChildNodes)
                {
                    DisplayNode(x, "");
                }
            }
            catch (XmlException)
            {
                richTextBox1.AppendText(sMsg);
            }
        }

        /// <summary>
        /// Colors, indents and displays recursively each node contained in the sMsg.ChildNodes.
        /// </summary>
        /// @Nic Herndon
        /// <param name="xNode">Node to display</param>
        /// <param name="indent">Indent of this node</param>
        private void DisplayNode(XmlNode xNode, string indent) 
        {
            switch (xNode.NodeType) 
            {
                case XmlNodeType.XmlDeclaration:
                    #region XmlDeclaration
                    int sIndex;
                    int eIndex;
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "<?";
                    richTextBox1.SelectionColor = Color.Brown; richTextBox1.SelectedText = "xml ";
                    richTextBox1.SelectionColor = Color.Red; richTextBox1.SelectedText = "version";
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "=";
                    richTextBox1.SelectionColor = Color.Black; richTextBox1.SelectedText = "\"";
                    sIndex = xNode.Value.IndexOf("\"");
                    eIndex = xNode.Value.IndexOf("\"", sIndex + 1);
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = xNode.Value.Substring(sIndex + 1, eIndex - sIndex - 1);
                    richTextBox1.SelectionColor = Color.Black; richTextBox1.SelectedText = "\" ";
                    richTextBox1.SelectionColor = Color.Red; richTextBox1.SelectedText = "encoding";
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "=";
                    richTextBox1.SelectionColor = Color.Black; richTextBox1.SelectedText = "\"";
                    sIndex = xNode.Value.IndexOf("\"", eIndex + 1);
                    eIndex = xNode.Value.IndexOf("\"", sIndex + 1);
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = xNode.Value.Substring(sIndex + 1, eIndex - sIndex - 1);
                    richTextBox1.SelectionColor = Color.Black; richTextBox1.SelectedText = "\"";
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "?>\n";
                    break;
                    #endregion
                case XmlNodeType.Element:
                    #region Element
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = indent + "<";
                    richTextBox1.SelectionColor = Color.Brown; richTextBox1.SelectedText = xNode.Name;
                    if (xNode.Attributes != null)
                    {
                        foreach(XmlAttribute a in xNode.Attributes)
                        {
                            DisplayNode(a, indent);
                        }
                    }
                    // 0 - empty, 1 - has subelements, 2 - has text, 3 - has text and subelements
                    int element = 0;
                    foreach (XmlNode n in xNode.ChildNodes) 
                    {
                        // if this element has subelements
                        if (n.NodeType == XmlNodeType.Element) 
                        {
                            if(element == 0)
                            {
                                element = 1;
                            }
                            else if(element == 2)
                            {
                                element = 3;
                            }
                        }
                        // if this element has text
                        else if (n.NodeType == XmlNodeType.Text) 
                        {
                            if(element == 0)
                            {
                                element = 2;
                            }
                            if(element == 1)
                            {
                                element = 3;
                            }
                        }
                    }
                    // if this element has text
                    if (element > 1) 
                    {
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = ">";
                        // display the text if this element has text
                        foreach(var n in xNode.ChildNodes.Cast<XmlNode>().Where(n => n.NodeType == XmlNodeType.Text))
                        {
                            DisplayNode(n, indent);
                        }
                        // if this element has subelements, as well
                        if (element > 2) 
                        {
                            richTextBox1.SelectedText = "\n";
                            // display the subelements if this element has subelements
                            foreach(var n in xNode.ChildNodes.Cast<XmlNode>().Where(n => n.NodeType == XmlNodeType.Element))
                            {
                                DisplayNode(n, indent + "  ");
                            }
                            richTextBox1.SelectedText = indent;
                        }
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "</";
                        richTextBox1.SelectionColor = Color.Brown; richTextBox1.SelectedText = xNode.Name;
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = ">\n";
                    }
                    // if this element has only subelements
                    else if (element == 1) 
                    {
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = ">\n";
                        // display the subelements if this element has subelements
                        foreach (var n in xNode.ChildNodes.Cast<XmlNode>().Where(n => n.NodeType == XmlNodeType.Element)) 
                        {
                            DisplayNode(n, indent + "  ");
                        }
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = indent + "</";
                        richTextBox1.SelectionColor = Color.Brown; richTextBox1.SelectedText = xNode.Name;
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = ">\n";
                    }
                    // if this element has no subelements and no text
                    else 
                    {
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "/>\n";
                    }
                    break;
                    #endregion
                case XmlNodeType.Attribute:
                    #region Attribute
                    richTextBox1.SelectionColor = Color.Red; richTextBox1.SelectedText = " " + xNode.Name;
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "=";
                    richTextBox1.SelectionColor = Color.Black; richTextBox1.SelectedText = "\"";
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = xNode.Value;
                    richTextBox1.SelectionColor = Color.Black; richTextBox1.SelectedText = "\"";
                    break;
                    #endregion
                case XmlNodeType.Text:
                    #region Text
                    richTextBox1.SelectionColor = Color.Black; 
                    richTextBox1.SelectedText = xNode.InnerText.Replace("&apos;", "'");
                    break;
                    #endregion
            }
        }

        /// <summary>
        /// Show next message
        /// </summary>
        private void NextButton_Click(object sender, EventArgs e)
        {
            Tuple<List<string>, bool, bool> tuple = mainForm.DisplayMsgListView("next", callerLV);
            sMsgs = tuple.Item1;
            PrevButtonDisabled(tuple.Item2);
            NextButtonDisabled(tuple.Item3);
            DisplayMessages();
        }

        /// <summary>
        /// Show previous message
        /// </summary>
        private void PrevButton_Click(object sender, EventArgs e)
        {
            Tuple<List<string>, bool, bool> tuple = mainForm.DisplayMsgListView("previous", callerLV);
            sMsgs = tuple.Item1;
            PrevButtonDisabled(tuple.Item2);
            NextButtonDisabled(tuple.Item3);
            DisplayMessages();
        }

        /// <summary>
        /// Find text in message
        /// </summary>
        private void btnFind_Click(object sender, EventArgs e)
        {
            if (txbFind.Text.Length > 0 && !searching)
            {
                searching = true;
                int startindex = FindMyText(txbFind.Text.Trim(), start, richTextBox1.Text.Length);
                // If found
                if (startindex >= 0)
                {
                    int endindex = txbFind.Text.Length;
                    richTextBox1.HideSelection = false;
                    richTextBox1.Focus();
                    richTextBox1.Select();
                    richTextBox1.SelectionBackColor = Color.Yellow;
                    richTextBox1.SelectionStart = startindex;
                    richTextBox1.SelectionLength = endindex;
                    richTextBox1.ScrollToCaret();
                    richTextBox1.Select(startindex + endindex, 0);
                    txbFind.Focus();
                    start = startindex + endindex;
                    if (searchLoop == false)
                    {
                        lblFind.Text = "Click \"Find\" for next occurrence";
                        lblFind.ForeColor = Color.MediumBlue;
                    }
                    else
                    {
                        lblFind.Text = "Looped back to first occurrence";
                        lblFind.ForeColor = Color.CornflowerBlue;
                        searchLoop = false;
                    }
                    lblFind.Visible = true;
                }
                // If end of list, go to first.
                else if (lblFind.Text == "Text not found." && lblFind.Visible)
                {
                    start = 0;
                    indexOfSearchText = 0;
                    searchLoop = true;
                    btnFind_Click(sender, e);
                }
                // If no more occurrences found.
                else
                {
                    lblFind.Text = "Text not found.";
                    lblFind.ForeColor = Color.Firebrick;
                    lblFind.Visible = true;
                }
                searching = false;
            }
            else
            {
                lblFind.Visible = false;
            }
            searching = false;
        }

        /// <summary>
        /// Clear any highlights when search text is changed
        /// </summary>
        private void txbFind_TextChanged(object sender, EventArgs e)
        {
            lblFind.Visible = false;
            richTextBox1.Select(0, 0);
            start = 0;
            indexOfSearchText = 0;
        }

        /// <summary>
        /// Search for text on Enter key, if an active search is not in progress
        /// </summary>
        private void txbFind_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter && !searching)
            {
                btnFind_Click(sender, e);
            }
        }
        
        /// <summary>
        /// Save contents of richtextbox to rtf file
        /// </summary>
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.DefaultExt = "*.rtf";
            saveFile.Filter = "RTF Files|*.rtf";
            saveFile.Title = "Save Messages to File";
            saveFile.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            if (saveFile.ShowDialog() == DialogResult.OK && saveFile.FileName.Length > 0)
            {
                richTextBox1.SaveFile(saveFile.FileName, RichTextBoxStreamType.RichText);
            }
        }

        /// <summary>
        /// OK button to close form
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Check alphabetize attributes menu item
        /// </summary>
        private void alphabetizeMenuItem_Click(object sender, EventArgs e)
        {
            alphabetizeMenuItem.Checked = !alphabetizeMenuItem.Checked;
            DisplayMessages();
        }

        #endregion Private Methods
    }
}