using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace optionConfig
{
    public partial class MainFormOptionConfig : Form
    {
        private string fullPath;
        private static XmlDocument G2S_allXML;
        XmlNodeList deviceClassXML; 
        
        private XmlNode setOptionFinalNode;
        XmlDocument setOptionChange = new XmlDocument();
        string[] deviceClass;
        bool isComplexValue;
        bool manualSetNode;

        private object cellOldValue;


        public MainFormOptionConfig()
        {
            InitializeComponent();

#if DEBUG
            G2S_allXML = OpenXMLDoc("G2S_eventHandler.xml");//("G2S_all_Jan2010.xml");
            deviceClassXML = G2S_allXML.GetElementsByTagName("g2s:deviceOptions");
#endif
        }


        public MainFormOptionConfig(XmlDocument optionList) 
        {
            InitializeComponent();
            G2S_allXML = new XmlDocument();
            G2S_allXML.LoadXml(optionList.InnerXml);
            deviceClassXML = G2S_allXML.GetElementsByTagName("g2s:deviceOptions");
        }


        public string cmd 
        {
            get { return setOptionChange.InnerXml.Replace("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", "").Replace(" xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"", ""); }
        }


        private void LoadTree()
        {
            int h = 0;
            XmlElement deviceBodyXML = G2S_allXML.LastChild["g2s:g2sBody"];
            textBoxHostId.Text = deviceBodyXML.Attributes["g2s:hostId"].Value;

            deviceClass = new string[deviceClassXML.Count];

            foreach (XmlNode deviceOptions in deviceClassXML)
            {
                TreeNode g2sDeviceOptions = new TreeNode(deviceOptions.Attributes["g2s:deviceClass"].Value.ToString());
                treeViewClasses.Nodes.Add(g2sDeviceOptions);
                deviceClass[h] = deviceOptions.Attributes["g2s:deviceId"].Value.ToString();

                h++;
                int i = 0;
                XmlNodeList optionGroupXML = deviceOptions.ChildNodes;
                foreach (XmlNode optionGroupId in optionGroupXML)
                {
                    TreeNode g2sOptionsGroupId = new TreeNode(optionGroupId.Attributes["g2s:optionGroupId"].Value.ToString());
                    treeViewClasses.Nodes[h - 1].Nodes.Add(g2sOptionsGroupId);
                    XmlNodeList optionItemXML = optionGroupId.ChildNodes;
                    i++;
                    int j = 0;
                    foreach (XmlNode optionId in optionItemXML)
                    {
                        TreeNode g2sOptionId = new TreeNode(optionId.Attributes["g2s:optionId"].Value.ToString());

                        treeViewClasses.Nodes[h - 1].Nodes[i - 1].Nodes.Add(g2sOptionId);
                        XmlNodeList optionParametersXML = optionId.ChildNodes;
                        XmlNodeList complexParametersXML = optionParametersXML[0].ChildNodes;
                        j++;
                        int k = 0;
                        foreach (XmlNode complexParameter in complexParametersXML)
                        {
                            // Repeat complexParameter for all optionCurrentValues
                            int numComplexParams = 1;
                            if (optionParametersXML.Count > 1)
                                numComplexParams = optionParametersXML[1].ChildNodes.Count > 0 ? optionParametersXML[1].ChildNodes.Count : 1;

                            for (int x = 0; x < numComplexParams; x++)
                            {
                                treeViewClasses.Nodes[h - 1].Nodes[i - 1].Nodes[j - 1].Nodes.Add(complexParameter.Attributes["g2s:paramId"].Value.ToString());
                                XmlNodeList parameterXML = complexParameter.ChildNodes;
                                k++;
                                int l = 0;
                                foreach (XmlNode parameter in parameterXML)
                                {
                                    if (parameter.Name != "#text" && !parameter.Name.ToLower().Contains("enum"))
                                    {
                                        treeViewClasses.Nodes[h - 1].Nodes[i - 1].Nodes[j - 1].Nodes[k - 1].Nodes.Add(parameter.Attributes["g2s:paramId"].Value.ToString());
                                    }
                                    if (parameter != null && parameter.Name.Contains("g2s:complexParameter"))
                                        foreach (XmlNode subParameter in parameter)
                                            treeViewClasses.Nodes[h - 1].Nodes[i - 1].Nodes[j - 1].Nodes[k - 1].Nodes[l].Nodes.Add(subParameter.Attributes["g2s:paramId"].Value.ToString());
                                    l++;
                                }
                            }
                        }
                    }
                }
            }
        }


        private void TreeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                treeViewClasses.SelectedNode = treeViewClasses.GetNodeAt(e.X, e.Y);
                if (treeViewClasses.SelectedNode != null)
                    treeMenu.Show(treeViewClasses, e.Location);
            }
        }


        private void TreeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            manualSetNode = false;
            fullPath = e.Node.FullPath;
            TreeNode tempTreeNode;
            XmlNodeList g2sAllOptionList = G2S_allXML.GetElementsByTagName("g2s:optionList");
            XmlNode g2sOptionParametersXmlNode = GetNodeFromTreeView(e.Node.FullPath, g2sAllOptionList, "g2s:optionParameters", GetDeviceId(e.Node)) != null ?
                GetNodeFromTreeView(e.Node.FullPath, g2sAllOptionList, "g2s:optionParameters", GetDeviceId(e.Node)) :
                GetNodeFromTreeView(e.Node.FullPath, g2sAllOptionList, "g2s:optionCurrentValues", GetDeviceId(e.Node));

            listViewOptionConfig.Items.Clear();
            listViewOptionConfig.Items.AddRange(PopulateList(g2sOptionParametersXmlNode));

            string[] path = fullPath.Split('\\');
            XmlNode g2sXmlTempNode = GetNodeFromTreeView(e.Node.FullPath, g2sAllOptionList, "g2s:optionCurrentValues", GetDeviceId(e.Node)) != null ?
                GetNodeFromTreeView(e.Node.FullPath, g2sAllOptionList, "g2s:optionCurrentValues", GetDeviceId(e.Node)):
                GetNodeFromTreeView(e.Node.FullPath, g2sAllOptionList, "g2s:optionDefaultValues", GetDeviceId(e.Node));

            // If both optionCurrentValues and optionDefaultValues are empty elements, grab info from optionParameters
            if (g2sXmlTempNode == null)
            {
                g2sXmlTempNode = GetNodeFromTreeView(e.Node.FullPath, g2sAllOptionList, "g2s:optionParameters", GetDeviceId(e.Node));
                string tempType = g2sXmlTempNode.Name.Replace("Parameter", "Value").Replace("g2s:","");
                string tempParamId = g2sXmlTempNode.Attributes["g2s:paramId"].Value;
                g2sXmlTempNode = setOptionChange.CreateNode(XmlNodeType.Element, "g2s", tempType, "http://www.gamingstandards.com/g2s/schemas/v1.0.3");
                g2sXmlTempNode.Attributes.Append(AddAnAttribute(setOptionChange, "paramId", tempParamId));
                manualSetNode = true;
            }

            if (g2sXmlTempNode.Name != "g2s:optionItem" && g2sXmlTempNode.Name != "g2s:deviceOptions" && g2sXmlTempNode.Name != "g2s:optionGroup")//(path.Length >= 3)
            {                
                if (((g2sXmlTempNode.HasChildNodes && g2sXmlTempNode.ChildNodes[0].HasChildNodes
                    && g2sXmlTempNode.ChildNodes[0].ChildNodes[0].Name != "g2s:complexParameter") || g2sXmlTempNode.Name.Contains("Value") && path.Length <= 5))
                {
                    if (manualSetNode)
                    {
                        isComplexValue = false;
                        tempTreeNode = e.Node.Parent;
                    }
                    else
                    {
                        isComplexValue = IsComplex(e.Node);
                        tempTreeNode = (!g2sXmlTempNode.Name.Contains("complexValue")) ||
                            (g2sXmlTempNode.Name.Contains("complexValue") && g2sXmlTempNode.ParentNode.Name.Contains("complexValue")) ? e.Node.Parent : e.Node;
                    }
                    dataGridViewParamIdToCurrentValues.Rows.Clear();
                    dataGridViewParamIdToCurrentValues.Rows.AddRange(PopulateValueDGVR(g2sAllOptionList, tempTreeNode, dataGridViewParamIdToCurrentValues));
                    buttonAddOption.Enabled = true;
                }
            }
        }


        private bool IsComplex(TreeNode e)
        {
            XmlNodeList g2sAllOptionList = G2S_allXML.GetElementsByTagName("g2s:optionList");
            XmlNode g2sXmlTempNode = GetNodeFromTreeView(e.FullPath, g2sAllOptionList, "g2s:optionCurrentValues", GetDeviceId(e))!=null?
                GetNodeFromTreeView(e.FullPath, g2sAllOptionList, "g2s:optionCurrentValues", GetDeviceId(e)):
                GetNodeFromTreeView(e.FullPath, g2sAllOptionList, "g2s:optionDefaultValues", GetDeviceId(e));
            if (g2sXmlTempNode.Name.ToLower().Contains("value") && g2sXmlTempNode.Name != "g2s:complexValue")
            {
                g2sXmlTempNode = GetNodeFromTreeView(e.Parent.FullPath, g2sAllOptionList, "g2s:optionCurrentValues", GetDeviceId(e.Parent)) != null?
                    GetNodeFromTreeView(e.Parent.FullPath, g2sAllOptionList, "g2s:optionCurrentValues", GetDeviceId(e.Parent)):
                    GetNodeFromTreeView(e.Parent.FullPath, g2sAllOptionList, "g2s:optionDefaultValues", GetDeviceId(e.Parent));
                return g2sXmlTempNode.Name != "g2s:optionItem";
            }
            return g2sXmlTempNode.Name != "g2s:optionItem";
        }


        private string GetDeviceId(TreeNode e)
        {
            switch (e.Level)
            {
                case 0: { return deviceClass[e.Index]; }
                case 1: { return deviceClass[e.Parent.Index]; }
                case 2: { return deviceClass[e.Parent.Parent.Index]; }
                case 3: { return deviceClass[e.Parent.Parent.Parent.Index]; }
                case 4: { return deviceClass[e.Parent.Parent.Parent.Parent.Index]; }
                case 5: { return deviceClass[e.Parent.Parent.Parent.Parent.Parent.Index]; }
            }
            return null;
        
        }


        private XmlNode GetNodeFromPath(XmlNode parentNode, string path, string nodeType, int position, string deviceId)
        {
            switch (position)
            {
                case 0:
                    return GetNodeByAttributeAndDeviceIdValue(parentNode.ChildNodes, "g2s:deviceClass", path, deviceId);
                case 1:
                    return GetNodeByAttributeValue(parentNode.ChildNodes, "g2s:optionGroupId", path, -1);
                case 2:
                    return GetNodeByAttributeValue(parentNode.ChildNodes, "g2s:optionId", path, -1);
                case 3:
                    {
                        foreach (XmlNode tempXmlNode in parentNode.ChildNodes)
                            if (tempXmlNode.Name == nodeType)
                            {
                                int index = 0;
                                if (treeViewClasses.SelectedNode.Level == 3)
                                {
                                    // get data for first occurrence for duplicate nodes in dataTable elements (i.e. eventHandler, noteAcceptor, progressive)
                                    if (nodeType == "g2s:optionParameters" && treeViewClasses.SelectedNode.Parent.FirstNode != null
                                        && treeViewClasses.SelectedNode.Name == treeViewClasses.SelectedNode.Parent.FirstNode.Name)
                                        index = treeViewClasses.SelectedNode.Parent.FirstNode.Index;
                                    // general case
                                    else
                                        index = treeViewClasses.SelectedNode.Index;
                                }
                                else
                                {
                                    // get data for first occurrence for duplicate nodes in dataTable elements (i.e. eventHandler, noteAcceptor, progressive)
                                    if (nodeType == "g2s:optionParameters" && treeViewClasses.SelectedNode.Parent.Parent.FirstNode != null
                                        && treeViewClasses.SelectedNode.Parent.Name == treeViewClasses.SelectedNode.Parent.Parent.FirstNode.Name)
                                        index = treeViewClasses.SelectedNode.Parent.Parent.FirstNode.Index;
                                    // general case
                                    else
                                        index = treeViewClasses.SelectedNode.Parent.Index;
                                }
                                return GetNodeByAttributeValue(tempXmlNode.ChildNodes, "g2s:paramId", path, index);
                            }
                        break;
                    }
                default:
                    {
                     if (parentNode!=null)
                        return GetNodeByAttributeValue(parentNode.ChildNodes, "g2s:paramId", path, -1);
                     
                     break;
                    }
            }
            return null;
        }


        public XmlNode GetNodeByAttributeAndDeviceIdValue(XmlNodeList optionGroupNodeList, string AttributesName, string attributeValue, string deviceId)
        {
            foreach (XmlNode tempNode in optionGroupNodeList)
            {
                if (tempNode.Attributes[AttributesName].Value == attributeValue && tempNode.Attributes["g2s:deviceId"].Value == deviceId)
                    return tempNode;
            }
            return null;
        }


        public XmlNode GetNodeByAttributeValue(XmlNodeList optionGroupNodeList, string AttributesName, string attributeValue, int parentIndex)
        {
            int i = 0;
            foreach (XmlNode tempNode in optionGroupNodeList)
            {
                if (tempNode.Attributes[AttributesName].Value == attributeValue && (parentIndex == -1 || parentIndex == i))
                    return tempNode;
                i ++;
            }
            return null;
        }


        private ListViewItem[] PopulateList(XmlNode tempNodeStorage)
        {
            int j = 0;
            ListViewItem[] lvi = null;
            lvi = new ListViewItem[tempNodeStorage.Attributes.Count];

            foreach (XmlAttribute tempAttribute in tempNodeStorage.Attributes)
             {
               lvi[j] = new ListViewItem(tempAttribute.Name);
               lvi[j].SubItems.Add(tempAttribute.Value);
               j++;
             }
            return lvi;
        }


        private DataGridViewRow[] PopulateValueDGVR(XmlNodeList g2sAllOptionList, TreeNode e, DataGridView tempDGV)
        {
            XmlNode g2sOptionCurrentValues;
            XmlNode g2sOptionDefaultValues;
            XmlNode g2sOptionParameters;
            List<DataGridViewRow> tempDGVR = new List<DataGridViewRow>();

            for (int i = 0; i < e.Nodes.Count; i++)
            {
                g2sOptionCurrentValues = GetNodeFromTreeView(e.FullPath + "\\" + e.Nodes[i].Text, g2sAllOptionList, "g2s:optionCurrentValues", GetDeviceId(e));
                g2sOptionDefaultValues = GetNodeFromTreeView(e.FullPath + "\\" + e.Nodes[i].Text, g2sAllOptionList, "g2s:optionDefaultValues", GetDeviceId(e));
                g2sOptionParameters = GetNodeFromTreeView(e.FullPath + "\\" + e.Nodes[i].Text, g2sAllOptionList, "g2s:optionParameters", GetDeviceId(e));

                DataGridViewRow tempDataGrid = new DataGridViewRow();                
                tempDataGrid.Height = 17;

                tempDataGrid.CreateCells(tempDGV);

                if (g2sOptionCurrentValues != null)
                {
                    tempDataGrid.Cells[0].Value = g2sOptionCurrentValues.Attributes["g2s:paramId"].Value;
                    tempDataGrid.Cells[1].Value = g2sOptionCurrentValues.Name.Replace("g2s:", "");
                    tempDataGrid.Cells[3].Value = g2sOptionCurrentValues.InnerText;
                }
                else
                {
                    tempDataGrid.Cells[0].Value = g2sOptionParameters.Attributes["g2s:paramId"].Value;
                    tempDataGrid.Cells[1].Value = g2sOptionParameters.Name.Replace("g2s:", "");
                    tempDataGrid.Cells[3].Value = g2sOptionParameters.InnerText;
                }

                if (g2sOptionDefaultValues != null) {
                    tempDataGrid.Cells[2].Value = g2sOptionDefaultValues.InnerText;
                }

                // Read only cells formatting
                for (int cellItr = 0; cellItr < 3; cellItr++) {
                    tempDataGrid.Cells[cellItr].ReadOnly = true;
                    tempDataGrid.Cells[cellItr].Style = new DataGridViewCellStyle {
                        ForeColor = Color.LightGray
                    };
                }


                tempDGVR.Add(tempDataGrid);
                XmlNode subXmlNode = g2sOptionCurrentValues != null ? g2sOptionCurrentValues : g2sOptionDefaultValues;
                if (subXmlNode != null && subXmlNode.Name.ToLower().Contains("complexvalue"))
                {
                    int j = 0;
                    tempDataGrid.Cells[2].Value = "->";
                    tempDataGrid.Cells[3].Value = "->";

                    foreach (XmlNode subNode in subXmlNode)
                    {
                        DataGridViewRow tempSubDataGrid = new DataGridViewRow();
                        tempSubDataGrid.Height = 17;
                        tempSubDataGrid.CreateCells(tempDGV);
                        tempSubDataGrid.Cells[0].Value = "->" + subNode.Attributes["g2s:paramId"].Value;
                        tempSubDataGrid.Cells[1].Value = subNode.Name.Replace("g2s:", "");
                        tempSubDataGrid.Cells[3].Value = subNode.InnerText;

                        if (g2sOptionDefaultValues != null && g2sOptionDefaultValues.ChildNodes[j] != null)
                            tempSubDataGrid.Cells[2].Value = g2sOptionDefaultValues.ChildNodes[j].ChildNodes[0].InnerText;
                        j++;
                        tempDGVR.Add(tempSubDataGrid);
                    }
                }
            }
            return tempDGVR.ToArray();
        }


        private XmlNode GetNodeFromTreeView(string fullPath, XmlNodeList deviceClassXML, string optionType, string deviceId)
        {
            string[] paths = fullPath.Split('\\');

            ListView lv = new ListView();
            XmlNode tempNodeStorage = deviceClassXML[0];

            for (int i = 0; i <= paths.Length - 1; i++)
            {
                tempNodeStorage = GetNodeFromPath(tempNodeStorage, paths[i], optionType, i, deviceId);
            }

            return tempNodeStorage;
        }


        private void CreateList(DataGridView tempDGV)
        {
            string[] paths = fullPath.Split('\\');
            
            if (paths.Length >= 3)
            {
                string paramId = (isComplexValue || manualSetNode) ? paths[3] : string.Empty;
                XmlNode tempXmlNode = FindOptionXMLNode();

                if (isComplexValue || manualSetNode)
                {
                    tempXmlNode.LastChild.AppendChild(AddANode(setOptionChange, "complexValue"));
                    tempXmlNode.LastChild.LastChild.Attributes.Append(AddAnAttribute(setOptionChange, "paramId", paramId));
                }

                SetListXML(tempXmlNode.LastChild,tempDGV);

                AddToSetOptionFinalNode(tempXmlNode);
            }
        }


        private XmlNode FindOptionXMLNode()
        {
            XmlNode tempXmlNode = null;
            XmlNodeList tempList;
            string[] paths = fullPath.Split('\\');

            if (paths.Length >= 3)
            {
                string deviceClass = paths[0];
                string deviceId = GetDeviceId(treeViewClasses.SelectedNode);
                string optionGroupId = paths[1];
                string optionId = paths[2];
                string paramId = (isComplexValue || manualSetNode) ? paths[3] : string.Empty;

                // Check if option element already exists
                tempList = setOptionChange.GetElementsByTagName("g2s:option");
                foreach (XmlNode node in tempList)
                {
                    if (node.Attributes.Count > 0
                        && node.Attributes["g2s:deviceClass"].Value == deviceClass
                        && node.Attributes["g2s:deviceId"].Value == deviceId
                        && node.Attributes["g2s:optionGroupId"].Value == optionGroupId
                        && node.Attributes["g2s:optionId"].Value == optionId)
                        tempXmlNode = node;
                }

                // If not, create option element
                if (tempXmlNode == null)
                {
                    tempXmlNode = setOptionChange.CreateNode(XmlNodeType.Element, "g2s", "option", "http://www.gamingstandards.com/g2s/schemas/v1.0.3");

                    tempXmlNode.Attributes.Append(AddAnAttribute(setOptionChange, "deviceClass", deviceClass));
                    tempXmlNode.Attributes.Append(AddAnAttribute(setOptionChange, "deviceId", deviceId));
                    tempXmlNode.Attributes.Append(AddAnAttribute(setOptionChange, "optionGroupId", optionGroupId));
                    tempXmlNode.Attributes.Append(AddAnAttribute(setOptionChange, "optionId", optionId));
                }

                // add current values element if necessary
                if (!tempXmlNode.HasChildNodes)
                    tempXmlNode.AppendChild(AddANode(setOptionChange, "optionCurrentValues"));
            }

                return tempXmlNode;
        }


        private void SetListXML(XmlNode tempXmlNode, DataGridView tempDGV)
        { 
            XmlNode xmln;
            string dataType = string.Empty;
            XmlAttribute tempXmlAttribute;

            try
            {
                for (int i = 0; i < tempDGV.Rows.Count; i++)
                {
                    if (tempDGV.Rows[i].Cells[0].Value != null)
                    {
                        dataType = tempDGV.Rows[i].Cells[1].Value.ToString().Contains("Parameter") ? tempDGV.Rows[i].Cells[1].Value.ToString().Replace("Parameter", "Value") : tempDGV.Rows[i].Cells[1].Value.ToString();
                        if (dataType == "complexValue")
                        {
                            if (tempDGV.Rows.Count > i + 2)
                            {
                                tempXmlNode.LastChild.AppendChild(AddANode(setOptionChange, "complexValue"));
                                tempXmlNode.LastChild.LastChild.Attributes.Append(AddAnAttribute(setOptionChange, "paramId", tempDGV.Rows[i].Cells[0].Value.ToString()));
                                do
                                {
                                    i++;
                                    if (tempDGV.Rows[i].Cells[1].Value != null)
                                    {
                                        string subDataType = tempDGV.Rows[i].Cells[1].Value.ToString().Contains("Parameter") ? tempDGV.Rows[i].Cells[1].Value.ToString().Replace("Parameter", "Value") : tempDGV.Rows[i].Cells[1].Value.ToString();
                                        xmln = tempXmlNode.LastChild.LastChild.AppendChild(setOptionChange.CreateNode(XmlNodeType.Element, "g2s", subDataType, "http://www.gamingstandards.com/g2s/schemas/v1.0.3"));
                                        tempXmlAttribute = xmln.OwnerDocument.CreateAttribute("g2s", "paramId", "http://www.gamingstandards.com/g2s/schemas/v1.0.3");
                                        tempXmlAttribute.Value = tempDGV.Rows[i].Cells[0].Value.ToString().Replace("->", string.Empty); ;
                                        xmln.Attributes.Append(tempXmlAttribute);
                                        xmln.InnerXml = tempDGV.Rows[i].Cells[3].Value == null ? string.Empty : System.Security.SecurityElement.Escape(tempDGV.Rows[i].Cells[3].Value.ToString());
                                        tempXmlNode.LastChild.LastChild.AppendChild(xmln);
                                    }
                                    if (tempDGV.Rows.Count <= i + 1)
                                        return;
                                } while (tempDGV.Rows[i + 1].Cells[0].Value.ToString().StartsWith("->"));
                                i++;
                                dataType = tempDGV.Rows[i].Cells[1].Value.ToString().Contains("Parameter")
                                    ? tempDGV.Rows[i].Cells[1].Value.ToString().Replace("Parameter", "Value")
                                    : tempDGV.Rows[i].Cells[1].Value.ToString();
                            }
                        }

                        if (isComplexValue || manualSetNode)
                        {
                            xmln = tempXmlNode.LastChild.AppendChild(setOptionChange.CreateNode(XmlNodeType.Element, "g2s", dataType, "http://www.gamingstandards.com/g2s/schemas/v1.0.3"));
                            tempXmlAttribute = xmln.OwnerDocument.CreateAttribute("g2s", "paramId", "http://www.gamingstandards.com/g2s/schemas/v1.0.3");
                            tempXmlAttribute.Value = tempDGV.Rows[i].Cells[0].Value.ToString();
                            xmln.Attributes.Append(tempXmlAttribute);
                            xmln.InnerXml = tempDGV.Rows[i].Cells[3].Value == null ? string.Empty : System.Security.SecurityElement.Escape(tempDGV.Rows[i].Cells[3].Value.ToString());
                            tempXmlNode.LastChild.AppendChild(xmln);
                        }
                        else
                        {
                            xmln = tempXmlNode.AppendChild(setOptionChange.CreateNode(XmlNodeType.Element, "g2s", dataType, "http://www.gamingstandards.com/g2s/schemas/v1.0.3"));
                            tempXmlAttribute = xmln.OwnerDocument.CreateAttribute("g2s", "paramId", "http://www.gamingstandards.com/g2s/schemas/v1.0.3");
                            tempXmlAttribute.Value = tempDGV.Rows[i].Cells[0].Value.ToString();
                            xmln.Attributes.Append(tempXmlAttribute);
                            xmln.InnerXml = tempDGV.Rows[i].Cells[3].Value == null ? string.Empty : System.Security.SecurityElement.Escape(tempDGV.Rows[i].Cells[3].Value.ToString());
                            tempXmlNode.AppendChild(xmln);
                        }
                    }
                }
            }
            catch (Exception) {}
        }
        

        private void AddToSetOptionFinalNode(XmlNode tempXmlNodeArg)
        {
            XmlNodeList tempXmlNodeList = setOptionFinalNode.ChildNodes[0].ChildNodes;

            if (tempXmlNodeList.Count == 0)
            {
                setOptionFinalNode.ChildNodes[0].AppendChild(tempXmlNodeArg);
            }
            else
            {
                if (!HasOptionNode(tempXmlNodeArg, tempXmlNodeList))
                {
                    setOptionFinalNode.ChildNodes[0].AppendChild(tempXmlNodeArg);
                }
                else
                {
                    // Hiding for necessary duplicate dataTable options
                    //setOptionFinalNode.ChildNodes[0].RemoveChild(GetDuplicateNode(tempXmlNodeArg, tempXmlNodeList));
                    setOptionFinalNode.ChildNodes[0].AppendChild(tempXmlNodeArg);
                    
                }
            }
            
        }


        private XmlNode GetDuplicateNode(XmlNode tempXmlNodeArg, XmlNodeList tempXmlNodeList)
        {
            foreach (XmlNode tempXmlNode in tempXmlNodeList)
            {
                if (tempXmlNodeArg.Attributes["g2s:optionId"].Value == tempXmlNode.Attributes["g2s:optionId"].Value)
                    return tempXmlNode;
            }
            return null;
        }


        private bool HasOptionNode(XmlNode tempXmlNodeArg, XmlNodeList tempXmlNodeList)
        {
            foreach (XmlNode tempXmlNode in tempXmlNodeList)
                if (tempXmlNodeArg.Attributes["g2s:optionId"].Value == tempXmlNode.Attributes["g2s:optionId"].Value)
                    return true;
            return false;
        }


        private XmlAttribute AddAnAttribute(XmlDocument tempXmlDoc, string attributeName, string attributeValue)
        { 
           XmlAttribute tempXmlAttribute;
           tempXmlAttribute = tempXmlDoc.CreateAttribute("g2s",attributeName, "http://www.gamingstandards.com/g2s/schemas/v1.0.3");
           tempXmlAttribute.Value = attributeValue;
           return tempXmlAttribute;        
        }


        private XmlNode AddANode(XmlDocument tempXmlDoc, string nodeName)
        {
            return tempXmlDoc.CreateNode(XmlNodeType.Element,"g2s", nodeName, "http://www.gamingstandards.com/g2s/schemas/v1.0.3");
        }


        private void MainForm_Load(object sender, EventArgs e)
        {
            dateTimePickerTimeOutDate.Value = DateTime.Now;
            dateTimePickerStartDateTime.Value = DateTime.Now;
            dateTimePickerEndDateTime.Value = DateTime.Now;
               
            LoadTree();
            setOptionFinalNode = setOptionChange.CreateXmlDeclaration("1.0", "UTF-8", null);
            setOptionChange.AppendChild(setOptionFinalNode);
            setOptionFinalNode = setOptionChange.CreateElement("g2s", "optionConfig", "http://www.gamingstandards.com/g2s/schemas/v1.0.3");
            setOptionFinalNode.AppendChild(setOptionChange.CreateNode(XmlNodeType.Element, "g2s", "setOptionChange", "http://www.gamingstandards.com/g2s/schemas/v1.0.3"));

            setOptionChange.AppendChild(setOptionFinalNode);
            //setOptionFinalNode = AddANode(setOptionChange, "setOptionChange");
        }


        public void LoadRootAttributes()
        {
            setOptionFinalNode.ChildNodes[0].Attributes.Append(AddAnAttribute(setOptionChange, "configurationId", textBoxConfId.Text));
            if(checkBoxApplyCondition.Checked)
                setOptionFinalNode.ChildNodes[0].Attributes.Append(AddAnAttribute(setOptionChange, "applyCondition", comboBoxApplyCond.Text));
            if (checkBoxDisableCondition.Checked)
                setOptionFinalNode.ChildNodes[0].Attributes.Append(AddAnAttribute(setOptionChange, "disableCondition", comboBoxDisCond.Text));
            if (checkBoxRestartAfter.Checked)
                setOptionFinalNode.ChildNodes[0].Attributes.Append(AddAnAttribute(setOptionChange, "restartAfter", comboBoxRestAft.Text));
            if (checkBoxStartDateTime.Checked)
                setOptionFinalNode.ChildNodes[0].Attributes.Append(AddAnAttribute(setOptionChange, "startDateTime", dateTimePickerStartDateTime.Value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffK")));
            if (checkBoxEndDateTime.Checked)
                setOptionFinalNode.ChildNodes[0].Attributes.Append(AddAnAttribute(setOptionChange, "endDateTime", dateTimePickerEndDateTime.Value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffK")));
            
            AddAuthorizeList();
        }


        public void AddAuthorizeList()
        {
            if (checkBoxHostId.Checked)
            {
                setOptionFinalNode.ChildNodes[0].AppendChild(AddANode(setOptionChange, "authorizeList"));
                setOptionFinalNode.ChildNodes[0].LastChild.AppendChild(AddANode(setOptionChange, "authorizeItem"));
                setOptionFinalNode.ChildNodes[0].LastChild.ChildNodes[0].Attributes.Append(AddAnAttribute(setOptionChange, "hostId", textBoxHostId.Text));
                if (checkBoxTimeoutAction.Checked)
                    setOptionFinalNode.ChildNodes[0].LastChild.ChildNodes[0].Attributes.Append(AddAnAttribute(setOptionChange, "timeoutAction", comboBoxTimeoutAction.Text));
                if (checkBoxTimeoutDate.Checked)
                    setOptionFinalNode.ChildNodes[0].LastChild.ChildNodes[0].Attributes.Append(AddAnAttribute(setOptionChange, "timeoutDate", dateTimePickerTimeOutDate.Value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffK")));               
            }        
        }


        public static XmlDocument OpenXMLDoc(string filename)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(filename);
            return xmlDoc;
        }


        private void ButtonGenerateXML_Click(object sender, EventArgs e)
        {
            if (setOptionFinalNode.HasChildNodes)
                LoadRootAttributes();
        }


        private void ButtonAddOption_Click(object sender, EventArgs e)
        {
            //CreateSetOptionListXML(dataGridViewParamIdToCurrentValues);
            CreateList(dataGridViewParamIdToCurrentValues);
            
            // Update XML current values
            XmlNodeList g2sAllOptionList = G2S_allXML.GetElementsByTagName("g2s:optionList");
            XmlNode g2sXmlTempNode = GetNodeFromTreeView(treeViewClasses.SelectedNode.FullPath, g2sAllOptionList, "g2s:optionCurrentValues", GetDeviceId(treeViewClasses.SelectedNode));
            if (g2sXmlTempNode != null)
            {
                XmlNode originalNode = g2sXmlTempNode;
                while (g2sXmlTempNode.Name != "g2s:complexValue" && g2sXmlTempNode.Name != "g2s:optionCurrentValues" && g2sXmlTempNode.ParentNode != null)
                    g2sXmlTempNode = g2sXmlTempNode.ParentNode;
                if (g2sXmlTempNode.Name != "g2s:complexValue" && g2sXmlTempNode.Name != "g2s:optionCurrentValues")
                    g2sXmlTempNode = originalNode;
                for (int i = 0; i < dataGridViewParamIdToCurrentValues.Rows.Count; i++)
                {
                    if (dataGridViewParamIdToCurrentValues.Rows[i].Cells[0].Value != null)
                    {
                        // send xml, paramId value, and new current value
                        UpdateCurrentValue(g2sXmlTempNode,
                            dataGridViewParamIdToCurrentValues.Rows[i].Cells[0].Value.ToString(),
                            dataGridViewParamIdToCurrentValues.Rows[i].Cells[3].Value == null ? "" : dataGridViewParamIdToCurrentValues.Rows[i].Cells[3].Value.ToString()
                            );
                    }
                }
            }

            // un-bold datagrid cell text for changed values to indicate values have been committed.
            for (int i = 0; i < dataGridViewParamIdToCurrentValues.Rows.Count; i++) {
                if (dataGridViewParamIdToCurrentValues[3, i] != null) {
                    dataGridViewParamIdToCurrentValues[3, i].Style.Font =
                        new Font(dataGridViewParamIdToCurrentValues.Font, FontStyle.Regular);
                }
                
            }

            // bold treeviewclasses selected node
            treeViewClasses.SelectedNode.NodeFont = new Font(treeViewClasses.Font, FontStyle.Bold);

            buttonGenerateXML.Enabled = true;
        }
        

        private void UpdateCurrentValue(XmlNode tempXmlNode, string parameter, string value)
        {
            // If the current node paramId equals the desired parameter, update the xml node innertext
            if (tempXmlNode.Attributes["g2s:paramId"] != null)
                if (tempXmlNode.Attributes["g2s:paramId"].Value == parameter)
                {
                    tempXmlNode.InnerText = value;
                    return;
                }

            // Recursively check children and siblings for the desired node
            if (tempXmlNode.HasChildNodes && tempXmlNode.FirstChild.NodeType == XmlNodeType.Element)
                UpdateCurrentValue(tempXmlNode.FirstChild, parameter, value);
            else if (tempXmlNode.NextSibling != null && tempXmlNode.NextSibling.NodeType == XmlNodeType.Element)
                UpdateCurrentValue(tempXmlNode.NextSibling, parameter, value);

            return;
        }


        private void DuplicateNodeMenu_Click(object sender, EventArgs e)
        {
            TreeNode newNode = (TreeNode)treeViewClasses.SelectedNode.Clone();

            XmlNodeList g2sAllOptionList = G2S_allXML.GetElementsByTagName("g2s:optionList");
            XmlNode g2sXmlTempNode = GetNodeFromTreeView(treeViewClasses.SelectedNode.FullPath, g2sAllOptionList, "g2s:optionCurrentValues", GetDeviceId(treeViewClasses.SelectedNode)) != null
                ? GetNodeFromTreeView(treeViewClasses.SelectedNode.FullPath, g2sAllOptionList, "g2s:optionCurrentValues", GetDeviceId(treeViewClasses.SelectedNode))
                : GetNodeFromTreeView(treeViewClasses.SelectedNode.FullPath, g2sAllOptionList, "g2s:optionDefaultValues", GetDeviceId(treeViewClasses.SelectedNode));
            if (g2sXmlTempNode != null)
            {
                treeViewClasses.SelectedNode.Parent.Nodes.Insert(treeViewClasses.SelectedNode.Index + 1, newNode);
                g2sXmlTempNode.ParentNode.InsertAfter(g2sXmlTempNode.Clone(), g2sXmlTempNode);
            }
            else
                MessageBox.Show("Cannot duplicate an empty optionConfig element.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void SendEmptyMenu_Click(object sender, EventArgs e)
        {
            AddToSetOptionFinalNode(FindOptionXMLNode());
            buttonGenerateXML.Enabled = true;
        }

        private void TreeMenu_Opening(object sender, CancelEventArgs e)
        {
            duplicateNodeMenu.Enabled = (treeViewClasses.SelectedNode.Level > 0) ? true : false;
            sendEmptyMenu.Enabled = (treeViewClasses.SelectedNode.Level >= 3) ? true : false;
        }


        private void EnableAuthorizeListField(bool tempBool)
        {
            textBoxHostId.Enabled = tempBool;
            checkBoxTimeoutAction.Enabled = tempBool;
            checkBoxTimeoutDate.Enabled = tempBool;
            dateTimePickerTimeOutDate.Enabled = tempBool;
            comboBoxTimeoutAction.Enabled = tempBool;
        }

         
        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            switch (((CheckBox)sender).Name)
            {
                case "checkBoxApplyCondition":
                    {
                        comboBoxApplyCond.Enabled = ((CheckBox)sender).Checked;
                        break;
                    }
                case "checkBoxDisableCondition":
                    {
                        comboBoxDisCond.Enabled = ((CheckBox)sender).Checked;
                       break;
                    }
                case"checkBoxDateTime":
                    {
                        dateTimePickerStartDateTime.Enabled = ((CheckBox)sender).Checked;
                        break;
                    }
                case "checkBoxTimeoutDate":
                    {
                        dateTimePickerTimeOutDate.Enabled = ((CheckBox)sender).Checked;
                        break;
                    }
                case "checkBoxTimeoutAction":    
                    {
                        comboBoxTimeoutAction.Enabled = ((CheckBox)sender).Checked;
                        break;
                    }
                case "checkBoxHostId":
                    {
                        EnableAuthorizeListField(((CheckBox)sender).Checked);
                        break;
                    }
                case "checkBoxStartDateTime":
                    {
                        dateTimePickerStartDateTime.Enabled = ((CheckBox)sender).Checked;
                        break;
                    }
                case "checkBoxEndDateTime":
                    {
                        dateTimePickerEndDateTime.Enabled = ((CheckBox)sender).Checked;
                        break;
                    }
                case "checkBoxRestartAfter":
                    {
                        comboBoxRestAft.Enabled = ((CheckBox)sender).Checked;
                        break;
                    }
            }
        }

        /// <summary>
        /// If the cell value differs from the original value after editting, Bold the text in the cell to indicate the value has been changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dataGridViewParamIdToCurrentValues_CellEndEdit(object sender, DataGridViewCellEventArgs e) {
            dataGridViewParamIdToCurrentValues.CurrentCell.Style.Font = new Font(dataGridViewParamIdToCurrentValues.Font, FontStyle.Bold);
        }
    }
}