using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using G2S_Host_Simulator.ProtocolObjects;

namespace G2S_Host_Simulator
{
    public partial class FormEditCommand : Form
    {
        #region Public Fields

        /// <summary>
        /// The raw G2S command.
        /// </summary>
        public bool Raw { get; private set; }

        /// <summary>
        /// The G2S XML command.
        /// </summary>
        public string XCmd { get; private set; }
        
        /// <summary>
        /// The current multicastId in the dropdown.
        /// </summary>
        public string MulticastId { get; private set; }

        /// <summary>
        /// List of namespaces used in the command.
        /// </summary>
        public List<string> CmdNamespaces { get; private set; }

        /// <summary>
        /// if the command contains no attributes and no elements it sets XCmd to the retrieved command.
        /// It returns the boolean flag that indicates whether the command has any attributes and elements.
        /// </summary>
        public bool SimpleCommand
        {
            get
            {
                if(XMLEditor.simpleCommand)
                {
                    buttonSendCommand_Click(null, null);
                }
                return XMLEditor.simpleCommand;
            }
        }

        #endregion Public Fields

        #region Private Fields

        /// <summary>
        /// The date/time format.
        /// </summary>
        private const string DateTimeFormat = "yyyy-MM-dd'T'HH:mm:ssZ";

        /// <summary>
        /// Boolean flag to save the user's XML values.
        /// </summary>
        private bool saveUserXml;

        /// <summary>
        /// The path to the stored user XML values.
        /// </summary>
        private readonly string userXmlFile = System.IO.Path.Combine(System.IO.Directory.GetParent(Application.StartupPath).FullName, "G2S_UserDefaultScripts.xml");

        /// <summary>
        /// Instance of Protocol Implemented.
        /// </summary>
        private readonly ProtocolImplemented classesImplemented;

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Initializes form and the XMLEditor
        /// </summary>
        public FormEditCommand()
        {
            InitializeComponent();
            classesImplemented = ProtocolImplemented.Instance;

            var schemaPath = Path.Combine(Application.StartupPath,
                classesImplemented.SchemaMode == SchemaMode.Italy ? "schemasItaly" : "schemas");
            XMLEditor.InitializeControl(classesImplemented.GetHostCommandList(), classesImplemented.GetNamespaceList(), schemaPath, false);
            XMLEditor.SetSchemaMode((int)classesImplemented.SchemaMode);
            CmdNamespaces = new List<string>();
        }
        
        /// <summary>
        /// Instructs the XMLEditor to display the indicated command.
        /// </summary>
        /// <param name="cls">Class name.</param>
        /// <param name="cmd">Command name.</param>
        public void SetCommand(string cls, string cmd) 
        {
            bool commandSet = false;

            // If the save user default option is selected in the main form, check to see if this command has a saved script
            if (saveUserXml)
            {
                #region load user default script
                var doc = new XmlDocument();
                if (System.IO.File.Exists(userXmlFile))
                {
                    try
                    {
                        doc.Load(userXmlFile);
                        var fullCommandName = String.Format("{0}:{1}", classesImplemented[cls].Requests[cmd].Namespace, cmd);
                        // If the command exists in the file
                        var commandExists = doc.GetElementsByTagName(fullCommandName);
                        if (commandExists.Count > 0)
                        {
                            var classNode = commandExists[0].ParentNode;
                            if(classNode != null)
                            {
                                for(var i = 0; i < classNode.ChildNodes.Count; i++)
                                {
                                    // Remove any child nodes that do not match the requested command
                                    if(classNode.ChildNodes[i].Name != fullCommandName)
                                    {
                                        classNode.RemoveChild(classNode.ChildNodes[i]);
                                    }
                                }
                                // As long as there's still a command node, set the XMLEditor to it
                                if(classNode.HasChildNodes)
                                {
                                    // Strip off namespaces to conform with expected class.command format
                                    var xDoc = new XDocument();
                                    using (var writer = xDoc.CreateWriter())
                                    {
                                        classNode.WriteTo(writer);
                                    }
                                    if(xDoc.Root != null)
                                    {
                                        var xElem = StripNs(XElement.Parse(xDoc.Root.ToString()));
                                        using(var reader = xElem.CreateReader())
                                        {
                                            doc.Load(reader);
                                        }
                                    }
                                    // Load into XMLEditor
                                    XMLEditor.Command(doc.DocumentElement);
                                    commandSet = true;
                                }
                            }
                        }
                    }
                    catch
                    { }
                }
                #endregion load user default script
            }

            // If the command wasn't set above, do it now
            if(!commandSet)
            {
                XMLEditor.Command(cls, cmd);
            }
        }

        /// <summary>
        /// Overloaded SetCommand method to directly set the XMLEditor with a command.
        /// </summary>
        /// <param name="command">The command to load into the XMLEditor.</param>
        public void SetCommand(XmlNode command)
        {
            XMLEditor.Command(command);
        }

        /// <summary>
        /// Enable the Save User Default XML button on the xml editor.
        /// </summary>
        /// <param name="saveEnable">Boolean flag to enable saving XML.</param>
        public void EnableSaveUserXml(bool saveEnable)
        {
            saveUserXml = saveEnable;
            XMLEditor.AllowSaveUserDefault(saveUserXml);
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// On form close, save user default XML.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormEditCommand_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Only save data if the save user default option is selected in the main form
            if (saveUserXml)
            {
                #region save user default script
                var userDefault = XMLEditor.XMLSaveDefault;
                var msgXml = userDefault.GetElementsByTagName("g2s:g2sMessage");

                // Verify that the requested XML to save is a valid class and command set
                if (msgXml.Count > 0)
                {
                    var doc = new XmlDocument();
                    var classNode = msgXml[0].FirstChild;
                    var commandNode = msgXml[0].FirstChild.FirstChild;
                    
                    // Verify the file is valid, otherwise delete it
                    if (System.IO.File.Exists(userXmlFile))
                    {
                        try
                        {
                            doc.Load(userXmlFile);
                            doc.GetElementsByTagName(classNode.Name);
                        }
                        catch(Exception)
                        {
                            System.IO.File.Delete(userXmlFile);
                        }
                    }
                    // The User Default XML Scripts file exists
                    if (!System.IO.File.Exists(userXmlFile))
                    {
                        var writer = new XmlTextWriter(userXmlFile, System.Text.Encoding.UTF8);
                        writer.WriteStartDocument();
                        writer.WriteStartElement("UserDefaults");
                        writer.WriteEndElement();
                        writer.WriteEndDocument();
                        writer.Flush();
                        writer.Close();
                    }

                    // Load in the existing xml
                    doc.Load(userXmlFile);

                    // Find the existing class or create one
                    var classExists = doc.GetElementsByTagName(classNode.Name);
                    if (classExists.Count == 0)
                    {
                        var root = doc.DocumentElement;
                        var newClass = doc.CreateElement(classNode.Prefix, classNode.LocalName, classNode.NamespaceURI);
                        if(root != null)
                        {
                            root.AppendChild(newClass);
                        }
                        classExists = doc.GetElementsByTagName(classNode.Name);
                    }

                    // Find the existing command to update or create one
                    var commandExists = doc.GetElementsByTagName(commandNode.Name);
                    if (commandExists.Count > 0)
                    {
                        for (var i = 0; i < commandExists.Count; i++)
                            classExists[0].RemoveChild(commandExists[i]);
                    }
                    var ownerDocument = classExists[0].OwnerDocument;
                    if(ownerDocument != null)
                    {
                        var importNode = ownerDocument.ImportNode(commandNode, true);
                        classExists[0].AppendChild(importNode);
                    }

                    // Save the file
                    doc.Save(userXmlFile);
                }
                #endregion save user default script
            }
        }

        /// <summary>
        /// Gets the G2S message containing the command from the XMLEditor, removes the namespace attributes, stores it in xcmd.
        /// Stores the namespace attributes in namespaces.
        /// </summary>
        private void buttonSendCommand_Click(object sender, EventArgs e) 
        {
            MulticastId = multicastComboBox.Text;
            if (multicastComboBox.Text != "")
            {
                for (var i = 0; i < multicastComboBox.Items.Count; i++)
                {
                    if (multicastComboBox.Items[i].ToString() == MulticastId)
                    {
                        multicastComboBox.Items.RemoveAt(i);
                    }
                }
                multicastComboBox.Items.Insert(0, MulticastId);
                multicastComboBox.Text = MulticastId;
            }

            // Set the regular expression pattern for namespaces
            var rgx = new Regex(@" xmlns:[a-zA-Z0-9-]*=\""[a-zA-Z0-9\./:]*\""");

            // Add namespaces used by the command to a list
            CmdNamespaces.Clear();
            foreach(Match match in rgx.Matches(XMLEditor.g2sCmd.InnerXml))
            {
                CmdNamespaces.Add(match.Value);
            }
            
            // Strip namespace declarations from the command string
            XCmd = rgx.Replace(XMLEditor.g2sCmd.ChildNodes[1].InnerXml, "");
        }

        /// <summary>
        /// Sets focus on the XMLEditor control, sets the raw flag to false, and clears the xcmd.
        /// </summary>
        private void FormEditCommand_Shown(object sender, EventArgs e)
        {
            XMLEditor.Focus();
            Raw = false;
            XCmd = null;
        }

        /// <summary>
        /// Places the command inside a template G2S message and prompts the user to edit it using the EditCommandForm.
        /// Sets the raw flag to true to indicate that the command has been edited manually.
        /// </summary>
        private void buttonEditCommand_Click(object sender, EventArgs e)
        {
            var classElement =
                XMLEditor.g2sCmd.ChildNodes[1].InnerXml.Replace(
                    " xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"",
                    " \ng2s:commandId=\"\"\n g2s:dateTime=\"\"\n g2s:deviceId=\"\"\n g2s:sessionId=\"\"\n g2s:sessionMore=\"\"\n g2s:sessionRetry=\"\"\n g2s:sessionType=\"\"");

            XCmd = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
                "<g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\">\n" +
                "   <g2s:g2sBody\n" +
                "      g2s:hostId=\"\"\n" + 
                "      g2s:egmId=\"\"\n" +
                "      g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(DateTimeFormat) + "\">\n" +
                classElement + "\n" +
                "   </g2s:g2sBody>\n" +
                "</g2s:g2sMessage>";
            var ecf = new EditCommandForm(XCmd);
            XCmd = ecf.ShowDialog() == DialogResult.OK ? ecf.Cmd : null;
            ecf.Close();
            ecf.Dispose();
            Raw = true;
        }

        /// <summary>
        /// Strip namespaces from user saved default script.
        /// </summary>
        /// <param name="root">The XML element from which to remove namespaces.</param>
        /// <returns>An XML element with namespaces removed.</returns>
        static XElement StripNs(XElement root)
        {
            var result = new XElement(root.Name.LocalName,
                root.HasElements
                    ? root.Elements().Select(StripNs)
                    : (object)root.Value
            );

            foreach(var attr in root.Attributes().Where(attr => !attr.IsNamespaceDeclaration))
            {
                result.Add(new XAttribute(attr.Name.LocalName, attr.Value));
            }

            return result;
        }

        #endregion Private Methods
    }
}