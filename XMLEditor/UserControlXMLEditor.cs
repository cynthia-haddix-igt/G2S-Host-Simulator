using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using XmlSchemaDoc;
using System.Diagnostics;

namespace XMLEditor 
{
    public partial class UserControlXMLEditor : UserControl
    {

        #region Public Fields

        /// <summary>
        /// Public access to the user's saved default xml doc.
        /// </summary>
        public XmlDocument XMLSaveDefault
        {
            get { return xmlSaveDefault; }
        }

        #endregion Public Fields

        #region Private Fields

        /// <summary>
        /// XML document that contains details about the elements/attributes of the command.
        /// </summary>
        private XmlDocument command;
            /*  (XmlDocument example)
             * <?xml version="1.0" encoding="utf-8"?>
             *  <element name="download" namespace="g2s">
             *      <element name="setScript" namespace="g2s">
             *          <attribute name="scriptId" type="t_scriptId" namespace="g2s" use="required" />
             *          <attribute name="startDateTime" type="dateTime" namespace="g2s" use="optional" />
             *          <attribute name="endDateTime" type="dateTime" namespace="g2s" use="optional" />
             *          <attribute name="disableCondition" type="t_disableConditions" namespace="g2s" use="required" />
             *          <attribute name="applyCondition" type="t_applyConditions" namespace="g2s" use="required" />
             *          <attribute name="reasonCode" type="t_reasonCodes" namespace="g2s" use="optional" default="" />
             *          <element name="commandList" namespace="g2s" choice_maxOccurs="unbounded">
             *              <element name="packageCmd" namespace="g2s">
             *                  <attribute name="pkgId" type="t_packageId" namespace="g2s" use="required" />
             *                  <attribute name="operation" type="t_operPackage" namespace="g2s" use="required" />
             *                  <attribute name="commandString" use="optional" default="" namespace="g2s" type="string" minLen="0" maxLen="256" />
             *                  <attribute name="deletePkgAfter" type="boolean" namespace="g2s" use="optional" default="false" />
             *                  <attribute name="cmdSequence" use="required" namespace="g2s" type="int" minIncl="0" />
             *              </element>
             *              <element name="moduleCmd" namespace="g2s">
             *                  <attribute name="modId" type="t_moduleId" namespace="g2s" use="required" />
             *                  <attribute name="operation" type="t_operModule" namespace="g2s" use="required" />
             *                  <attribute name="pkgId" type="t_packageId" namespace="g2s" use="optional" />
             *                  <attribute name="cmdSequence" use="required" namespace="g2s" type="int" minIncl="0" />
             *              </element>
             *              <element name="systemCmd" namespace="g2s">
             *                  <attribute name="operation" type="t_operSystem" namespace="g2s" use="required" />
             *                  <attribute name="cmdSequence" use="required" namespace="g2s" type="int" minIncl="0" />
             *              </element>
             *          </element>
             *          <element name="authorizeList" namespace="g2s" minOccurs="0">
             *              <element name="authorizeItem" namespace="g2s" maxOccurs="unbounded">
             *                  <attribute name="hostId" type="t_deviceId" namespace="g2s" use="required" />
             *                  <attribute name="timeoutDate" type="dateTime" namespace="g2s" use="optional" />
             *                  <attribute name="timeoutAction" type="t_timeoutActionTypes" namespace="g2s" use="optional" default="G2S_ignore" />
             *              </element>
             *          </element>
             *      </element>
             *  </element>
             * */

        /// <summary>
        /// XmlDocument of the g2s command.
        /// </summary>
        private XmlDocument g2sCommand;
             /* (XmlDocument example)
             *  <?xml version="1.0" encoding="UTF-8"?>
             *  <g2s:g2sMessage xmlns:g2s="http://www.gamingstandards.com/g2s/schemas/v1.0.3" xmlns:igtMediaDisplay="http://g2s.igt.com/mediaDisplay/v1.0.0">
             *      <g2s:download>
             *          <g2s:addPackage g2s:pkgId="IGT_Game014-001X64-001.certificate" g2s:transferLocation="ftp://avp:Igt1234@10.21.161.253/Game014-001X64-001.certificate" g2s:transferType="G2S_downloadGet" />
             *      </g2s:download>
             *  </g2s:g2sMessage>
            */

        /// <summary>
        /// Reference to all the data retrieved from the schema files related to the indicated command.
        /// </summary>
        private getCommandFromSchemaFiles G2S;

        /// <summary>
        /// Array of classes implemented (uncommented in 'commands implemented.xml').
        /// </summary>
        private string[] classes;

        /// <summary>
        /// Reference to 'commands implemented.xml' loaded in memory.
        /// </summary>
        private Dictionary<string, string[]> classCommands;

        /// <summary>
        /// (namespace name, namespace name=namespace URI) - see InitializeControl
        /// </summary>
        private Dictionary<string, string> xmlns;

        /// <summary>
        /// (class name.command name, namespace name)
        /// </summary>
        private Dictionary<string, string> nameSpaceCommand;
        
        /// <summary>
        /// Indicates whether the class name and the command name can be edited.
        /// </summary>
        public bool editClassOrCommandNode = true;

        /// <summary>
        /// Indicates whether library is used by G2SEGMSimulator.
        /// </summary>
        private bool isG2SEGMSimulator;

        /// <summary>
        /// List of all supported event codes.
        /// </summary>
        private List<ClassEventCodes> ClassEventCodes = new List<ClassEventCodes>();

        /// <summary>
        /// The xml for the user's saved default values.
        /// </summary>
        private XmlDocument xmlSaveDefault = new XmlDocument();

        /// <summary>
        /// Application path.
        /// </summary>
        private static readonly string AppPath = new FileInfo(System.Reflection.Assembly.GetExecutingAssembly().Location).DirectoryName.Replace("obj", "bin");

        /// <summary>
        /// Path to supported classes and commands.
        /// </summary>
        private string schemaPath = Path.Combine(AppPath, "ClassData");

        /// <summary>
        /// Instance of XmlSchemaList
        /// </summary>
        private XmlSchemaList xmlSchemaList;

        /// <summary>
        /// Used only for debug execution
        /// 1 - Default and domestic
        /// 2 - Italy
        /// </summary>
        private int SchemaMode = 1;

        #if DEBUG
        
        /// <summary>
        /// Loads up supported class and command information from a local copy of ClassData. Then calls InitializeControl().
        /// </summary>
        private void Debug()
        {
            // Include responsess
            bool _INCLUDE_RESPONSES = true;


            // Load up data
            var commandsImplemented = new Dictionary<string, string[]>();
            nameSpaceCommand = new Dictionary<string, string>();
            if(Directory.Exists(schemaPath))
            {
                foreach(var file in Directory.GetFiles(schemaPath))
                {
                    // Get .xml files without a _ prefix
                    if(file.Substring(file.LastIndexOf('\\') + 1)[0] != '_' && file.EndsWith(".xml"))
                    {
                        XDocument clsData;
                        using(var stream = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        {
                            using(var reader = XmlReader.Create(stream))
                            {
                                clsData = XDocument.Load(reader);
                            }
                        }

                        // Load up schema files for classes in the current schema mode
                        var clsInfo =
                            clsData.Descendants("BasicInfo")
                                .Where(cls => cls.Element("SchemaMode").Value == "0" || cls.Element("SchemaMode").Value == SchemaMode.ToString())
                                .Select(cls => new 
                                    {
                                        clsName = cls.Element("Name").Value,
                                       clsNs = cls.Element("Namespace").Value,
                                    }
                                ).FirstOrDefault();

                        // Load up schema files for requests in the default schema mode (0 and 1)
                        var reqInfo =
                            clsData.Descendants("RequestCommand")
                                .Where(req => req.Element("SchemaMode").Value == "0" || req.Element("SchemaMode").Value == SchemaMode.ToString())
                                .Select(req => new 
                                    {
                                        cmdName = req.Element("HostRequest").Value,
                                        cmdNs = req.Element("Namespace").Value,
                                    }
                                ).ToList().OrderBy(r => r.cmdName);

                        if(clsInfo != null)
                        {
                            var cmdList = new List<string>();

                            foreach(var req in reqInfo)
                            {
                                nameSpaceCommand.Add(clsInfo.clsName + "." + req.cmdName, req.cmdNs);
                            }
                            cmdList.AddRange(reqInfo.Select(r => r.cmdName));

                            if(_INCLUDE_RESPONSES)
                            {
                                var respInfo =
                                    clsData.Descendants("ResponseCommand")
                                        .Where(resp => resp.Element("SchemaMode").Value == "0" || resp.Element("SchemaMode").Value == SchemaMode.ToString())
                                        .Select(resp => new
                                        {
                                            cmdName = resp.Element("HostResponse").Value,
                                            cmdNs = resp.Element("Namespace").Value,
                                        }
                                        ).ToList().OrderBy(r => r.cmdName);
                                foreach(
                                    var resp in
                                        respInfo.Where(
                                            resp => !nameSpaceCommand.ContainsKey(clsInfo.clsName + "." + resp.cmdName))
                                    )
                                {
                                    nameSpaceCommand.Add(clsInfo.clsName + "." + resp.cmdName, resp.cmdNs);
                                }
                                if(respInfo.Any())
                                {
                                    cmdList.AddRange(respInfo.Select(r => r.cmdName));
                                }
                            }

                            commandsImplemented.Add(clsInfo.clsName, cmdList.ToArray());
                        }
                    }
                }
            }
            InitializeControl(commandsImplemented, nameSpaceCommand, Path.Combine(AppPath, SchemaMode == 2 ? "schemasItaly" : "schemas"), true);
        }

        /// <summary>
        /// Loads a sample script and calls Command().
        /// </summary>
        private void Debug1()
        {
            XmlDocument xScript = new XmlDocument();
            //xScript.Load(AppPath + "\\sample.script");
            //Command("bonus", "setBonusState");
        }
        #endif

        #endregion Private Fields

        #region Events

        //public delegate void ComboEventHandler(object sender, ComboEvent e);
        public delegate void ComboEventHandler(object sender, EventArgs e);
        /// <summary>
        /// Triggered when Command() is called and when the combo box is closed.
        /// ComboEvent.enableButtons is true if command node is not [Select Command], false otherwise.
        /// </summary>
        public event ComboEventHandler ComboBox_DropDownClosed;

        public delegate void BeginEditing(object sender, EventArgs e);
        /// <summary>
        /// Triggered when the text box, combo box, or the pick date control is shown.
        /// </summary>
        public event BeginEditing OnBeginEditing;

        public delegate void EndEditing(object sender, EventArgs e);
        /// <summary>
        /// Triggered when the text box, combo box, or the pick date control is hidden.
        /// </summary>
        public event EndEditing OnEndEditing;

        #endregion Events

        #region Public Methods

        /// <summary>
        /// Constructor. When running the control in debug mode it initializes the control by calling Debug() and Debug1().
        /// </summary>
        public UserControlXMLEditor() 
        {
            InitializeComponent();
#if DEBUG
            Debug();
            Debug1();
#endif
        }

        /// <summary>
        /// Initializes classCommands, schema, and nameSpace with the references passed.
        /// Creates a new instance of getCommandFromSchemaFiles and stores its reference in G2S.
        /// Adds g2s and igtMediaDisplay to the namespace dictionary, xmlns.
        /// Initializes classes with only the implemented classes (uncommented in 'commands implemented.xml').
        /// </summary>
        /// <param name="classCmds">Reference to 'commands implemented.xml' loaded in memory.</param>
        /// <param name="nsCommand">(reference to XSD loaded in memory, namespace name)</param>
        /// <param name="appPath">Application path.</param>
        /// <param name="isG2SegmSim">Boolean flag if simulator.</param>
        public void InitializeControl(Dictionary<string, string[]> classCmds, Dictionary<string, string> nsCommand, string appPath, bool isG2SegmSim)
        {
            isG2SEGMSimulator = isG2SegmSim;
            classCommands = classCmds;
            nameSpaceCommand = nsCommand;
            G2S = new getCommandFromSchemaFiles(nameSpaceCommand, appPath, SchemaMode);

            // Load all supported class event codes
            LoadEvents();

            xmlns = new Dictionary<string, string>();
            classes = classCommands.Keys.ToArray();

            xmlSchemaList = XmlSchemaList.Instance;
            xmlSchemaList.SetSchemaMode(SchemaMode);
        }

        /// <summary>
        /// Updates the tree view with the class and command passed.
        /// </summary>
        /// <param name="className">Name of the class.</param>
        /// <param name="commandName">Name of the command.</param>
        public void Command(string className, string commandName)
        {
            // Remove the namespace prefix from the class and command name
            if (isG2SEGMSimulator)
            {
                className = className.Contains(":") ? className.Split(':')[1] : className;
                commandName = commandName.Contains(":") ? commandName.Split(':')[1] : commandName;
            }
            
            // class name
            xmlnode tag = new xmlnode();
            treeView.Nodes[0].Text = className;
            tag.nodeType = "element";
            treeView.Nodes[0].Tag = tag;
            // command name
            tag = new xmlnode();
            treeView.Nodes[0].Nodes[0].Text = commandName;
            tag.nodeType = "element";
            treeView.Nodes[0].Nodes[0].Tag = tag;
            // set the selected node to be the command name node
            treeView.SelectedNode = treeView.Nodes[0].Nodes[0];
            // delete all the child nodes of command name node (if any, from previous display)
            for(var i = treeView.SelectedNode.Nodes.Count - 1; i >= 0; i--)
            {
                treeView.SelectedNode.Nodes[i].Remove();
            }
            // if this command has elements and/or attributes add them to the treeview
            UpdateTree();

            // reset edit mode, combo boxes, text boxes, and date pickers
            resetForm();
        }

        /// <summary>
        /// Updates the tree view with the attributes and elements of the indicated command.
        /// Excludes all the attributes and elements.
        /// Includes the attributes and elements present in the script.
        /// </summary>
        /// <param name="scriptCommand"></param>
        public void Command(XmlNode scriptCommand)
        {
            Command(isG2SEGMSimulator ? scriptCommand.Name.Split(':')[1] : scriptCommand.Name,
                scriptCommand.ChildNodes[0].Name);

            foreach(TreeNode node in treeView.Nodes[0].Nodes[0].Nodes)
            {
                excludeNode(node);
            }

            UpdateAttributes(scriptCommand.ChildNodes[0], treeView.Nodes[0].Nodes[0]);
            UpdateElements(scriptCommand.ChildNodes[0], treeView.Nodes[0].Nodes[0]);
        }


        /// <summary>
        /// Enable the User Default XML save button
        /// </summary>
        /// <param name="allowSave"></param>
        public void AllowSaveUserDefault(bool allowSave)
        {
            toolStripButtonSave.Enabled = allowSave;
        }

        /// <summary>
        /// Set the current schema mode.
        /// </summary>
        /// <param name="schemaMode"></param>
        public void SetSchemaMode(int schemaMode)
        {
            xmlSchemaList.SetSchemaMode(schemaMode);
        }

        /// <summary>
        /// Generates the G2S command from the tree view and returns it to the caller.
        /// </summary>
        public XmlDocument g2sCmd
        {
            get
            {
                g2sCommand = new XmlDocument();
                string g2sMsg = xmlns.Values.Aggregate("<?xml version=\"1.0\" encoding=\"UTF-8\"?><g2s:g2sMessage", (current, ns) => current + (" xmlns:" + ns));
                if(!g2sMsg.Contains("xmlns:g2s"))
                {
                    g2sMsg += " xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"";
                }
                g2sMsg += " />";
                g2sCommand.LoadXml(g2sMsg);
                addNode(treeView.Nodes[0], g2sCommand.ChildNodes[1]);

                // Remove unused namespaces
                XmlElement removeNs = g2sCommand.CreateElement("removeNS");
                foreach(XmlAttribute attr in g2sCommand["g2s:g2sMessage"].Attributes.Cast<XmlAttribute>()
                    .Where(attr => !g2sCommand.InnerXml.Contains(attr.Name.Replace("xmlns:", "") + ":")))
                {
                    removeNs.Attributes.Append((XmlAttribute)attr.CloneNode(true));
                }
                if(removeNs.Attributes.Count > 0)
                {
                    foreach(XmlAttribute attr in removeNs.Attributes)
                    {
                        g2sCommand["g2s:g2sMessage"].Attributes.RemoveNamedItem(attr.Name);
                    }
                }

                return g2sCommand;
            }
        }

        /// <summary>
        /// True if the command has no attributes and no elements, false otherwise.
        /// </summary>
        public bool simpleCommand
        {
            get
            {
                return (treeView.Nodes[0].Nodes[0].Nodes.Count == 0);
            }
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Adds the attribute value to the attribute name and 'includes' the tree view node for the attributes present in the script.
        /// </summary>
        /// <param name="scriptElement">Reference to the XML element node.</param>
        /// <param name="parent">Reference to the tree view node representing the XML element node.</param>
        private void UpdateAttributes(XmlNode scriptElement, TreeNode parent) 
        {
            foreach (XmlAttribute scriptAttribute in scriptElement.Attributes) 
            {
                foreach (TreeNode treeNode in parent.Nodes) 
                {
                    if (isG2SEGMSimulator)
                    {
                        if (((xmlnode)treeNode.Tag).nodeType == "attribute" && scriptAttribute.Name.Split(':')[0] + ":" + treeNode.Text.Substring(0, treeNode.Text.IndexOf(" =")) == scriptAttribute.Name)
                        {
                            treeNode.Text = treeNode.Text.Substring(0, treeNode.Text.IndexOf(" =") + 3) + scriptAttribute.Value;
                            includeNode(treeNode);
                            break;
                        }
                    }
                    else
                    {
                        if (((xmlnode)treeNode.Tag).nodeType == "attribute" && treeNode.Text.Substring(0, treeNode.Text.IndexOf(" =")) ==
                            (scriptAttribute.Name.Contains(":") ? scriptAttribute.Name.Split(':')[1] : scriptAttribute.Name))
                        {
                            treeNode.Text = treeNode.Text.Substring(0, treeNode.Text.IndexOf(" =") + 3) + scriptAttribute.Value;
                            includeNode(treeNode);
                            break;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Adds the element to the tree view. If the element has text, it adds the text node to the tree view.
        /// </summary>
        /// <param name="scriptElement">Reference to the XML node.</param>
        /// <param name="parent">Reference to the corresponding tree view node of the XML node.</param>
        private void UpdateElements(XmlNode scriptElement, TreeNode parent)
        {
            foreach (XmlNode scriptNode in scriptElement.ChildNodes)
            {
                foreach (TreeNode treeNode in parent.Nodes)
                {
                    if (((xmlnode)treeNode.Tag).nodeType == "element" && treeNode.Text == (isG2SEGMSimulator ? scriptNode.Name.Split(':')[1]: scriptNode.Name))
                    {
                        // another occurence of this element exists
                        if (((xmlnode)treeNode.Tag).include) 
                        {
                            TreeNode clonedNode = (TreeNode)treeNode.Clone();
                            clonedNode.Tag = new xmlnode((xmlnode)treeNode.Tag);

                            // Place cloned nodes sequentially after original node
                            var results = treeNode.Parent.Nodes.Cast<TreeNode>().Where(node => node.Text == clonedNode.Text).ToArray();
                            var lastCloneIndex = results.Any() ? results.Last().Index : treeNode.Parent.Nodes.Count + 1;
                            treeNode.Parent.Nodes.Insert(lastCloneIndex + 1, clonedNode);

                            //treeNode.Parent.Nodes.Insert(treeNode.Parent.Nodes.Count + 1, clonedNode);
                            includeNode(clonedNode);
                            foreach(TreeNode n in clonedNode.Nodes)
                            {
                                excludeNode(n);
                            }
                            UpdateAttributes(scriptNode, clonedNode);
                            UpdateElements(scriptNode, clonedNode);
                            break;
                        }
                        // this is the first occurence of this element
                        includeNode(treeNode);
                        foreach (TreeNode n in treeNode.Nodes)
                            excludeNode(n);
                        UpdateAttributes(scriptNode, treeNode);
                        UpdateElements(scriptNode, treeNode);
                        break;
                    }
                }
            }
            // update text
            if (scriptElement.InnerText == scriptElement.InnerXml && !scriptElement.OuterXml.Contains("/>"))
            {
                foreach(TreeNode treeNode in parent.Nodes.Cast<TreeNode>().Where(treeNode => ((xmlnode)treeNode.Tag).nodeType == "text"))
                {
                    treeNode.Text = scriptElement.InnerText;
                    includeNode(treeNode);
                }
            }
        }

        /// <summary>
        /// Load events from the class data.
        /// </summary>
        private void LoadEvents()
        {
            if(Directory.Exists(schemaPath))
            {
                foreach(var file in Directory.GetFiles(schemaPath))
                {
                    // Get .xml files without a _ prefix
                    if(file.Substring(file.LastIndexOf('\\') + 1)[0] != '_' && file.EndsWith(".xml"))
                    {
                        XDocument clsData;
                        using(var stream = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        {
                            using(var reader = XmlReader.Create(stream))
                            {
                                clsData = XDocument.Load(reader);
                            }
                        }

                        // Load up schema files for classes in the default schema mode (0 and 1)
                        var clsInfo =
                            clsData.Descendants("BasicInfo")
                                .Where(cls => cls.Element("SchemaMode").Value != "2")
                                .Select(cls => new { clsName = cls.Element("Name").Value }).FirstOrDefault();

                        // Load up schema files for requests in the default schema mode (0 and 1)
                        var eventInfo =
                            clsData.Descendants("EventCode")
                                .Select(e => e.Element("Name").Value)
                                .ToList().OrderBy(e => e);
                        if(clsInfo != null && eventInfo.Any())
                        {
                            ClassEventCodes.Add(new ClassEventCodes(clsInfo.clsName, eventInfo.ToList()));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// When the textbox is open, clicking outside commits the current value to the attribute value and hides the textbox.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UserControlXMLEditor_MouseClick(object sender, MouseEventArgs e) {
            if (textBox.Enabled) {
                textBox_Leave(sender, e);
            }
        }

        /// <summary>
        /// Hides and disabled the combo box, unchecks the Edit button, re-enables the tree view and sets focus on it.
        /// Updates the tree node with the value selected in combo box.
        /// If the edited node was the class node it deletes all the child nodes of command node and sets command node to [Select Command].
        /// If the edited node was the command node it adds the commands attributes and/or elements to the tree view.
        /// If the edited node was an attribute, it sets its value to the value selected in the combo box.
        /// Triggers the ComboBox_DropDownClosed event.
        /// </summary>
        private void comboBox_DropDownClosed(object sender, EventArgs e)
        {
            comboBox.Visible = false;                   // hide the combobox
            comboBox.Enabled = false;                   // disable the combobox
            toolStripButtonEdit.Checked = false;        // uncheck the edit button
            treeView.Enabled = true;                    // re-enable the tree view
            treeView.Focus();

            // change the text of the tree node
            if(treeView.SelectedNode.Nodes.Count > 0 || treeView.SelectedNode.Name == "NodeCommand")
            {
                treeView.SelectedNode.Text = comboBox.SelectedItem.ToString();
            }

            // reset the command tree node
            if (treeView.SelectedNode.Name == "NodeClass") {
                treeView.Nodes.Remove(treeView.Nodes[0].Nodes[0]);
                treeView.SelectedNode.Nodes.Add("[Select Command]");
                treeView.Nodes[0].Nodes[0].Name = "NodeCommand";
                if(treeView.SelectedNode.Text != "[Select Class]")
                {
                    var tag = new xmlnode {nodeType = "element"};
                    treeView.SelectedNode.Tag = tag;
                }
                else
                {
                    treeView.SelectedNode.Tag = null;
                }
            }

            // once the class and command have been selected, display the command attributes and elements
            else if (treeView.SelectedNode.Name == "NodeCommand") 
            {
                for(var i = treeView.SelectedNode.Nodes.Count - 1; i >= 0; i--)
                {
                    treeView.SelectedNode.Nodes[i].Remove();
                }
                if (treeView.SelectedNode.Text != "[Select Command]") 
                {
                    var tag = new xmlnode {nodeType = "element"};
                    treeView.SelectedNode.Tag = tag;
                    UpdateTree();
                }
                else 
                {
                    treeView.SelectedNode.Tag = null;
                }
            }

            else
            {
                var text = String.Format("{0}{1}",
                    treeView.SelectedNode.Text.Contains("=") ? treeView.SelectedNode.Text.Substring(0, treeView.SelectedNode.Text.IndexOf("=") + 2) : "",
                    comboBox.SelectedItem ?? comboBox.Text);
                treeView.SelectedNode.Text = text;
            }
            comboBox.Items.Clear();
        }

        /// <summary>
        /// Hides and disables the textbox, unchecks the edit button, re-enables the tree view and sets it in focus.
        /// </summary>
        private void textBox_Hide(object sender, EventArgs e) 
        {
            textBox.Visible = false;                    // hide the textbox
            textBox.Enabled = false;                    // disable the textbox
            toolStripButtonEdit.Checked = false;        // uncheck the edit button
            treeView.Enabled = true;                    // re-enable the tree view
            treeView.Focus();
        }

        /// <summary>
        /// Save the current value of the textbox then hide it.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox_Leave(object sender, EventArgs e) {
            var text = String.Format("{0}{1}",
                        treeView.SelectedNode.Text.Contains(" =") ? treeView.SelectedNode.Text.Substring(0, treeView.SelectedNode.Text.IndexOf("=") + 2) : "",
                        textBox.Text);
            treeView.SelectedNode.Text = text;
            textBox_Hide(sender, e);
        }

        /// <summary>
        /// Updates the attribute value when the user presses Enter in the textbox, or leave the attribute value unchanged if the user
        /// presses Esc in the textbox.
        /// </summary>
        private void textBox_KeyUp(object sender, KeyEventArgs e)
        {
            switch(e.KeyCode)
            {
                case Keys.Enter:
                {
                    var text = String.Format("{0}{1}",
                        treeView.SelectedNode.Text.Contains(" =") ? treeView.SelectedNode.Text.Substring(0, treeView.SelectedNode.Text.IndexOf("=") + 2) : "",
                        textBox.Text);
                    treeView.SelectedNode.Text = text;
                    textBox_Hide(sender, e);
                }
                    break;
                case Keys.Escape:
                    textBox_Hide(sender, e);
                    break;
            }
        }

        /// <summary>
        /// Triggers the OnBeginEditing or the OnEndEditing events, appropriately.
        /// </summary>
        private void comboBox_VisibleChanged(object sender, EventArgs e)
        {
            try
            {
                if(comboBox.Visible)
                {
                    OnBeginEditing(this, new EventArgs());
                }
                else
                {
                    OnEndEditing(this, new EventArgs());
                }
            }
            catch (NullReferenceException) { }
        }

        /// <summary>
        /// Triggers the OnBeginEditing or the OnEndEditing events, appropriately.
        /// </summary>
        private void textBox_VisibleChanged(object sender, EventArgs e)
        {
            try
            {
                if(textBox.Visible)
                {
                    OnBeginEditing(this, new EventArgs());
                }
                else
                {
                    OnEndEditing(this, new EventArgs());
                }
            }
            catch (NullReferenceException) { }
        }

        /// <summary>
        /// Unchecks the edit button, re-enables the tree view and sets focus on it when the control is no longer visible.
        /// If the user pressed the OK button on the control it updates the attribute value with the date-time selected by user.
        /// Triggers the OnBeginEditing or the OnEndEditing events, appropriately.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void G2SDateTime_VisibleChanged(object sender, EventArgs e)
        {
            if (!G2SDateTime.Visible)
            {
                G2SDateTime.Enabled = false;
                toolStripButtonEdit.Checked = false;        // uncheck the edit button
                treeView.Enabled = true;                    // re-enable the tree view
                treeView.Focus();

                if (G2SDateTime.Use)
                {
                    string nodeText = treeView.SelectedNode.Text.Substring(0, treeView.SelectedNode.Text.IndexOf("=") + 2);
                    nodeText += G2SDateTime.G2SDateTime;
                    treeView.SelectedNode.Text = nodeText;
                }
            }
        }
        
        /// <summary>
        /// If the user left-clicks on an editable node (class, command, or attribute) it sets the Edit button as checked and displays the
        /// appropriate edit box type (text, combo, date-time pick) by calling toolStripButtonEdit_Click.
        /// </summary>
        private void treeView_MouseClick(object sender, MouseEventArgs e)
        {
            treeView.SelectedNode = treeView.GetNodeAt(e.X, e.Y);
            if (toolStripButtonEdit.Enabled &&
                e.Button == MouseButtons.Left &&
                e.X >= treeView.SelectedNode.Bounds.X && e.X <= (treeView.SelectedNode.Bounds.X + treeView.SelectedNode.Bounds.Width) &&
                e.Y >= treeView.SelectedNode.Bounds.Y && e.Y <= (treeView.SelectedNode.Bounds.Y + treeView.SelectedNode.Bounds.Height))
            {
                if (treeView.SelectedNode.Text == "[Select Class]" ||
                    treeView.SelectedNode.Text == "[Select Command]" ||
                    ((xmlnode)treeView.SelectedNode.Tag).nodeType == "element")
                {
                    toolStripButtonEdit.Checked = true;     // check the edit button
                    toolStripButtonEdit_Click(sender, e);   // edit the tree node
                }
                else if (((xmlnode)treeView.SelectedNode.Tag).nodeType == "attribute")
                {
                    string nodeText = treeView.SelectedNode.Text;
                    Graphics grfx = treeView.CreateGraphics();

                    Panel panel = new Panel() {
                        Name = "treeViewPanel",
                        Dock = DockStyle.Fill
                    };

                    if (nodeText.Contains("="))
                    {
                        SizeF size = grfx.MeasureString(nodeText.Substring(0, nodeText.IndexOf("=")), new Font("Microsoft Sans Serif", 8));
                        if (e.X >= treeView.SelectedNode.Bounds.X + size.Width)
                        {
                            toolStripButtonEdit.Checked = true;     // check the edit button
                            toolStripButtonEdit_Click(sender, e);   // edit the tree node
                        }
                    }
                    grfx.Dispose();
                }
                else
                {
                    toolStripButtonEdit.Checked = true;
                    toolStripButtonEdit_Click(sender, e);
                }
            }
        }
        
        /// <summary>
        /// Reset the edit mode, combo boxes, text boxes, and date pickers
        /// </summary>
        private void resetForm()
        {
            comboBox.Visible = false;                   // hide the combobox
            comboBox.Enabled = false;                   // disable the combobox

            textBox.Visible = false;                    // hide the textbox
            textBox.Enabled = false;                    // disable the textbox

            G2SDateTime.Visible = false;                // hide the datetime picker
            G2SDateTime.Enabled = false;                // disable the datetime picker
            
            toolStripButtonEdit.Checked = false;        // uncheck the edit button
            treeView.Enabled = true;                    // re-enable the tree view
            treeView.Focus();
        }
        
        /// <summary>
        /// Handles the shortcut key combinations to activate the control buttons (i.e., edit, include, exclude, add, and remove).
        /// If used in debug mode it reads the g2sCmd property when the user presses Alt+F5.
        /// </summary>
        private void treeView_KeyUp(object sender, KeyEventArgs e) 
        {
            // if the user presses E and the edit button is not checked
            if (e.Alt && e.KeyCode == Keys.E && toolStripButtonEdit.Enabled && toolStripButtonEdit.Checked == false) 
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                toolStripButtonEdit.Checked = true;     // check the edit button
                toolStripButtonEdit_Click(sender, e);   // edit the tree node
            }
            else if (e.KeyCode == Keys.Insert && toolStripButtonInclude.Enabled) 
            {  // Include XML Node
                toolStripButtonInclude_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Delete && toolStripButtonExclude.Enabled) 
            {  // Exclude XML Node
                toolStripButtonExclude_Click(sender, e);
            }
            else if (e.Alt && (e.KeyCode == Keys.Add || e.KeyCode == Keys.Oemplus) && toolStripButtonAdd.Enabled)
            {  // Add/Clone XML Node
                toolStripButtonAdd_Click(sender, e);
            }
            else if (e.Alt && (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus) && toolStripButtonRemove.Enabled)
            {  //Delete XML Node
                toolStripButtonRemove_Click(sender, e);
            }
#if DEBUG
            else if (e.Alt && e.KeyCode == Keys.F5) 
            {
                XmlDocument debugXmlDocument = g2sCmd;
            }
#endif
        }

        /// <summary>
        /// If the Edit button is checked:
        /// - brings the selected node into view (if the node is at the border of the tree view)
        /// - disables the tree view
        /// - determines the size and location of the combo and text boxes
        /// - if the selected node is the class or command it updates the content of the combo box and displays it dropped
        /// - if the selected node is an attribute it displays the appropriate edit box (combo, text, date-time pick) set with the
        ///   attribute value (if any)
        /// If the Edit button is not checked:
        /// - hides and disables the combo and text boxes and enables the tree view
        /// </summary>
        private void toolStripButtonEdit_Click(object sender, EventArgs e) 
        {
            #region if the edit button is checked
            if (toolStripButtonEdit.Checked) 
            {
                TreeNode node = treeView.SelectedNode;
                node.EnsureVisible();
                if(node != null)
                {
                    treeView.Enabled = false;
                    Rectangle bounds = node.Bounds;

                    comboBox.Location = new Point(bounds.X, bounds.Y + toolStrip.Height);
                    comboBox.Size = new Size(Math.Max(bounds.Width, 160), bounds.Height);
                    textBox.Location = comboBox.Location;
                    textBox.Size = comboBox.Size;

                    switch(node.Name)
                    {
                        case "NodeClass":
                            if(node.Text == "[Select Class]")
                            {
                                comboBox.Items.Add("[Select Class]");
                            }
                            comboBox.Items.AddRange(classes);
                            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
                            comboBox.Text = node.Text;
                            comboBox.Visible = true;
                            comboBox.Enabled = true;
                            comboBox.DroppedDown = true;
                            comboBox.Focus();
                            break;
                        case "NodeCommand":
                            if(node.Text == "[Select Command]")
                            {
                                comboBox.Items.Add("[Select Command]");
                            }
                            if(node.Parent.Text != "[Select Class]")
                            {
                                comboBox.Items.AddRange(classCommands[node.Parent.Text]);
                            }
                            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
                            comboBox.Text = node.Text;
                            comboBox.Visible = true;
                            comboBox.Enabled = true;
                            comboBox.DroppedDown = true;
                            comboBox.Focus();
                            break;
                        default:
                            xmlnode xnode = (xmlnode)node.Tag;
                            string nodeText = treeView.SelectedNode.Text;
                            Graphics grfx = treeView.CreateGraphics();
                            SizeF size = new SizeF();
                            if(xnode.nodeType != "text")
                            {
                                size = grfx.MeasureString(nodeText.Substring(0, nodeText.IndexOf("=") + 2),
                                    new Font("Microsoft Sans Serif", 8));
                            }
                            grfx.Dispose();

                            if(selectEdit(xnode.attrType) == edittype.combo)
                            {
                                if(nodeText.Contains("="))
                                {
                                    comboBox.Location = new Point(comboBox.Location.X + (int)size.Width,
                                        comboBox.Location.Y);
                                    comboBox.Text = nodeText.Substring(nodeText.IndexOf("=") + 2);
                                }
                                else
                                {
                                    comboBox.Text = nodeText;
                                }
                                comboBox.DropDownStyle = ComboBoxStyle.DropDown;
                                comboBox.Enabled = true;
                                comboBox.Visible = true;
                                comboBox.DroppedDown = true;
                                comboBox.Focus();
                            }
                            else if(selectEdit(xnode.attrType) == edittype.text)
                            {
                                treeView.SelectedNode.Text = nodeText.Substring(0, nodeText.IndexOf("=") + 2);
                                if (nodeText.Contains("="))
                                {
                                    int widthOffset = treeView.DisplayRectangle.Width;
                                    textBox.Location = new Point(node.Bounds.X + (int)size.Width,
                                        comboBox.Location.Y);
                                    textBox.Text = nodeText.Substring(nodeText.IndexOf("=") + 2);
                                }
                                else
                                {
                                    textBox.Text = nodeText;
                                }
                                
                                textBox.Enabled = true;
                                textBox.Visible = true;
                                textBox.Focus();
                            }
                            else
                            {
                                G2SDateTime.Location = new Point(comboBox.Location.X + (int)size.Width,
                                    comboBox.Location.Y);
                                if(G2SDateTime.Location.Y + G2SDateTime.Height > treeView.Bounds.Height)
                                {
                                    G2SDateTime.Location = new Point(comboBox.Location.X + (int)size.Width,
                                        treeView.Bounds.Height - G2SDateTime.Height + bounds.Height);
                                }
                                G2SDateTime.G2SDateTime = nodeText.Substring(nodeText.IndexOf("=") + 2);
                                G2SDateTime.Enabled = true;
                                G2SDateTime.Visible = true;
                                G2SDateTime.Focus();
                            }
                            break;
                    }
                }
                else
                {
                    toolStripButtonEdit.Checked = false;
                }
            }
            #endregion
            #region if the edit button is not checked
            // hide and disable the combobox and the textbox
            else 
            {
                comboBox.Visible = false;
                comboBox.Enabled = false;
                textBox.Visible = false;
                textBox.Enabled = false;
                G2SDateTime.Visible = false;
                G2SDateTime.Enabled = false;
                treeView.Enabled = true;
            }
            #endregion
        }

        /// <summary>
        /// Include the node.
        /// </summary>
        private void toolStripButtonInclude_Click(object sender, EventArgs e) 
        {
            includeNode(treeView.SelectedNode);
        }

        /// <summary>
        /// Exclude the selected node.
        /// </summary>
        private void toolStripButtonExclude_Click(object sender, EventArgs e) 
        {
            excludeNode(treeView.SelectedNode);
        }

        /// <summary>
        /// Create a copy of the selected node and adds it after itself in the tree view.
        /// </summary>
        private void toolStripButtonAdd_Click(object sender, EventArgs e) 
        {
            TreeNode selectedNode = treeView.SelectedNode;
            TreeNode copyOfSelectedNode = (TreeNode)selectedNode.Clone();
            copyOfSelectedNode.Tag = new xmlnode((xmlnode)selectedNode.Tag);
            selectedNode.Parent.Nodes.Insert(selectedNode.Index + 1, copyOfSelectedNode);
            toolStripButtonRemove.Enabled = true;
        }

        /// <summary>
        /// Remove the selected node from the tree view. Enables/disables the remove button node whether the selected node is an element/attribute.
        /// </summary>
        private void toolStripButtonRemove_Click(object sender, EventArgs e) 
        {
            treeView.SelectedNode.Remove();
            toolStripButtonRemove.Enabled = ((xmlnode)treeView.SelectedNode.Tag).nodeType == "element" 
                && !treeView.SelectedNode.Name.Contains("Node");
        }

        /// <summary>
        /// Save the current XML as the User Default Values
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonSave_Click(object sender, EventArgs e)
        {
            xmlSaveDefault = g2sCmd;
        }

        /// <summary>
        /// When the user selects a new node in the tree view it determines which buttons should be enabled and which should be disabled.
        /// </summary>
        private void treeView_AfterSelect(object sender, TreeViewEventArgs e) 
        {
            switch (e.Node.Name) 
            {
                case "NodeClass":
                case "NodeCommand":
                    toolStripButtonEdit.Enabled = editClassOrCommandNode;
                    toolStripButtonInclude.Enabled = false;
                    toolStripButtonExclude.Enabled = false;
                    toolStripButtonAdd.Enabled = false;
                    toolStripButtonRemove.Enabled = false;
                    break;
                default:
                    toolStripButtonInclude.Enabled = true;
                    toolStripButtonExclude.Enabled = true;
                    // element
                    if (e.Node.Nodes.Count > 0)
                    {
                        toolStripButtonEdit.Enabled = false;
                        toolStripButtonAdd.Enabled = true;
                        toolStripButtonRemove.Enabled = true;
                    }
                    // attribute
                    else
                    {
                        toolStripButtonEdit.Enabled = true;
                        toolStripButtonAdd.Enabled = false;
                        toolStripButtonRemove.Enabled = false;
                    }
                    break;
            }
        }

        /// <summary>
        /// Updates the data stored in the Tag property of the class and command tree view nodes.
        /// Adds the attributes and/or elements of the command to the tree view along with their updated Tag properties.
        /// If a command has multiple subelements it 'excludes' all subelements except the first subelement.
        /// </summary>
        private void UpdateTree()
        {
            try
            {
                xmlns.Clear();
                XmlDocument schemaDoc;

                // Verify the class.command was sent in dictionaries to InitializeControl()
                if(!nameSpaceCommand.ContainsKey(treeView.Nodes[0].Text + "." + treeView.Nodes[0].Nodes[0].Text))
                {
                    //MessageBox.Show(string.Format("{0}.{1} not found in the data sent to the XMLEditor.", treeView.Nodes[0].Text, treeView.Nodes[0].Nodes[0].Text));
                    return;
                }

                // Get namespace values from class if prefix differs from command
                if(xmlSchemaList.GetPrefixFromClass(treeView.Nodes[0].Text) != nameSpaceCommand[treeView.Nodes[0].Text + "." + treeView.Nodes[0].Nodes[0].Text])
                {
                    schemaDoc = xmlSchemaList.GetSchemaFromClass(treeView.Nodes[0].Text);
                    foreach (XmlAttribute attr in schemaDoc.GetElementsByTagName("xs:schema")[0].Attributes)
                    {
                        if(attr.Name.Contains("xmlns:") && attr.Name.Substring(6) != "xs" &&
                           !xmlns.ContainsKey(attr.Name.Substring(6)))
                        {
                            xmlns.Add(attr.Name.Substring(6), attr.Name.Substring(6) + "=\"" + attr.Value + "\"");
                        }
                    }
                }

                // Get schema for command
                schemaDoc = xmlSchemaList.GetSchemaFromItem(treeView.Nodes[0].Text, nameSpaceCommand[treeView.Nodes[0].Text + "." + treeView.Nodes[0].Nodes[0].Text]);
                foreach (XmlAttribute attr in schemaDoc.GetElementsByTagName("xs:schema")[0].Attributes)
                {
                    if(attr.Name.Contains("xmlns:") && attr.Name.Substring(6) != "xs" &&
                       !xmlns.ContainsKey(attr.Name.Substring(6)))
                    {
                        xmlns.Add(attr.Name.Substring(6), attr.Name.Substring(6) + "=\"" + attr.Value + "\"");
                    }
                }
                
                command = G2S.Command(treeView.Nodes[0].Text, treeView.Nodes[0].Nodes[0].Text);
                #region update the TreeViewNode.Tag of the class and command nodes
                // class node
                var xmlnode = new xmlnode
                {
                    nodeType = "element",
                    nodeNamespace = command.ChildNodes[1].Attributes["namespace"].Value
                };
                treeView.Nodes[0].Tag = xmlnode;
                // command node
                xmlnode = new xmlnode {nodeType = "element"};
                foreach (XmlAttribute a in command.ChildNodes[1].ChildNodes[0].Attributes)
                    switch (a.Name)
                    {
                        case "sequence_minOccurs":
                            xmlnode.sequence_minOcc = a.Value;
                            break;
                        case "sequence_maxOccurs":
                            xmlnode.sequence_maxOcc = a.Value;
                            break;
                        case "choice_minOccurs":
                            xmlnode.choice_minOcc = a.Value;
                            break;
                        case "choice_maxOccurs":
                            xmlnode.choice_maxOcc = a.Value;
                            break;
                        case "namespace":
                            xmlnode.nodeNamespace = a.Value;
                            if (!xmlns.ContainsKey(a.Value))
                            {
                                foreach(XmlAttribute attr in xmlSchemaList.GetSchemaFromPrefix(a.Value).GetElementsByTagName("xs:schema")[0].Attributes)
                                {
                                    if (attr.Name == "xmlns:" + a.Value)
                                    {
                                        xmlns.Add(a.Value, a.Value + "=\"" + attr.Value + "\"");
                                        break;
                                    }
                                }
                            }
                            break;
                    }
                treeView.Nodes[0].Nodes[0].Tag = new xmlnode(xmlnode);
                #endregion
                foreach (XmlNode n in command.ChildNodes[1].ChildNodes[0].ChildNodes)
                {
                    addTreeNode(n, treeView.Nodes[0].Nodes[0]);
                }
                #region exclude some nodes if choice minOccurs or maxOccurs is set
                bool firstElement = true;
                if (((xmlnode)treeView.Nodes[0].Nodes[0].Tag).choice_minOcc != "" || ((xmlnode)treeView.Nodes[0].Nodes[0].Tag).choice_maxOcc != "")
                {
                    for (int i = 0; i < treeView.Nodes[0].Nodes[0].Nodes.Count; i++)
                    {
                        if (((xmlnode)treeView.Nodes[0].Nodes[0].Nodes[i].Tag).nodeType == "element")
                        {
                            if(firstElement)
                            {
                                firstElement = false;
                            }
                            else
                            {
                                excludeNode(treeView.Nodes[0].Nodes[0].Nodes[i]);
                            }
                        }
                    }
                }
                #endregion
                treeView.SelectedNode.Expand();
            }
            catch (Exception e)
            {
                MessageBox.Show("The schema for " + treeView.Nodes[0].Text + " was not found.\n\n" 
                    + "Please press Ctrl-C to copy these message contents and paste it into an email addressed to Cathy Osterhout:\n\n" + e.Message + "\n\n" + e.StackTrace, 
                    "Schema not found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        
        /// <summary>
        /// Adds the indicated node to the tree view. If the parent tree view node contains other child nodes with the same text
        /// it excludes all but the first such child.
        /// </summary>
        /// <param name="xNode">Reference to the XML node with the details from schema files, to be added to the tree view.</param>
        /// <param name="treeParentNode">Reference to the parent node under which the indicated node should be added to the tree view.</param>
        private void addTreeNode(XmlNode xNode, TreeNode treeParentNode)
        {
            TreeNode treeNode;
            xmlnode xmlnode;

            xmlnode = new xmlnode {nodeType = xNode.Name};
            if (xNode.Name == "element")
            {
                treeNode = treeParentNode.Nodes.Add(xNode.Attributes["name"].Value);
                xmlnode.minOcc = (xNode.Attributes["minOccurs"] == null) ? "1" : xNode.Attributes["minOccurs"].Value;
                xmlnode.maxOcc = (xNode.Attributes["maxOccurs"] == null) ? "1" : xNode.Attributes["maxOccurs"].Value;
                xmlnode.sequence_minOcc = (xNode.Attributes["sequence_minOccurs"] == null) ? "" : xNode.Attributes["sequence_minOccurs"].Value;
                xmlnode.sequence_maxOcc = (xNode.Attributes["sequence_maxOccurs"] == null) ? "" : xNode.Attributes["sequence_maxOccurs"].Value;
                xmlnode.choice_minOcc = (xNode.Attributes["choice_minOccurs"] == null) ? "" : xNode.Attributes["choice_minOccurs"].Value;
                xmlnode.choice_maxOcc = (xNode.Attributes["choice_maxOccurs"] == null) ? "" : xNode.Attributes["choice_maxOccurs"].Value;
                xmlnode.nodeNamespace = (xNode.Attributes["namespace"] == null) ? "g2s" : xNode.Attributes["namespace"].Value;
                //JTA solution
                xmlnode.attrType = (xNode.Attributes["type"] == null) ? "" : xNode.Attributes["type"].Value;

                foreach(XmlNode n in xNode.ChildNodes)
                {
                    addTreeNode(n, treeNode);
                }
                if (xNode.Attributes["name"].Value == "integerValue" || xNode.Attributes["name"].Value == "decimalValue" ||
                    xNode.Attributes["name"].Value == "stringValue" || xNode.Attributes["name"].Value == "booleanValue" ||
                    xNode.Attributes["type"] != null)
                {
                    TreeNode n = treeNode.Nodes.Add("");
                    xmlnode t = new xmlnode();
                    if(xNode.Attributes["name"].Value == "booleanValue")
                    {
                        t.attrType = "boolean";
                    }
                    t.nodeType = "text";
                    t.nodeUse = "required";
                    n.Tag = t;
                }
                // exclude some nodes if choice minOccurs or maxOccurs is set
                bool firstElement = true;
                if (xmlnode.choice_minOcc != "" || xmlnode.choice_maxOcc != "")
                {
                    for (int i = 0; i < treeNode.Nodes.Count; i++)
                        if (((xmlnode)treeNode.Nodes[i].Tag).nodeType == "element")
                        {
                            if(firstElement)
                            {
                                firstElement = false;
                            }
                            else
                            {
                                excludeNode(treeNode.Nodes[i]);
                            }
                        }
                }
            }
            // xnode.Name == "attribute"
            else
            {
                if (!xNode.OuterXml.Contains("ref=\""))
                {
                    foreach (XmlAttribute a in xNode.Attributes)
                    {
                        switch (a.Name)
                        {
                            case "name":
                                if(xNode.Attributes["default"] != null)
                                {
                                    xmlnode.defaultValue = xNode.Attributes["default"].Value;
                                }
                                break;
                            case "use":
                                xmlnode.nodeUse = a.Value;
                                break;
                            case "type":
                                xmlnode.attrType = a.Value;
                                break;
                            case "namespace":
                                xmlnode.nodeNamespace = a.Value;
                                break;
                        }
                    }
                }
                else
                {
                    foreach (XmlAttribute a in xNode.Attributes)
                    {
                        switch (a.Name)
                        {
                            case "ref":
                                if(xNode.Attributes["default"] != null)
                                {
                                    xmlnode.defaultValue = xNode.Attributes["default"].Value;
                                }
                                xmlnode.nodeNamespace = a.Value.Split(':')[0];
                                break;
                            case "use":
                                xmlnode.nodeUse = a.Value;
                                break;
                            case "type":
                                xmlnode.attrType = a.Value;
                                break;
                        }
                    }
                   
                }
                treeNode = !xNode.OuterXml.Contains("ref=\"")
                    ? treeParentNode.Nodes.Add((xNode.Attributes["name"].Value.Contains(":")
                        ? xNode.Attributes["name"].Value.Split(':')[1]
                            : xNode.Attributes["name"].Value) + " = " + xmlnode.defaultValue)
                        :treeParentNode.Nodes.Add((xNode.Attributes["ref"].Value.Contains(":") 
                            ? xNode.Attributes["ref"].Value.Split(':')[1]
                            : xNode.Attributes["ref"].Value) + " = " + xmlnode.defaultValue);
                if(xmlnode.nodeUse == "optional")
                {
                    treeNode.BackColor = Color.SkyBlue;
                }

                #region add text TreeNode
                if (xNode.ParentNode.Attributes["default"] != null) {
                    TreeNode textNode = treeNode.Parent.Nodes.Add(xNode.ParentNode.Attributes["default"].Value);
                    xmlnode textnode = new xmlnode();
                    if(treeNode.Parent.Text == "booleanValue")
                    {
                        textnode.attrType = "boolean";
                    }
                    textnode.nodeType = "text";
                    textnode.defaultValue = xNode.ParentNode.Attributes["default"].Value;
                    textnode.nodeUse = "required";
                    textNode.Tag = textnode;
                }
                #endregion
            }
            treeNode.Tag = xmlnode;
        }

        /// <summary>
        /// Sets the Tag.include property to true and sets the background color to blue (optional) or white (required) for the indicated node
        /// and all its children.
        /// </summary>
        /// <param name="n">Reference to the node to be included.</param>
        private void includeNode(TreeNode n)
        {
            var xnode = new xmlnode((xmlnode)n.Tag) {include = true};
            n.Tag = xnode;
            n.BackColor = xnode.nodeUse == "optional" ? Color.SkyBlue : Color.White;

            foreach(TreeNode child in n.Nodes)
            {
                includeNode(child);
            }
        }

        /// <summary>
        /// Sets the Tag.include property to false and sets the background color to coral for the indicated node and all its children.
        /// </summary>
        /// <param name="n">Reference to the node to be excluded.</param>
        private void excludeNode(TreeNode n)
        {
            var xnode = new xmlnode((xmlnode)n.Tag) {include = false};
            n.Tag = xnode;
            n.BackColor = Color.Coral;

            foreach(TreeNode child in n.Nodes)
            {
                excludeNode(child);
            }
        }

        /// <summary>
        /// Returns the type of edit box (text, combo, or date-time picker) to display based on the attribute type.
        /// </summary>
        /// <param name="attrType">G2S attribute type.</param>
        /// <returns>Type of edit box to display.</returns>
        private edittype selectEdit(string attrType) 
        {
            switch (attrType) 
            {
                case "boolean":
                    comboBox.Items.AddRange(new object[] { "true", "false" });
                    return edittype.combo;
                case "dateTime":
                case "t_g2sDateTime":
                    return edittype.dateTime;
                case "t_deviceId":
                    comboBox.Items.AddRange(new object[] { "-1", "0", "1", "2", "3", "4", "5" });
                    return edittype.combo;
                case "t_eventCode":
                    foreach (TreeNode node in treeView.SelectedNode.Parent.Nodes) 
                    {
                        if (node.Text.Substring(0, node.Text.IndexOf(" = ")) == "deviceClass") 
                        {
                            string deviceClass = node.Text.Substring(node.Text.IndexOf("=") + 2);
                            if(deviceClass.Length < 4)
                            {
                                return edittype.text;
                            }
                            deviceClass = deviceClass.Substring(4);
                            string[] e = events(deviceClass);
                            if (e != null) 
                            {
                                comboBox.Items.Add("G2S_all");
                                comboBox.Items.AddRange(e);
                                return edittype.combo;
                            }
                        }
                    }
                    break;
                default:
                    List<string> values = G2S.attributeValues(attrType, new List<string>());
                    if (values.Count > 0) 
                    {
                        foreach(string value in values)
                        {
                            comboBox.Items.Add(value);
                        }
                        return edittype.combo;
                    }
                    break;
            }
            return edittype.text;
        }
        
        /// <summary>
        /// Adds the node to the g2sCommand.
        /// </summary>
        /// <param name="node">Tree view node.</param>
        /// <param name="xParent">XML parent node of the node to be added.</param>
        private void addNode(TreeNode node, XmlNode xParent) 
        {
            string[] tempXmlns = new string[xmlns.Keys.Count];
            xmlns.Keys.CopyTo(tempXmlns, 0);
            try
            {
                if(node.Tag != null && ((xmlnode)node.Tag).include)
                {
                    if(((xmlnode)node.Tag).nodeType == "element")
                    {
                        string xml = "";
                        if(((xmlnode)node.Tag).attrType == "")
                            if(xmlns.ContainsKey(((xmlnode)node.Tag).nodeNamespace))
                            {
                                xml = xmlns[((xmlnode)node.Tag).nodeNamespace];
                            }
                            else
                            {
                                //MessageBox.Show("The namespace " + ((xmlnode)node.Tag).nodeNamespace + " was not found in the loaded schemas. Please update the simulator.");
                            }
                        else
                        {
                            xml = ((xmlnode)node.Tag).nodeNamespace == "xs"
                                ? xmlns[tempXmlns[Array.IndexOf(tempXmlns, "g2s")]]
                                : xmlns[tempXmlns[Array.IndexOf(tempXmlns, ((xmlnode)node.Tag).nodeNamespace)]];
                        }
                        // Fix for IGT extensions
                        xml = xmlns[
                            ((xmlnode)node.Tag).attrType == ""
                                ? ((xmlnode)node.Tag).nodeNamespace
                                : ((xmlnode)node.Tag).nodeNamespace == "xs"
                                    ? tempXmlns.Length == 1
                                        ? tempXmlns[0]
                                        : tempXmlns[Array.IndexOf(tempXmlns, "g2s") == 0 ? 1 : 0]
                                    : tempXmlns[Array.IndexOf(tempXmlns, ((xmlnode)node.Tag).nodeNamespace)]
                            ];


                        XmlNode element = Helper.AddNSElement(node.Text, xParent, xml);
                        foreach(TreeNode n in node.Nodes)
                        {
                            addNode(n, element);
                        }
                    }
                    else if(((xmlnode)node.Tag).nodeType == "attribute")
                    {
                        Helper.AddNSAttribute(node.Text.Substring(0, node.Text.IndexOf(" =")),
                            node.Text.Substring(node.Text.IndexOf("=") + 2),
                            xParent, xmlns[((xmlnode)node.Tag).nodeNamespace]);
                    }
                    else
                    {
                        xParent.AppendChild(g2sCommand.CreateTextNode(node.Text));
                    }
                }
            }
            catch(Exception)
            {
                //MessageBox.Show(e.Message + "\n\n" + e.StackTrace + "\n\n" + ((xmlnode)node.Tag).nodeNamespace + "\n" + string.Join(", ", tempXmlns));
            }
        }

        /// <summary>
        /// Returns all the events for a specified class or for all classes.
        /// </summary>
        /// <param name="className">Name of the class.</param>
        /// <returns>Events of the named class.</returns>
        private string[] events(string className)
        {
            var eTemp = new List<string>();
            if (className == "all")
            {
                // Grab all the event nodes in the event code file
                foreach(var eventList in ClassEventCodes)
                {
                    eTemp.AddRange(eventList.EventCodes);
                }
            }
            else
            {
                // Grab only the event codes for the requested class
                var events = ClassEventCodes.Where(c => c.ClassName == className).SelectMany(e => e.EventCodes).ToList();
                if(events.Any())
                {
                    eTemp.AddRange(events);
                }
            }

            return eTemp.ToArray();
        }
        
        // Convert ASCII input string to UTF-8
        private string ConvertAsciiToUTF8(string inAsciiString)
        {
            var utf8 = new System.Text.UTF8Encoding();
            byte[] byteArray = new byte[utf8.GetByteCount(inAsciiString)];
            byteArray = utf8.GetBytes(inAsciiString);
            string strEncoded = "";
            foreach (char c in inAsciiString)
            {
                if(Convert.ToUInt32(c) > 127)
                {
                    strEncoded += "U+00" + Convert.ToUInt32(c).ToString("X");
                }
                else
                {
                    strEncoded += c;
                }
            }
            return strEncoded;
        }

        #endregion Private Methods
    }

    #region Helper class

    public class xmlnode 
    {
        public string nodeType;            // element, attribute, or text
        public string nodeNamespace;       // the namespace of the element or attribute
        public string attrType;            // boolean, dateTime, and so on
        public string nodeUse;             // optional or required - for attributes
        public string minOcc, maxOcc;      // minOcc and maxOcc - for elements
        public string sequence_minOcc, sequence_maxOcc;    // sequence minOcc and maxOcc - for elements
        public string choice_minOcc, choice_maxOcc;        // choice minOcc and maxOcc - for elements
        public string defaultValue;        // defaultValue - for attributes
        public bool include;               // if it should be included in the command

        /// <summary>
        /// Constructor - sets all the strings to "" and include to true.
        /// </summary>
        public xmlnode() 
        {
            nodeType = nodeNamespace = attrType = nodeUse = minOcc = maxOcc =
                sequence_minOcc = sequence_maxOcc = choice_minOcc = choice_maxOcc = defaultValue = "";
            include = true;
        }

        /// <summary>
        /// Sets all the values to be the same as the values of the copy xmlnode passed.
        /// </summary>
        /// <param name="copy"></param>
        public xmlnode(xmlnode copy) 
        {
            nodeType = copy.nodeType;
            nodeNamespace = copy.nodeNamespace;
            attrType = copy.attrType;
            nodeUse = copy.nodeUse;
            minOcc = copy.minOcc;
            maxOcc = copy.maxOcc;
            sequence_minOcc = copy.sequence_minOcc;
            sequence_maxOcc = copy.sequence_maxOcc;
            choice_minOcc = copy.choice_minOcc;
            choice_maxOcc = copy.choice_maxOcc;
            defaultValue = copy.defaultValue;
            include = copy.include;
        }
    }

    public enum edittype
    {
        combo, 
        text, 
        dateTime
    };

    /// <summary>
    /// Structure for class event codes.
    /// </summary>
    public class ClassEventCodes
    {
        /// <summary>
        /// Name of the class.
        /// </summary>
        public string ClassName;

        /// <summary>
        /// List of event codes.
        /// </summary>
        public List<string> EventCodes;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public ClassEventCodes()
        {
            ClassName = string.Empty;
            EventCodes = new List<string>();
        }

        /// <summary>
        /// Initializing constructor.
        /// </summary>
        /// <param name="cls">The name of the class.</param>
        /// <param name="events">The list of event codes.</param>
        public ClassEventCodes(string cls, List<string> events)
        {
            ClassName = cls;
            EventCodes = events;
        }
    }

    #endregion Helper class
}