using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using G2S_Host_Simulator.ProtocolObjects;

namespace G2S_Host_Simulator
{
    public partial class FormInteriorScript : Form
    {
        #region Private Fields

        /// <summary>
        /// Path to the script file.
        /// </summary>
        private readonly string path;

        /// <summary>
        /// Xml document containing the script.
        /// </summary>
        private readonly XmlDocument xDoc;

        /// <summary>
        /// Script node.
        /// </summary>
        private XmlNode scriptNode;

        /// <summary>
        /// Message node.
        /// </summary>
        private XmlNode messageNode;

        /// <summary>
        /// Command Node.
        /// </summary>
        private XmlNode commandNode;

        /// <summary>
        /// Regular expression to strip namespace declarations.
        /// </summary>
        private readonly Regex regexNsDeclarations = new Regex(@" xmlns:[a-zA-Z0-9-]*=\""[a-zA-Z0-9\./:]*\""");

        /// <summary>
        /// Regular expression to strip namespace prefixes.
        /// </summary>

        private static string regexNsPrefixPattern = @"(<|</| )+([\w]+):";
        
        private readonly Regex regexNsPrefix = new Regex(regexNsPrefixPattern);   //(@"[a-zA-Z0-9-]+:");
        
        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Initializes the form and the XMLEditor control.
        /// Adds tool tips to the buttons.
        /// If this is a new script it initializes the XML document.
        /// It this is an existing script it attempts to display the first command in the script.
        /// </summary>
        /// <param name="text">"New Script" or "Open Script" - indicates the type of script to be edited.</param>
        /// <param name="sPath">Path to the script file.</param>
        /// <param name="description">Script description.</param>
        public FormInteriorScript(string text, string sPath, string description)
        {
            InitializeComponent();

            // Initialize the XMLEditor
            var schemaPath = Path.Combine(Application.StartupPath,
                ProtocolImplemented.Instance.SchemaMode == SchemaMode.Italy ? "schemasItaly" : "schemas");
            XMLEditor.InitializeControl(ProtocolImplemented.Instance.GetHostCommandList(), 
                ProtocolImplemented.Instance.GetNamespaceList(), schemaPath, false);
            XMLEditor.SetSchemaMode((int)ProtocolImplemented.Instance.SchemaMode);
            XMLEditor.OnBeginEditing += XMLEditor_OnBeginEditing;
            XMLEditor.OnEndEditing += XMLEditor_OnEndEditing;
            XMLEditor.editClassOrCommandNode = true;
            Text = text;
            path = sPath;

            #region Tooltip Setup
            // Set the tooltips
            var tt = new ToolTip();
            tt.SetToolTip(saveButton, "Save changes made to this command.");
            tt.SetToolTip(deleteButton, "Delete the current command.");
            tt.SetToolTip(insertMessageButton, "Insert message before current message.");
            tt.SetToolTip(insertCommandButton, "Insert command before current command.");
            tt.SetToolTip(appendMessageButton, "Append message after current message.");
            tt.SetToolTip(appendCommandButton, "Append command after current command.");
            tt.SetToolTip(prevMessageButton, "Display the first command in the previous message.");
            tt.SetToolTip(prevCommandButton, "Display the previous command.");
            tt.SetToolTip(nextCommandButton, "Display the next command.");
            tt.SetToolTip(nextMessageButton, "Display the first command in the next message.");
            tt.SetToolTip(FinishButton, "Exit and save the changes made to the script.");
            tt.SetToolTip(Cancel_Button, "Exit without saving the changes made to the script.");
            #endregion Tooltip Setup

            xDoc = new XmlDocument();
            // Set up for New Script
            if (text == "New Script") 
            {
                scriptNode = xDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
                xDoc.AppendChild(scriptNode);
                scriptNode = xDoc.CreateElement("script");
                xDoc.AppendChild(scriptNode);
                AddAttribute("description", description, scriptNode);
            }
            // Set up for Open Script
            else
            {
                xDoc.Load(path);
                // Strip out namespace declarations and namespace prefixes
                var scriptWithoutNamespaces = regexNsDeclarations.Replace(xDoc.OuterXml, "");
                //scriptWithoutNamespaces = regexNsPrefix.Replace(scriptWithoutNamespaces, "");
                scriptWithoutNamespaces = Regex.Replace(scriptWithoutNamespaces, regexNsPrefixPattern, m => m.Groups.Count > 2 ? m.Groups[1].Value : "");
                xDoc = new XmlDocument();
                xDoc.LoadXml(scriptWithoutNamespaces);
                scriptNode = xDoc.GetElementsByTagName("script")[0];
                messageNode = scriptNode.ChildNodes[0];
                commandNode = (messageNode != null) ? messageNode.ChildNodes[0] : null;
                
                if(commandNode != null)
                {
                    XMLEditor.Command(commandNode.ChildNodes[0]);
                }
            }

            UpdateGui();
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Updates the values in the status bar.
        /// </summary>
        /// @Nic Herndon
        private void UpdateGui() 
        {
            if (xDoc.GetElementsByTagName("message").Count == 0) 
            {
                CurrentMessageStripStatus.Text = "0";
                CurrentCommandStripStatus.Text = "0";
                
                saveButton.Enabled = false;
                insertMessageButton.Enabled = false;
                insertCommandButton.Enabled = false;
                appendCommandButton.Enabled = false;
                appendMessageButton.Enabled = false;
                deleteButton.Enabled = false;

                Cancel_Button.Enabled = true;
                prevMessageButton.Enabled = false;
                prevCommandButton.Enabled = false;
                nextCommandButton.Enabled = false;
                nextMessageButton.Enabled = false;
                FinishButton.Enabled = false;

            }
            else 
            {
                if(messageNode.NodeType != XmlNodeType.Comment && messageNode.Attributes != null && commandNode.Attributes != null)
                {
                    CurrentMessageStripStatus.Text = messageNode.Attributes["id"].Value;
                    CurrentCommandStripStatus.Text = commandNode.Attributes["id"].Value;

                    int msgId = Convert.ToInt16(CurrentMessageStripStatus.Text) - 1;
                    int cmdId = Convert.ToInt16(CurrentCommandStripStatus.Text) - 1;

                    // Previous message enabled if current message is greater than 0
                    prevMessageButton.Enabled = (msgId > 0);
                    // Next message enabled if current message is not the last
                    nextMessageButton.Enabled = (msgId < scriptNode.ChildNodes.Count - 1);
                    // Previous command enabled if current command is greater than 0
                    prevCommandButton.Enabled = (cmdId > 0);
                    // Next command enabled if current command is not the last
                    nextCommandButton.Enabled = (cmdId < scriptNode.ChildNodes[msgId].ChildNodes.Count - 1);

                    // It's not updating the xmleditor tree?
                    //UpdateDisplayList();
                }
            }
        }

        //private void UpdateDisplayList()
        //{
        //    lvDisplayList.Items.Clear();

        //    ;
        //    XmlNode tempScriptNode = xDoc.GetElementsByTagName("script")[0];
        //    //xDoc.GetElementsByTagName("message").Count > 0
        //    foreach (XmlNode mNode in xDoc.GetElementsByTagName("message"))
        //    {
        //        string str = mNode.InnerText;
        //        //messageNode.Attributes["id"].Value
        //        foreach (XmlNode commandNode in mNode.ChildNodes)
        //        {
        //            messageNode = scriptNode.ChildNodes[0];
        //            //commandNode = (messageNode != null) ? messageNode.ChildNodes[0] : null;
        //            ListViewItem lvi = new ListViewItem("", "");
        //            //lvi.SubItems.Add(pet.Type);
        //        }
        //    }
        //    for (var i = 0; i < scriptNode.ChildNodes.Count; i++) // message
        //    {
        //        var xmlAttributeCollection = scriptNode.ChildNodes[i].Attributes; // command
        //        if (xmlAttributeCollection != null)
        //        {
        //            xmlAttributeCollection["id"].Value = (i + 1).ToString();
        //        }
        //    }

        //}

        /// <summary>
        /// Replaces the current command with the command displayed.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void saveButton_Click(object sender, EventArgs e) 
        {
            XmlDocument x = XMLEditor.XMLSaveDefault;
            if (xDoc.GetElementsByTagName("message").Count > 0) 
            {
                if(commandNode.ChildNodes.Count > 0)
                {
                    commandNode.RemoveChild(commandNode.ChildNodes[0]);
                }

                commandNode.InnerXml = XMLEditor.g2sCmd.ChildNodes[1].InnerXml;
                UpdateGui();
            }
        }

        /// <summary>
        /// Inserts the command displayed in a new message before the current message.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void insertMessageButton_Click(object sender, EventArgs e) 
        {
            if(xDoc.GetElementsByTagName("message").Count > 0 && messageNode.Attributes != null) 
            {
                // Insert message before current message
                XmlNode node = xDoc.CreateElement("message");
                var id = Convert.ToInt32(messageNode.Attributes["id"].Value);
                messageNode = scriptNode.InsertBefore(node, messageNode);
                AddAttribute("id", id.ToString(), messageNode);
                
                // Re-index the messages after current message
                for(var i = id; i < scriptNode.ChildNodes.Count; i++)
                {
                    var xmlAttributeCollection = scriptNode.ChildNodes[i].Attributes;
                    if(xmlAttributeCollection != null)
                    {
                        xmlAttributeCollection["id"].Value = (i + 1).ToString();
                    }
                }

                // Add command
                commandNode = AddElement("command", messageNode);
                AddAttribute("id", "1", commandNode);
                
                commandNode.InnerXml = XMLEditor.g2sCmd.ChildNodes[1].InnerXml;
                UpdateGui();
            }
        }

        /// <summary>
        /// Inserts the command displayed before the current command.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void insertCommandButton_Click(object sender, EventArgs e) 
        {
            if(xDoc.GetElementsByTagName("message").Count > 0 && commandNode.Attributes != null) 
            {
                // Insert command before current command
                XmlNode node = xDoc.CreateElement("command");
                var id = Convert.ToInt32(commandNode.Attributes["id"].Value);
                commandNode = messageNode.InsertBefore(node, commandNode);
                AddAttribute("id", id.ToString(), commandNode);

                // Re-index the commands after current command
                for(var i = id; i < messageNode.ChildNodes.Count; i++)
                {
                    var xmlAttributeCollection = messageNode.ChildNodes[i].Attributes;
                    if(xmlAttributeCollection != null)
                    {
                        xmlAttributeCollection["id"].Value = (i + 1).ToString();
                    }
                }

                commandNode.InnerXml = XMLEditor.g2sCmd.ChildNodes[1].InnerXml;
                UpdateGui();
            }
        }

        /// <summary>
        /// Appends the command displayed after the current command.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void appendCommandButton_Click(object sender, EventArgs e) 
        {
            // There are no messages in the script
            if (xDoc.GetElementsByTagName("message").Count == 0) 
            {
                messageNode = AddElement("message", scriptNode);
                AddAttribute("id", "1", messageNode);
            }
                // The current command is the last command in the message
            if(messageNode.ChildNodes.Count == 0 ||
               (commandNode.Attributes != null && commandNode.Attributes["id"].Value == messageNode.ChildNodes.Count.ToString()))
            {
                commandNode = AddElement("command", messageNode);
                AddAttribute("id", messageNode.ChildNodes.Count.ToString(), commandNode);
            }
            else
            {
                // Insert command after current command
                XmlNode node = xDoc.CreateElement("command");
                var id = Convert.ToInt32(commandNode.Attributes["id"].Value);
                commandNode = messageNode.InsertAfter(node, commandNode);
                AddAttribute("id", id.ToString(), commandNode);

                // Re-index the commands after current command
                for(var i = id; i < messageNode.ChildNodes.Count; i++)
                {
                    var xmlAttributeCollection = messageNode.ChildNodes[i].Attributes;
                    if(xmlAttributeCollection != null)
                    {
                        xmlAttributeCollection["id"].Value = (i + 1).ToString();
                    }
                }
            }

            commandNode.InnerXml = XMLEditor.g2sCmd.ChildNodes[1].InnerXml;
            XMLEditor.Command(commandNode.ChildNodes[0]);
            UpdateGui();
        }

        /// <summary>
        /// Appends the command displayed in a new message after the current message.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void appendMessageButton_Click(object sender, EventArgs e) 
        {
            // Add message
            // The current message is the last message in the script
            if (scriptNode.ChildNodes.Count == 0 || 
                (messageNode.Attributes != null && messageNode.Attributes["id"].Value == scriptNode.ChildNodes.Count.ToString()))
            {
                messageNode = AddElement("message", scriptNode);
                AddAttribute("id", scriptNode.ChildNodes.Count.ToString(), messageNode);
            }
            else
            {
                // Insert message after current message
                XmlNode node = xDoc.CreateElement("message");
                var id = Convert.ToInt32(messageNode.Attributes["id"].Value);
                messageNode = scriptNode.InsertAfter(node, messageNode);
                AddAttribute("id", id.ToString(), messageNode);
                // Re-index the messages after current message
                for(var i = id; i < scriptNode.ChildNodes.Count; i++)
                {
                    var xmlAttributeCollection = scriptNode.ChildNodes[i].Attributes;
                    if(xmlAttributeCollection != null)
                    {
                        xmlAttributeCollection["id"].Value = (i + 1).ToString();
                    }
                }
            }

            // Add command
            commandNode = AddElement("command", messageNode);
            AddAttribute("id", "1", commandNode);

            // Strip out namespace declarations
            commandNode.InnerXml = XMLEditor.g2sCmd.ChildNodes[1].InnerXml;
            UpdateGui();
        }

        /// <summary>
        /// Deletes the current command (and message, if empty) from the script.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void deleteButton_Click(object sender, EventArgs e) 
        {
            if(xDoc.GetElementsByTagName("message").Count > 0 && commandNode.Attributes != null && messageNode.Attributes != null)
            {
                int cmdId = Convert.ToInt32(commandNode.Attributes["id"].Value),
                    msgId = Convert.ToInt32(messageNode.Attributes["id"].Value);
                XmlNode prevCommand = commandNode.PreviousSibling,
                    nextCommand = commandNode.NextSibling,
                    prevMessage = messageNode.PreviousSibling,
                    nextMessage = messageNode.NextSibling;
                // Remove command node and re-index the commands after current command
                messageNode.RemoveChild(commandNode);
                for(var i = cmdId - 1; i < messageNode.ChildNodes.Count; i++)
                {
                    var xmlAttributeCollection = messageNode.ChildNodes[i].Attributes;
                    if(xmlAttributeCollection != null)
                    {
                        xmlAttributeCollection["id"].Value = (i + 1).ToString();
                    }
                }
                // There are no commands left in the message
                if(messageNode.ChildNodes.Count == 0)
                {
                    // Remove message node and re-index the messages after current message
                    scriptNode.RemoveChild(messageNode);
                    for(var i = msgId - 1; i < scriptNode.ChildNodes.Count; i++)
                    {
                        var xmlAttributeCollection = scriptNode.ChildNodes[i].Attributes;
                        if(xmlAttributeCollection != null)
                        {
                            xmlAttributeCollection["id"].Value = (i + 1).ToString();
                        }
                    }
                    if(prevMessage != null)
                    {
                        messageNode = prevMessage;
                        commandNode = messageNode.ChildNodes[messageNode.ChildNodes.Count - 1];
                    }
                    else if(nextMessage != null)
                    {
                        messageNode = nextMessage;
                        commandNode = messageNode.ChildNodes[0];
                    }
                    else
                    {
                        messageNode = null;
                        commandNode = null;
                    }
                }
                    // There are commands left in the message
                else
                {
                    commandNode = prevCommand ?? nextCommand;
                }
                UpdateGui();
                if (commandNode != null)
                {
                    XMLEditor.Command(commandNode.ChildNodes[0]);
                    saveButton.Enabled = insertMessageButton.Enabled = insertCommandButton.Enabled = appendCommandButton.Enabled 
                        = appendMessageButton.Enabled = deleteButton.Enabled = FinishButton.Enabled = true;
                }
            }
        }

        /// <summary>
        /// Navigates to the first command in the previous message and displays it.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void prevMessageButton_Click(object sender, EventArgs e) 
        {
            if(scriptNode.ChildNodes.Count > 0 && messageNode.Attributes != null) 
            {
                var msgId = Convert.ToInt32(messageNode.Attributes["id"].Value);
                if (msgId > 1)
                {
                    messageNode = scriptNode.ChildNodes[msgId - 2];
                    commandNode = messageNode.ChildNodes[0];
                }
                UpdateGui();
                XMLEditor.Command(commandNode.ChildNodes[0]);//
                saveButton.Enabled = insertMessageButton.Enabled = insertCommandButton.Enabled = appendCommandButton.Enabled 
                    = appendMessageButton.Enabled = deleteButton.Enabled = FinishButton.Enabled = true;
            }
        }

        /// <summary>
        /// Navigates to the previous command in the script and displays it.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void prevCommandButton_Click(object sender, EventArgs e) 
        {
            if(scriptNode.ChildNodes.Count > 0 && commandNode.Attributes != null && messageNode.Attributes != null) 
            {
                int cmdId = Convert.ToInt32(commandNode.Attributes["id"].Value),
                    msgId = Convert.ToInt32(messageNode.Attributes["id"].Value);
                // This is not the first command in the message
                if(cmdId > 1)
                {
                    commandNode = messageNode.ChildNodes[cmdId - 2];
                }
                // this is not the first message in the script
                else if(msgId > 1)
                {
                    messageNode = scriptNode.ChildNodes[msgId - 2];
                    commandNode = messageNode.ChildNodes[messageNode.ChildNodes.Count - 1];
                }
                UpdateGui();
                XMLEditor.Command(commandNode.ChildNodes[0]);
                saveButton.Enabled = insertMessageButton.Enabled = insertCommandButton.Enabled = appendCommandButton.Enabled 
                    = appendMessageButton.Enabled = deleteButton.Enabled = FinishButton.Enabled = true;
            }
        }

        /// <summary>
        /// Navigates to the first command in the next message and displays it.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void nextCommandButton_Click(object sender, EventArgs e) 
        {
            if(scriptNode.ChildNodes.Count > 0 && commandNode.Attributes != null && messageNode.Attributes != null) 
            {
                int cmdId = Convert.ToInt32(commandNode.Attributes["id"].Value),
                    msgId = Convert.ToInt32(messageNode.Attributes["id"].Value);
                // This is the last message in script
                if (msgId == scriptNode.ChildNodes.Count) 
                {
                    // This is not the last command in the message
                    if (cmdId < messageNode.ChildNodes.Count) 
                    {
                        commandNode = messageNode.ChildNodes[cmdId];
                    }
                }
                // This is not the last message in the script
                else 
                {
                    // This is not the last command in the message
                    if (cmdId < messageNode.ChildNodes.Count) 
                    {
                        commandNode = messageNode.ChildNodes[cmdId];
                    }
                    // This is the last command in the message
                    else 
                    {
                        messageNode = scriptNode.ChildNodes[msgId];
                        commandNode = messageNode.ChildNodes[0];
                    }
                }
                UpdateGui();
                XMLEditor.Command(commandNode.ChildNodes[0]);
                saveButton.Enabled = insertMessageButton.Enabled = insertCommandButton.Enabled = appendCommandButton.Enabled 
                    = appendMessageButton.Enabled = deleteButton.Enabled = FinishButton.Enabled = true;
            }
        }

        /// <summary>
        /// Navigates to the next command in the script and displays it.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void nextMessageButton_Click(object sender, EventArgs e) 
        {
            if (scriptNode.ChildNodes.Count > 0) 
            {
                if(messageNode.Attributes != null)
                {
                    var msgId = Convert.ToInt32(messageNode.Attributes["id"].Value);
                    // This is not the last message in the script
                    if (msgId < scriptNode.ChildNodes.Count) 
                    {
                        messageNode = scriptNode.ChildNodes[msgId];
                        commandNode = messageNode.ChildNodes[0];
                        UpdateGui();
                        XMLEditor.Command(commandNode.ChildNodes[0]);
                    }
                    saveButton.Enabled = insertMessageButton.Enabled = insertCommandButton.Enabled = appendCommandButton.Enabled 
                        = appendMessageButton.Enabled = deleteButton.Enabled = FinishButton.Enabled = true;
                }
            }
        }

        /// <summary>
        /// Adds namespaces and saves the changes made to the script to the file.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FinishButton_Click(object sender, EventArgs e) 
        {
            Cursor = Cursors.WaitCursor;
            XmlDocument scriptWithNamespaces = new XmlDocument();
            scriptNode = scriptWithNamespaces.CreateXmlDeclaration("1.0", "UTF-8", null);
            scriptWithNamespaces.AppendChild(scriptNode);
            scriptNode = scriptWithNamespaces.CreateElement("script");
            scriptWithNamespaces.AppendChild(scriptNode);
            XmlAttributeCollection xmlAttributeCollection = xDoc.ChildNodes[1].Attributes;//xDoc.ChildNodes[1] is null, should be child[1].child. child[1] is script - when opening a script
            if (xmlAttributeCollection != null)
            {
                AddAttribute("description", xmlAttributeCollection["description"].Value, scriptNode);
            }

            int msgId = 1;
            foreach (XmlNode oldMsgNode in xDoc.GetElementsByTagName("script")[0].ChildNodes) 
            {
                XmlNode msgNode = AddElement("message", scriptNode);
                AddAttribute("id", (msgId++).ToString(), msgNode);
                
                int cmdId = 1;
                foreach (XmlNode oldCmdNode in oldMsgNode.ChildNodes) 
                {
                    XmlNode cmdNode = AddElement("command", msgNode);
                    AddAttribute("id", (cmdId++).ToString(), cmdNode);
                    string stripNsFromXml = oldCmdNode.InnerXml;
                    //stripNsFromXml = regexNsPrefix.Replace(stripNsFromXml, "");
                    stripNsFromXml = Regex.Replace(stripNsFromXml, regexNsPrefixPattern, m => m.Groups.Count > 2 ? m.Groups[1].Value : "");
                    stripNsFromXml = regexNsDeclarations.Replace(stripNsFromXml, "");
                    oldCmdNode.InnerXml = stripNsFromXml;
                    XMLEditor.Command(oldCmdNode.ChildNodes[0]);
                    // Add namespace declarations to script level element
                    if(XMLEditor.g2sCmd.DocumentElement != null)
                    {
                        foreach(var attr in XMLEditor.g2sCmd.DocumentElement.Attributes.Cast<XmlAttribute>().Where(attr => attr.Name.Contains("xmlns:")))
                        {
                            AddAttribute(attr.Name, attr.Value, scriptNode);
                        }
                    }
                    // Strip namespace declarations from command level element
                    cmdNode.InnerXml = regexNsDeclarations.Replace(XMLEditor.g2sCmd.ChildNodes[1].InnerXml, "");
                }
            }
            Cursor = Cursors.Arrow;
            scriptWithNamespaces.Save(path);
        }

        /// <summary>
        /// Adds the element 'elementName' to the 'parent' node.
        /// </summary>
        /// @Nic Herndon
        /// <param name="elementName">Name of the element node.</param>
        /// <param name="parent">Parent node.</param>
        /// <returns>The added element node.</returns>
        private static XmlNode AddElement(string elementName, XmlNode parent)
        {
            XmlNode node = null;
            if(parent.OwnerDocument != null)
            {
                node = parent.OwnerDocument.CreateElement(elementName);
                parent.AppendChild(node);
            }
            return node;
        }

        /// <summary>
        /// Adds the attribute 'attributeName' to the 'parent' node and sets its value to 'attributeValue'.
        /// </summary>
        /// @Nic Herndon
        /// <param name="attributeName">Name of the attribute.</param>
        /// <param name="attributeValue">Value of the attribute.</param>
        /// <param name="parent">Parent node.</param>
        private static void AddAttribute(string attributeName, string attributeValue, XmlNode parent) 
        {
            if(parent.OwnerDocument != null)
            {
                XmlAttribute attribute = parent.OwnerDocument.CreateAttribute(attributeName);
                attribute.Value = attributeValue;
                if(parent.Attributes != null)
                {
                    parent.Attributes.Append(attribute);
                }
            }
        }

        
        /// <summary>
        /// Disables all buttons except the Cancel button.
        /// </summary>
        private void XMLEditor_OnBeginEditing(object sender, EventArgs e) 
        {
            saveButton.Enabled = insertMessageButton.Enabled = insertCommandButton.Enabled = appendCommandButton.Enabled 
                = appendMessageButton.Enabled = deleteButton.Enabled = FinishButton.Enabled = false;
        }

        /// <summary>
        /// Enables the buttons disabled.
        /// </summary>
        private void XMLEditor_OnEndEditing(object sender, EventArgs e) 
        {
            saveButton.Enabled = insertMessageButton.Enabled = insertCommandButton.Enabled = appendCommandButton.Enabled 
                = appendMessageButton.Enabled = deleteButton.Enabled = FinishButton.Enabled = true;
        }

        #endregion Private Methods

        private void XMLEditor_Load(object sender, EventArgs e)
        {

        }
    }
}