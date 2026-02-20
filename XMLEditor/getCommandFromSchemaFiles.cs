using System;
using System.Collections.Generic;
using System.Xml;
using System.Windows.Forms;
using XmlSchemaDoc;

namespace XMLEditor 
{
    using System.Linq;

    class getCommandFromSchemaFiles 
    {
        /// <summary>
        /// Reference to the XSD schema loaded in memory for the indicated class.
        /// </summary>
        private XmlDocument classSchema = new XmlDocument();
        
        /// <summary>
        /// <![CDATA[
        /// <?xml version="1.0" encoding="utf-8"?>
        /// <element name="download" namespace="g2s">
        ///     <element name="setScript" namespace="g2s">
        ///         <attribute name="scriptId" type="t_scriptId" namespace="g2s" use="required" />
        ///         <element name="commandList" namespace="g2s" choice_maxOccurs="unbounded">
        ///             <element name="packageCmd" namespace="g2s">
        ///                 <attribute name="pkgId" type="t_packageId" namespace="g2s" use="required" />
        ///                 <attribute name="operation" type="t_operPackage" namespace="g2s" use="required" />
        ///                 <attribute name="commandString" use="optional" default="" namespace="g2s" type="string" minLen="0" maxLen="256" />
        ///                 <attribute name="deletePkgAfter" type="boolean" namespace="g2s" use="optional" default="false" />
        ///                 <attribute name="cmdSequence" use="required" namespace="g2s" type="int" minIncl="0" />
        ///             </element>
        ///         </element>
        ///         <attribute name="startDateTime" type="dateTime" namespace="g2s" use="optional" />
        ///         <attribute name="endDateTime" type="dateTime" namespace="g2s" use="optional" />
        ///         <attribute name="disableCondition" type="t_disableConditions" namespace="g2s" use="required" />
        ///         <attribute name="applyCondition" type="t_applyConditions" namespace="g2s" use="required" />
        ///         <attribute name="reasonCode" type="t_reasonCodes" namespace="g2s" use="optional" default="" />
        ///     </element>
        /// </element>
        /// ]]>
        /// </summary>
        private XmlDocument command;

        /// <summary>
        /// <![CDATA[
        /// <?xml version="1.0" encoding="utf-8"?>
        /// <element name="download" namespace="g2s">
        ///     <element name="setScript" namespace="g2s">
        ///         <attribute name="scriptId" type="t_scriptId" namespace="g2s" use="required" />
        ///         <attribute name="startDateTime" type="dateTime" namespace="g2s" use="optional" />
        ///         <attribute name="endDateTime" type="dateTime" namespace="g2s" use="optional" />
        ///         <attribute name="disableCondition" type="t_disableConditions" namespace="g2s" use="required" />
        ///         <attribute name="applyCondition" type="t_applyConditions" namespace="g2s" use="required" />
        ///         <attribute name="reasonCode" type="t_reasonCodes" namespace="g2s" use="optional" default="" />
        ///         <element name="commandList" namespace="g2s" choice_maxOccurs="unbounded">
        ///             <element name="packageCmd" namespace="g2s">
        ///                 <attribute name="pkgId" type="t_packageId" namespace="g2s" use="required" />
        ///                 <attribute name="operation" type="t_operPackage" namespace="g2s" use="required" />
        ///                 <attribute name="commandString" use="optional" default="" namespace="g2s" type="string" minLen="0" maxLen="256" />
        ///                 <attribute name="deletePkgAfter" type="boolean" namespace="g2s" use="optional" default="false" />
        ///                 <attribute name="cmdSequence" use="required" namespace="g2s" type="int" minIncl="0" />
        ///             </element>
        ///         </element>
        ///     </element>
        /// </element>
        /// ]]>
        /// </summary>
        private XmlDocument updatedCommand;

        /// <summary>
        /// Dictionary of namespaces and commands.
        /// </summary>
        private Dictionary<string, string> nameSpaceCommand;

        /// <summary>
        /// Reference to IGT extension XSD loaded in memory, namespace name.
        /// </summary>
        private Dictionary<XmlDocument, string> IGTExtNameSpace;

        /// <summary>
        /// Location of the folder from which the application was launched/started.
        /// </summary>
        private string appPath;

        /// <summary>
        /// Reference to the XmlSchemaList instance.
        /// </summary>
        private XmlSchemaList schemaList;

        /// <summary>
        /// Array of additional schema files to check.
        /// </summary>
        private string[] addlSchemaFiles = { "g2sIncludeGlobal", "g2sIncludeConfig", "xmldsig-core-schema" };

        /// <summary>
        /// Array of known IGT extensions that may not be in other schema docs.
        /// </summary>
        private string[] IGTExtensions = { "IGT_licensing", "IGT_playerContext", "G2S_gameLink", "G2S_chooser", "G2S_hardware", "G2S_mystery", "G2S_spc" };

        private List<string> importedSchemas;

        /// <summary>
        /// Initializes schema and nameSpace with the references passed.
        /// Creates a new IGTExtNameSpace dictionary.
        /// </summary>
        /// <param name="schema">(class name, reference to XSD loaded in memory)</param>
        /// <param name="nameSpace">(reference to XSD loaded in memory, namespace name)</param>
        public getCommandFromSchemaFiles(Dictionary<string, string> nameSpaceCommand, string appPath, int schemaMode)
        {
            this.nameSpaceCommand = nameSpaceCommand;
            this.appPath = appPath;
            IGTExtNameSpace = new Dictionary<XmlDocument, string>();

            schemaList = XmlSchemaList.Instance;
            schemaList.SetSchemaMode(schemaMode);

            // Initialize the list of imported schemas
            importedSchemas = new List<string>();
        }

        /// <summary>
        /// Gets and returns all the data about the command and its child elements and/or attributes.
        /// </summary>
        /// <param name="className">Name of the class.</param>
        /// <param name="commandName">Name of the command.</param>
        /// <returns>e.g., '<?xml version="1.0" encoding="utf-8"?><element name="download" namespace="g2s"><element name="setScript" namespace="g2s"><attribute name="scriptId" type="t_scriptId" namespace="g2s" use="required" /><attribute name="startDateTime" type="dateTime" namespace="g2s" use="optional" /><attribute name="endDateTime" type="dateTime" namespace="g2s" use="optional" /><attribute name="disableCondition" type="t_disableConditions" namespace="g2s" use="required" /><attribute name="applyCondition" type="t_applyConditions" namespace="g2s" use="required" /><attribute name="reasonCode" type="t_reasonCodes" namespace="g2s" use="optional" default="" /><element name="commandList" namespace="g2s" choice_maxOccurs="unbounded"><element name="packageCmd" namespace="g2s"><attribute name="pkgId" type="t_packageId" namespace="g2s" use="required" /><attribute name="operation" type="t_operPackage" namespace="g2s" use="required" /><attribute name="commandString" use="optional" default="" namespace="g2s" type="string" minLen="0" maxLen="256" /><attribute name="deletePkgAfter" type="boolean" namespace="g2s" use="optional" default="false" /><attribute name="cmdSequence" use="required" namespace="g2s" type="int" minIncl="0" /></element><element name="moduleCmd" namespace="g2s"><attribute name="modId" type="t_moduleId" namespace="g2s" use="required" /><attribute name="operation" type="t_operModule" namespace="g2s" use="required" /><attribute name="pkgId" type="t_packageId" namespace="g2s" use="optional" /><attribute name="cmdSequence" use="required" namespace="g2s" type="int" minIncl="0" /></element><element name="systemCmd" namespace="g2s"><attribute name="operation" type="t_operSystem" namespace="g2s" use="required" /><attribute name="cmdSequence" use="required" namespace="g2s" type="int" minIncl="0" /></element></element><element name="authorizeList" namespace="g2s" minOccurs="0"><element name="authorizeItem" namespace="g2s" maxOccurs="unbounded"><attribute name="hostId" type="t_deviceId" namespace="g2s" use="required" /><attribute name="timeoutDate" type="dateTime" namespace="g2s" use="optional" /><attribute name="timeoutAction" type="t_timeoutActionTypes" namespace="g2s" use="optional" default="G2S_ignore" /></element></element></element></element>'</returns>
        public XmlDocument Command(string className, string commandName) 
        {
            XmlNode element;
            try
            {
                #region get command namespace
                if (nameSpaceCommand.ContainsKey(className + "." + commandName))
                {
                    classSchema = schemaList.GetSchemaFromItem(className, nameSpaceCommand[className + "." + commandName]);
                    if(classSchema == null && schemaList.GetPrefixFromClass(className) != nameSpaceCommand[className + "." + commandName])
                    {
                        classSchema = schemaList.GetSchemaFromPrefix(nameSpaceCommand[className + "." + commandName]);
                    }
                }
                else
                {
                    if(schemaList.GetPrefixFromClass(className) == "")
                    {
                        System.Windows.Forms.MessageBox.Show("Schema not loaded for " + className + ".");
                    }
                    else if(!nameSpaceCommand.ContainsKey(className + "." + commandName))
                    {
                        System.Windows.Forms.MessageBox.Show("Namespace not found for " + className + "." + commandName + ".");
                    }
                }
                #endregion get command namespace

                IGTExtNameSpace.Clear();
                importedSchemas.Clear();
                GetImportedSchemaFiles(classSchema);
                /*foreach (XmlNode node in classSchema.GetElementsByTagName("xs:import"))
                {
                    foreach (XmlAttribute attr in classSchema.GetElementsByTagName("xs:schema")[0].Attributes)
                    {
                        if (attr.Value == node.Attributes["namespace"].Value) // && XmlSchemaList.ContainsNamespace(attr.Name.Substring(6)))
                        {
                            XmlDocument xsd = new XmlDocument();
                            xsd.XmlResolver = null;
                            xsd.Load(System.IO.Path.Combine(appPath, node.Attributes["schemaLocation"].Value));
                            IGTExtNameSpace.Add(xsd, attr.Name.Substring(6));
                            break;
                        }
                    }
                }*/

                command = new XmlDocument();
                // <?xml version="1.0" encoding="utf-8"?>
                command.InsertBefore(command.CreateXmlDeclaration("1.0", "utf-8", null), command.DocumentElement);
                element = command.InsertAfter(command.CreateElement("element"), command.ChildNodes[0]);
                // e.g., <element name="download" namespace="g2s">
                Helper.AddAttribute("name", className, element);
                Helper.AddAttribute("namespace", schemaList.GetPrefixFromClass(className), element);

                foreach (XmlNode root in classSchema.ChildNodes.Cast<XmlNode>().Where(r => r.NodeType == XmlNodeType.Element))
                {
                    foreach(XmlNode node in root.ChildNodes)
                    {
                        // if the XML node in the schema file (XSD) has the name xs:element and the name attribute the same as the command name
                        if(node.Name == "xs:element" && node.Attributes["name"].Value == commandName)
                        {
                            // e.g, <element name="setScript" namespace="g2s">
                            element = Helper.AddElement("element", command.ChildNodes[1]);
                            Helper.AddAttribute("name", commandName, element);
                            Helper.AddAttribute("namespace", nameSpaceCommand[className + "." + commandName], element);
                            // get all the data about its child elements/attributes, if any
                            traverse(node, element);

                            #region Special case for bonus.setBonusValue
                            // Special case for bonus.setBonusValue - there are two elements in the schema for setLevelValue which is apparently valid, but it's incorrect.
                            if(className == "bonus" && commandName == "setBonusValue")
                            {
                                XmlNode setLevelValueNode = command.DocumentElement.SelectSingleNode(".//element[@name='setLevelValue']");
                                if(setLevelValueNode != null && setLevelValueNode.ParentNode != null && setLevelValueNode.HasChildNodes
                                    && setLevelValueNode.FirstChild.Attributes["name"].Value == "setLevelValue")
                                {
                                    var secondNode = setLevelValueNode.FirstChild.CloneNode(true);
                                    foreach(XmlAttribute a in setLevelValueNode.Attributes.Cast<XmlAttribute>().Where(attr => secondNode.Attributes[attr.Name] == null))
                                    {
                                        Helper.AddAttribute(a.Name, a.Value, secondNode);
                                    }
                                    var parentNode = setLevelValueNode.ParentNode;
                                    parentNode.ReplaceChild(secondNode, setLevelValueNode);
                                }
                            }
                            #endregion Special case for bonus.setBonusValue

                            placeAttributesBeforeElements(command, command);
                            break;
                        }
                    }
                }
                return updatedCommand;
            }
            catch (Exception e)
            {
                System.Windows.Forms.MessageBox.Show(String.Format("Error Occurred: {0}\n\n{1}", e.Message, e.StackTrace));
                return null;
            }
        }

        /// <summary>
        /// Recursively get imported and included schema files.
        /// </summary>
        /// <param name="originalDoc">The root schema document.</param>
        public void GetImportedSchemaFiles(XmlDocument originalDoc)
        {
            // Get imported schemas.
            foreach(XmlNode node in originalDoc.GetElementsByTagName("xs:import"))
            {
                foreach(XmlAttribute attr in originalDoc.GetElementsByTagName("xs:schema")[0].Attributes)
                {
                    if(attr.Name.StartsWith("xmlns:") && !importedSchemas.Contains(attr.Name))
                    {
                        var schemaLocation = node.Attributes["schemaLocation"].Value;
                        var schemaLocationFileName = schemaLocation.Substring(0, schemaLocation.IndexOf('.'));
                        if(attr.Value == node.Attributes["namespace"].Value &&
                           !addlSchemaFiles.Contains(schemaLocationFileName))
                        {
                            XmlDocument xsd = new XmlDocument();
                            xsd.XmlResolver = null;
                            xsd.Load(System.IO.Path.Combine(appPath, schemaLocation));
                            if(!IGTExtNameSpace.ContainsKey(xsd))
                            {
                                IGTExtNameSpace.Add(xsd, attr.Name.Substring(6));
                                importedSchemas.Add(attr.Name);
                                GetImportedSchemaFiles(xsd);
                            }
                            break;
                        }
                    }
                }
            }
            // Get included schemas.
            foreach(XmlNode node in originalDoc.GetElementsByTagName("xs:include"))
            {
                var schemaLocation = node.Attributes["schemaLocation"].Value;
                var schemaLocationFileName = schemaLocation.Substring(0, schemaLocation.IndexOf('.'));
                if(!addlSchemaFiles.Contains(schemaLocationFileName) && !importedSchemas.Contains(schemaLocationFileName))
                {
                    XmlDocument xsd = new XmlDocument();
                    xsd.XmlResolver = null;
                    xsd.Load(System.IO.Path.Combine(appPath, schemaLocation));
                    if(!IGTExtNameSpace.ContainsKey(xsd) &&
                       xsd.GetElementsByTagName("xs:schema")[0].Attributes.Count > 1)
                    {
                        var attr = xsd.GetElementsByTagName("xs:schema")[0].Attributes[0];
                        IGTExtNameSpace.Add(xsd, attr.Name.Substring(6));
                        importedSchemas.Add(schemaLocationFileName);
                        GetImportedSchemaFiles(xsd);
                    }
                }
            }
        }

        /// <summary>
        /// If the attribute type has distinct values, rather than a range of values, it returns all the distinct values.
        /// </summary>
        /// <param name="attributeType">Type of attribute.</param>
        /// <param name="values">List of distinct values.</param>
        /// <returns>List of distinct attribute values.</returns>
        public List<string> attributeValues(string attributeType, List<string> values) 
        {
            bool found = false;

            foreach (XmlNode n in classSchema.GetElementsByTagName("xs:schema").Item(0).ChildNodes)
            {
                if (n.Name == "xs:simpleType" && n.Attributes["name"].Value == attributeType)
                {
                    found = true;
                    attributeValues(n, values);
                    break;
                }
            }

            if (!found)
            {
                foreach (string addlSchemaName in addlSchemaFiles)
                {
                    foreach(XmlNode n in schemaList.GetSchemaFromClass(addlSchemaName).ChildNodes[2].ChildNodes)
                    {
                        if (n.Name == "xs:simpleType" && n.Attributes["name"].Value == attributeType)
                        {
                            found = true;
                            attributeValues(n, values);
                            break;
                        }
                    }
                }
            }

            return values;
        }

        /// <summary>
        /// Recursively adds each distinct attribute value found.
        /// </summary>
        /// <param name="node">Reference to the XSD node.</param>
        /// <param name="values">List of distinct attribute values.</param>
        private void attributeValues(XmlNode node, List<string> values)
        {
            switch (node.Name)
            {
                case "xs:union":
                    string memberTypes = node.Attributes["memberTypes"].Value;
                    string simpleType;
                    while (memberTypes.IndexOf(" ") > 0 && memberTypes.IndexOf(" ") < memberTypes.Length)
                    {
                        simpleType = memberTypes.Substring(0, memberTypes.IndexOf(" "));
                        simpleType = simpleType.Substring(simpleType.IndexOf(":") + 1);
                        if(simpleType != "t_extensibleList")
                        {
                            attributeValues(simpleType, values);
                        }
                        // Add IGT Classes to class list
                        if (simpleType == "t_deviceClassBase")
                        {
                            foreach (string strExt in IGTExtensions)
                            {
                                if(!values.Contains(strExt))
                                {
                                    values.Add(strExt);
                                }
                            }
                        }
                        memberTypes = memberTypes.Substring(memberTypes.IndexOf(" ") + 1);
                    }
                    memberTypes = memberTypes.Substring(memberTypes.IndexOf(":") + 1);
                    if(memberTypes != "t_extensibleList")
                    {
                        attributeValues(memberTypes, values);
                    }
                    break;
                case "xs:enumeration":
                    values.Add(node.Attributes["value"].Value);
                    break;
                default:
                    foreach(XmlNode n in node.ChildNodes)
                    {
                        attributeValues(n, values);
                    }
                    break;
            }
        }

        /// <summary>
        /// Recursively gets all the data about the node and adds it to the command XML document.
        /// </summary>
        /// <param name="schemaNode">Reference to the XSD node.</param>
        /// <param name="commandParentNode">Reference to XML node in command.</param>
        private void traverse(XmlNode schemaNode, XmlNode commandParentNode) 
        {
            XmlNode element = null;

            switch (schemaNode.Name) 
            {
                #region xs:element
                case "xs:element":
                    if ((schemaNode.Attributes["name"] != null && schemaNode.Attributes["type"] != null))
                    {
                        element = Helper.AddElement("element", commandParentNode);
                        foreach (XmlAttribute a in schemaNode.Attributes)
                        {
                            if (a.Name == "name")
                            {
                                Helper.AddAttribute("name", a.Value.Substring(a.Value.IndexOf(":") + 1), element);
                                Helper.AddAttribute("namespace", schemaNode.Attributes["type"].Value.Split(':')[0], element);
                            }
                            if (a.Name == "type")
                            {
                                Helper.AddAttribute("type", a.Value.Substring(a.Value.IndexOf(":") + 1), element);
                                Helper.AddAttribute("namespace", a.Value.Substring(0, a.Value.IndexOf(":")), element);
                                searchInSchemaFiles("xs:complexType", a.Value, element);
                            }
                        }

                    }

                    #region ref
                    if (schemaNode.Attributes["ref"] != null)
                    {
                        if(schemaNode.InnerXml.Contains("simpleContent"))
                        {
                            Helper.AddAttribute("default", schemaNode.Attributes["default"] == null ? "[empty]" : schemaNode.Attributes["default"].Value, commandParentNode);
                        }
                        if (schemaNode.ChildNodes.Count != 0) 
                        {
                            foreach(XmlNode n in schemaNode.ChildNodes)
                            {
                                traverse(n, commandParentNode);
                            }
                        }
                        else
                        {
                            // node.ChildNodes == 0
                            // avoid infinite recursion (e.g., optionConfig.setOptionChange.option.optionCurrentValues.complexValue)
                            if (schemaNode.Attributes["ref"].Value.Substring(schemaNode.Attributes["ref"].Value.IndexOf(":") + 1) != commandParentNode.Attributes["name"].Value &&
                                    commandParentNode.Attributes["name"].Value != commandParentNode.ParentNode.Attributes["name"].Value)
                            {
                                element = Helper.AddElement("element", commandParentNode);
                                foreach (XmlAttribute a in schemaNode.Attributes)
                                {
                                    if(a.Name == "ref")
                                    {
                                        Helper.AddAttribute("name", a.Value.Substring(a.Value.IndexOf(":") + 1), element);
                                        Helper.AddAttribute("namespace", a.Value.Substring(0, a.Value.IndexOf(":")),
                                            element);
                                        searchInSchemaFiles("xs:element", a.Value, element);
                                    }
                                    else
                                    {
                                        Helper.AddAttribute(a.Name, a.Value, element);
                                    }
                                }
                            }
                        }
                    }
                    #endregion
                    #region name
                    else if (schemaNode.Attributes["name"] != null && schemaNode.Attributes["type"] == null)
                    {
                        if (commandParentNode.Attributes["name"].Value != schemaNode.Attributes["name"].Value) 
                        {
                            element = Helper.AddElement("element", commandParentNode);
                            foreach (XmlAttribute a in schemaNode.Attributes) 
                            {
                                if(a.Name == "name")
                                {
                                    if(a.Value.IndexOf(":") > 0)
                                    {
                                        // namespace included
                                        Helper.AddAttribute("name", a.Value.Substring(a.Value.IndexOf(":") + 1), element);
                                        Helper.AddAttribute("namespace", a.Value.Substring(0, a.Value.IndexOf(":")),
                                            element);

                                    }
                                    else
                                    {
                                        // namespace not included
                                        Helper.AddAttribute("name", a.Value, element);
                                        Helper.AddAttribute("namespace", schemaList.GetPrefixFromSchema(a.OwnerDocument),
                                            element);
                                    }
                                }
                                else
                                {
                                    Helper.AddAttribute(a.Name, a.Value, element);
                                }
                            }
                            foreach(XmlNode n in schemaNode.ChildNodes)
                            {
                                traverse(n, element);
                            }
                        }
                        else 
                        {
                            foreach(XmlNode n in schemaNode.ChildNodes)
                            {
                                traverse(n, commandParentNode);
                            }
                        }
                    }
                    #endregion
                    break;
                #endregion
                #region xs:extension
                case "xs:extension":
                    if(schemaNode.Attributes["base"].Value.Substring(0, 3) == "xs:")
                    {
                        Helper.AddAttribute("type", schemaNode.Attributes["base"].Value, commandParentNode);
                    }
                    else if(schemaNode.Attributes["base"].Value != "g2s:c_baseCommand")
                    {
                        searchInSchemaFiles("xs:complexType", schemaNode.Attributes["base"].Value, commandParentNode);
                    }
                    foreach(XmlNode n in schemaNode.ChildNodes)
                    {
                        traverse(n, commandParentNode);
                    }
                    break;
                #endregion
                #region xs:attribute
                case "xs:attribute":
                    element = Helper.AddElement("attribute", commandParentNode);
                    foreach (XmlAttribute a in schemaNode.Attributes) 
                    {
                        if(a.Name == "type")
                        {
                            Helper.AddAttribute(a.Name, a.Value.Substring(a.Value.IndexOf(":") + 1), element);
                            if(a.Value.Substring(0, a.Value.IndexOf(":") + 1) == "xs:"
                               || a.Value.Substring(0, a.Value.IndexOf(":") + 1) == "g2s:")
                            {
                                Helper.AddAttribute("namespace", schemaList.ContainsSchema(a.OwnerDocument)
                                    ? schemaList.GetPrefixFromSchema(a.OwnerDocument)
                                    : IGTExtNameSpace[a.OwnerDocument], element);
                            }
                            else
                            {
                                Helper.AddAttribute("namespace",
                                    schemaNode.ParentNode.Attributes["base"] != null
                                        ? schemaNode.ParentNode.Attributes["base"].Value == "g2s:c_baseTransaction"
                                            ? a.Value.Substring(0, a.Value.IndexOf(":"))
                                            : element.ParentNode.Attributes["namespace"].Value
                                        : a.Value.Contains(":")
                                            ? a.Value.Substring(0, a.Value.IndexOf(":"))
                                            : element.ParentNode.Attributes["namespace"].Value, element);
                            }
                        }
                        else
                        {
                            Helper.AddAttribute(a.Name, a.Value, element);
                        }
                    }
                    if (element.Attributes["namespace"] == null)
                    {
                        if(schemaList.ContainsSchema(schemaNode.OwnerDocument))
                        {
                            Helper.AddAttribute("namespace", schemaList.GetPrefixFromSchema(schemaNode.OwnerDocument), element);
                        }
                        else if(IGTExtNameSpace.ContainsKey(schemaNode.OwnerDocument))
                        {
                            Helper.AddAttribute("namespace", IGTExtNameSpace[schemaNode.OwnerDocument], element);
                        }
                    }
                    if(schemaNode.ChildNodes.Count > 0)
                    {
                        addRestrictionsOnAttribute(schemaNode, element);
                    }
                    break;
                #endregion
                #region xs:attributeGroup
                case "xs:attributeGroup":
                    if(schemaNode.Attributes["ref"] != null)
                    {
                        searchInSchemaFiles("xs:attributeGroup", schemaNode.Attributes["ref"].Value, commandParentNode);
                    }
                    else
                    {
                        foreach(XmlNode n in schemaNode.ChildNodes)
                        {
                            traverse(n, commandParentNode);
                        }
                    }
                    break;
                #endregion
                #region xs:sequence
                case "xs:sequence":
                    if (schemaNode.Attributes.Count > 0) 
                    {
                        foreach(XmlAttribute a in schemaNode.Attributes)
                        {
                            Helper.AddAttribute("sequence_" + a.Name, a.Value, commandParentNode);
                        }
                    }
                    foreach(XmlNode n in schemaNode.ChildNodes)
                    {
                        traverse(n, commandParentNode);
                    }
                    break;
                #endregion
                #region xs:choice
                case "xs:choice":
                    if (schemaNode.Attributes.Count > 0) 
                    {
                        foreach(XmlAttribute a in schemaNode.Attributes)
                        {
                            Helper.AddAttribute("choice_" + a.Name, a.Value, commandParentNode);
                        }
                    }
                    foreach(XmlNode n in schemaNode.ChildNodes)
                    {
                        traverse(n, commandParentNode);
                    }
                    break;
                #endregion
                #region xs:restriction
                case "xs:restriction":
                    addRestrictionsOnAttribute(schemaNode, commandParentNode);
                    break;
                #endregion xs:restriction
                #region xs:other
                default:
                    foreach(XmlNode n in schemaNode.ChildNodes)
                    {
                        traverse(n, commandParentNode);
                    }
                    break;
                #endregion
            }
        }

        /// <summary>
        /// Looks for the XSD node in the class schema, includeGlobal schema,  includeConfig schema, and IGT extension(s) schema.
        /// If found, it calls traverse with the node and the parent node from command XML document.
        /// </summary>
        /// <param name="nodeName">XSD node name (e.g., xs:element).</param>
        /// <param name="nodeValue">Value of name attribute (e.g., g2s:c_packageTransferReq).</param>
        /// <param name="parent">Parent node in the command XML document.</param>
        private void searchInSchemaFiles(string nodeName, string nodeValue, XmlNode parent)
        {
            bool found = false;

            foreach (XmlNode n in classSchema.LastChild.ChildNodes)
            {
                if (n.Name == nodeName && n.Attributes["name"].Value == nodeValue.Substring(nodeValue.IndexOf(":") + 1))
                {
                    found = true;
                    traverse(n, parent);
                    break;
                }
            }
            if (!found)
            {
                // Scan global/generic schemas
                foreach (string addlSchemaName in addlSchemaFiles)
                {
                    XmlDocument schemaDoc = schemaList.GetSchemaFromClass(addlSchemaName);
                    foreach (XmlNode n in schemaDoc.LastChild.ChildNodes)
                    {
                        if (n.Name == nodeName && n.Attributes["name"].Value == nodeValue.Substring(nodeValue.IndexOf(":") + 1))
                        {
                            found = true;
                            traverse(n, parent);
                            break;
                        }
                    }
                }
            }
            // IGT extensions
            if (!found)
            {
                foreach (XmlDocument xsd in IGTExtNameSpace.Keys)
                {
                    foreach (XmlNode n in xsd.DocumentElement.ChildNodes)
                    {
                        if (n.Name == nodeName && nodeValue.Substring(0, nodeValue.IndexOf(":")) == IGTExtNameSpace[xsd] && n.Attributes["name"].Value == nodeValue.Substring(nodeValue.IndexOf(":") + 1))
                        {
                            traverse(n, parent);
                            break;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Recursively adds the attribute restrictions to the XML node in command.
        /// </summary>
        /// <param name="node">Reference to the XSD node.</param>
        /// <param name="parent">Reference to XML node in command.</param>
        private void addRestrictionsOnAttribute(XmlNode node, XmlNode parent) 
        {
            switch (node.Name) 
            {
                case "xs:restriction":
                    Helper.AddAttribute("type", node.Attributes["base"].Value.Substring(node.Attributes["base"].Value.IndexOf(":") + 1), parent);
                    break;
                case "xs:minInclusive":
                    Helper.AddAttribute("minIncl", node.Attributes["value"].Value, parent);
                    break;
                case "xs:maxInclusive":
                    Helper.AddAttribute("maxIncl", node.Attributes["value"].Value, parent);
                    break;
                case "xs:minLength":
                    Helper.AddAttribute("minLen", node.Attributes["value"].Value, parent);
                    break;
                case "xs:maxLength":
                    Helper.AddAttribute("maxLen", node.Attributes["value"].Value, parent);
                    break;
                case "xs:pattern":
                    Helper.AddAttribute("pattern", node.Attributes["value"].Value, parent);
                    break;
            }
            foreach(XmlNode n in node.ChildNodes)
            {
                addRestrictionsOnAttribute(n, parent);
            }
        }

        /// <summary>
        /// When data about a command is recursively extracted from the schema file(s) it places the child elements (if any)
        /// before the attributes of the element. This function places the element's attributes before the elements' child elements.
        /// </summary>
        /// <param name="node">Reference to XML node in command.</param>
        /// <param name="parent">Reference to XML parent node in command.</param>
        private void placeAttributesBeforeElements(XmlNode node, XmlNode parent)
        {
            XmlNode elem, attr;

            switch (node.NodeType)
            {
                case XmlNodeType.Document:
                    updatedCommand = new XmlDocument();
                    foreach(XmlNode n in node)
                    {
                        placeAttributesBeforeElements(n, parent);
                    }
                    break;
                case XmlNodeType.XmlDeclaration:
                    updatedCommand.InsertBefore(updatedCommand.CreateXmlDeclaration("1.0", "utf-8", null), updatedCommand.DocumentElement);
                    break;
                case XmlNodeType.Element:
                    if (node.Name == "element") 
                    {
                        // add the element and its attributes to the xml document
                        if(updatedCommand.ChildNodes.Count > 1)
                        {
                            elem = Helper.AddElement("element", parent);
                        }
                        else // so far only the xml declaration is in the updatedCommand
                        {
                            elem = updatedCommand.InsertAfter(updatedCommand.CreateElement("element"), updatedCommand.ChildNodes[0]);
                        }
                        foreach(XmlAttribute a in node.Attributes)
                        {
                            Helper.AddAttribute(a.Name, a.Value, elem);
                        }
                        // add the g2s command attributes
                        foreach(XmlNode n in node.ChildNodes.Cast<XmlNode>().Where(n => n.Name == "attribute"))
                        {
                            attr = Helper.AddElement("attribute", elem);
                            foreach(XmlAttribute a in n.Attributes)
                            {
                                Helper.AddAttribute(a.Name, a.Value, attr);
                            }
                        }
                        // add the g2s command elements
                        foreach(XmlNode n in node.ChildNodes.Cast<XmlNode>().Where(n => n.Name == "element"))
                        {
                            placeAttributesBeforeElements(n, elem);
                        }
                    }
                    break;
            }
        }
    }

    class Helper
    {
        /// <summary>
        /// Adds an element to the indicated parent node.
        /// </summary>
        /// <param name="tagName">Element name.</param>
        /// <param name="parent">Parent XML node.</param>
        /// <param name="xmlns">Namespace.</param>
        /// <returns>The XML node containing the added element.</returns>
        public static XmlNode AddNSElement(string tagName, XmlNode parent, string xmlns)
        {
            XmlNode node = parent.OwnerDocument.CreateElement(xmlns.Substring(0, xmlns.IndexOf("=")), tagName, xmlns.Substring(xmlns.IndexOf("=") + 1).Replace("\"", ""));
            parent.AppendChild(node);
            return node;
        }

        /// <summary>
        /// Adds an attribute to the indicated parent node.
        /// </summary>
        /// <param name="attributeName">Attribute name.</param>
        /// <param name="attributeValue">Attribute value.</param>
        /// <param name="parent">Parent XML node.</param>
        /// <param name="xmlns">Namespace.</param>
        /// <returns>The XML node containing the added attribute.</returns>
        public static void AddNSAttribute(string attributeName, string attributeValue, XmlNode parent, string xmlns)
        {
            XmlAttribute attribute;
            attribute = parent.OwnerDocument.CreateAttribute(xmlns.Substring(0, xmlns.IndexOf("=")), attributeName, xmlns.Substring(xmlns.IndexOf("=") + 1).Replace("\"", ""));
            attribute.Value = attributeValue;
            parent.Attributes.Append(attribute);
        }

        /// <summary>
        /// Adds an element to the indicated parent node.
        /// </summary>
        /// <param name="tagName">Element name.</param>
        /// <param name="parent">Parent XML node.</param>
        /// <param name="xmlns">Namespace.</param>
        /// <returns>The XML node containing the added element.</returns>
        public static XmlNode AddElement(string elementName, XmlNode parent)
        {
            XmlNode node = parent.OwnerDocument.CreateElement(elementName);
            parent.AppendChild(node);
            return node;
        }

        /// <summary>
        /// Adds an attribute to the indicated parent node.
        /// </summary>
        /// <param name="attributeName">Attribute name.</param>
        /// <param name="attributeValue">Attribute value.</param>
        /// <param name="parent">Parent XML node.</param>
        /// <returns>The XML node containing the added attribute.</returns>
        public static void AddAttribute(string attributeName, string attributeValue, XmlNode parent)
        {
            XmlAttribute attribute;
            attribute = parent.OwnerDocument.CreateAttribute(attributeName);
            attribute.Value = attributeValue;
            parent.Attributes.Append(attribute);
        }
    }
}