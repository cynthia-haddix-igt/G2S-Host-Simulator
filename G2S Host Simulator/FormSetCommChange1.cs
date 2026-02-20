using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace G2S_Host_Simulator
{
    public partial class FormSetCommChange1 : Form
    {
        #region Public Fields

        /// <summary>
        /// Gets the data from the form and puts in a string to be return.
        /// e.g., 
        /// <![CDATA[
        /// <g2s:commConfig >
        ///     <g2s:setCommChange g2s:disableCondition="G2S_none" g2s:endDateTime="2008-09-30T16:29:07">
        ///         <g2s:setHostItem g2s:hostIndex="21" g2s:hostId="21" g2s:hostLocation="http://10.21.163.185:21777" g2s:hostRegistered="True" g2s:useDefaultConfig="False" 
        ///                 g2s:requiredForPlay="False" g2s:timeToLive="30000" g2s:noResponseTimer="300000" g2s:allowMulticast="False" g2s:canModLocal="True" 
        ///                 g2s:displayCommFault="False" g2s:canModRemote="True">
        ///             <g2s:ownedDevice g2s:deviceClass="G2S_bonus" g2s:deviceId="1" g2s:deviceActive="true" />
        ///             <g2s:configDevice g2s:deviceClass="G2S_bonus" g2s:deviceId="2" g2s:deviceActive="true" />
        ///             <g2s:ownedDevice g2s:deviceClass="G2S_cabinet" g2s:deviceId="1" g2s:deviceActive="true" />
        ///         </g2s:setHostItem>
        ///         <g2s:authorizeList>
        ///             <g2s:authorizeItem g2s:hostId="1" g2s:timeoutAction="G2S_abort" />
        ///         </g2s:authorizeList>
        ///     </g2s:setCommChange>
        /// </g2s:commConfig>
        /// ]]>
        /// </summary>
        public string Cmd
        {
            get { return GetCmdValue(); }
        }

        #endregion Public Fields

        #region Private Fields

        /// <summary>
        /// XML message containing the commConfig.commHostList command.
        /// </summary>
        private readonly XmlDocument commHostList;

        /// <summary>
        /// Dictionary of host indexes.
        /// </summary>
        private readonly Dictionary<string, string> dicHostIndex;

        /// <summary>
        /// Array of the names of host owned devices.
        /// </summary>
        private readonly string[] hostDevices;

        /// <summary>
        /// Array of device permissions.
        /// </summary>
        private readonly string[] hostElements = {"ownedDevice", "configDevice", "guestDevice"};

        /// <summary>
        /// Date time format.
        /// </summary>
        private string dateTimeFormat = "yyyy-MM-dd'T'HH:mm:ssZ";
        
        /// <summary>
        /// Host Id.
        /// </summary>
        private string hostId;

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Initializes the form. Copies the references to the XML messages containing the communications.descriptorList and
        /// commConfig.commHostList commands and stores them in descriptorList and commHostList, respectively.
        /// It sets the widths of the columns to be slightly larger than the column headers' text.
        /// </summary>
        /// <param name="commHostList">XML message containing the commConfig.commHostList command.</param>
        public FormSetCommChange1(XmlDocument commHostList)
        {
            InitializeComponent();

            // Get the list of host-owned devices.
            hostDevices = ProtocolObjects.ProtocolImplemented.Instance.GetHostOwnedDevices(true);

            this.commHostList = commHostList;
            dicHostIndex = new Dictionary<string, string>();

            Graphics grfx = CreateGraphics();
            foreach(DataGridViewColumn col in dataGridViewSetHostItem.Columns)
            {
                col.Width = (int) grfx.MeasureString(col.HeaderText, dataGridViewSetHostItem.ColumnHeadersDefaultCellStyle.Font).Width + 10;
            }
            grfx.Dispose();

            DataGridViewRow row;
            foreach(XmlNode host in commHostList.GetElementsByTagName("g2s:commHostItem"))
            {
                dicHostIndex.Add(host.Attributes["g2s:hostIndex"].Value, host.Attributes["g2s:hostId"].Value);

                #region update all columns in setHostItem to reflect this host's attributes

                row = new DataGridViewRow {Height = 18};
                row.CreateCells(dataGridViewSetHostItem);
                row.Cells[0].Value = host.Attributes["g2s:hostIndex"].Value;
                row.Cells[0].ToolTipText = "The attribute will not be included in the command when its value is left blank.";
                row.Cells[1].Value = host.Attributes["g2s:hostId"].Value;
                row.Cells[1].ToolTipText = "The attribute will not be included in the command when its value is left blank.";
                row.Cells[2].Value = host.Attributes["g2s:hostLocation"].Value;
                row.Cells[2].ToolTipText = "The attribute will not be included in the command when its value is left blank.";
                // column 3
                row.Cells[3].Value = host.Attributes["g2s:hostRegistered"] == null
                    ? (object)"Indeterminate"
                    : Convert.ToBoolean(host.Attributes["g2s:hostRegistered"].Value);
                row.Cells[3].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";
                // column 4
                row.Cells[4].Value = host.Attributes["g2s:useDefaultConfig"] == null
                    ? (object)"Indeterminate"
                    : Convert.ToBoolean(host.Attributes["g2s:useDefaultConfig"].Value);
                row.Cells[4].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";
                // column 5
                row.Cells[5].Value = host.Attributes["g2s:requiredForPlay"] == null
                    ? (object)"Indeterminate"
                    : Convert.ToBoolean(host.Attributes["g2s:requiredForPlay"].Value);
                row.Cells[5].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";
                // column 6
                row.Cells[6].Value = (host.Attributes["g2s:timeToLive"] == null)
                    ? "30000"
                    : host.Attributes["g2s:timeToLive"].Value;
                row.Cells[6].ToolTipText = "The attribute will not be included in the command when its value is left blank.";
                row.Cells[7].Value = host.Attributes["g2s:noResponseTimer"] == null 
                    ? "300000" 
                    : host.Attributes["g2s:noResponseTimer"].Value;
                row.Cells[7].ToolTipText = "The attribute will not be included in the command when its value is left blank.";
                // column 8
                row.Cells[8].Value = host.Attributes["g2s:allowMulticast"] == null
                    ? (object)"Indeterminate"
                    : Convert.ToBoolean(host.Attributes["g2s:allowMulticast"].Value);
                row.Cells[8].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";
                // column 9 JIRA PFP-109: default to indeterminate
                row.Cells[9].Value = (object)"Indeterminate";
                    //host.Attributes["g2s:canModLocal"] == null
                    //? (object)"Indeterminate"
                    //: Convert.ToBoolean(host.Attributes["g2s:canModLocal"].Value);
                row.Cells[9].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";
                // column 10
                row.Cells[10].Value = host.Attributes["g2s:displayCommFault"] == null
                    ? (object)"Indeterminate"
                    : Convert.ToBoolean(host.Attributes["g2s:displayCommFault"].Value);
                row.Cells[10].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";
                // column 11 JIRA PFP-109: default to indeterminate
                row.Cells[11].Value = (object)"Indeterminate";
                    //host.Attributes["g2s:canModRemote"] == null 
                    //? (object)"Indeterminate" 
                    //: Convert.ToBoolean(host.Attributes["g2s:canModRemote"].Value);
                row.Cells[11].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";

                #endregion

                #region create a new dictionary, update it to reflect the data in commHostList, and add it as a tag to the row

                Dictionary<string, Dictionary<string, Dictionary<string, bool>>> tag = InitializeDictionary();
                foreach(XmlNode device in host.ChildNodes)
                    if(tag.ContainsKey(device.Attributes["g2s:deviceClass"].Value))
                    {
                        if(tag[device.Attributes["g2s:deviceClass"].Value].ContainsKey(device.Attributes["g2s:deviceId"].Value))
                        {
                            if(
                                tag[device.Attributes["g2s:deviceClass"].Value][device.Attributes["g2s:deviceId"].Value]
                                    .ContainsKey(device.Name.Replace("g2s:", "")))
                            {
                                tag[device.Attributes["g2s:deviceClass"].Value][device.Attributes["g2s:deviceId"].Value][device.Name.Replace("g2s:", "")] = true;
                            }
                            if(
                                tag[device.Attributes["g2s:deviceClass"].Value][device.Attributes["g2s:deviceId"].Value]
                                    .ContainsKey("deviceActive"))
                            {
                                tag[device.Attributes["g2s:deviceClass"].Value][device.Attributes["g2s:deviceId"].Value]["deviceActive"] 
                                    = Convert.ToBoolean(device.Attributes["g2s:deviceActive"].Value);
                            }
                        }
                        else
                        {
                            MessageBox.Show(
                                String.Format("The commHostList does not contain an ownedDevice element for deviceClass=\"{0}\" " +
                                              "deviceId=\"{1}\", so it will not be included in the device list for any host.",
                                              device.Attributes["g2s:deviceClass"].Value, 
                                              device.Attributes["g2s:deviceId"].Value),
                                "Missing Device Owner",
                                MessageBoxButtons.OK, 
                                MessageBoxIcon.Error);
                        }
                    }
                row.Tag = tag;

                #endregion

                dataGridViewSetHostItem.Rows.Add(row);
            }
            dataGridViewSetHostItem.Sort(dataGridViewSetHostItem.Columns[0], ListSortDirection.Ascending);

            #region initialize setCommChange

            row = new DataGridViewRow {Height = 20};
            row.CreateCells(dataGridViewSetCommChange);
            foreach(DataGridViewCell attr in row.Cells)
            {
                attr.ToolTipText = "The attribute will not be included in the command when its value is left blank.";
            }
            dataGridViewSetCommChange.Rows.Add(row);

            #endregion
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Get the XML command string value for the Cmd property.
        /// </summary>
        /// <returns>XML command for commConfig.setCommChange.</returns>
        private string GetCmdValue()
        {
            string hostIndex = "";
            var xcmd = new XmlDocument();
            XmlNode node = xcmd.CreateXmlDeclaration("1.0", "UTF-8", null);
            xcmd.AppendChild(node);
            XmlNode commConfig = xcmd.CreateElement("g2s", "commConfig", "http://www.gamingstandards.com/g2s/schemas/v1.0.3");
            xcmd.AppendChild(commConfig);
            XmlNode setCommChange = Helper.AddG2SElement("setCommChange", commConfig);

            #region add setCommChange attributes

            foreach(DataGridViewCell attr in dataGridViewSetCommChange.Rows[0].Cells)
            {
                // Attribute names corresponding to the columns in the DataGridView
                var columnName = new[] { "configurationId", "applyCondition", "disableCondition", "startDateTime", "endDateTime", "restartAfter" };

                // startDateTime or endDateTime
                if(attr.Value != null && (attr.ColumnIndex == 3 || attr.ColumnIndex == 4))
                {
                    Helper.AddG2SAttribute(columnName[attr.ColumnIndex], ((DateTime)attr.Value).ToUniversalTime().ToString(dateTimeFormat), setCommChange);
                }
                // Any other column
                else
                {
                    string cellValue = null;
                    if(attr.Value != null)
                    {
                        cellValue = (string)attr.Value;
                    }
                    else if(attr.EditedFormattedValue != null)
                    {
                        cellValue = (string)attr.EditedFormattedValue;
                    }
                    if(!string.IsNullOrEmpty(cellValue))
                    {
                        Helper.AddG2SAttribute(columnName[attr.ColumnIndex], cellValue, setCommChange);
                    }
                }
            }

            #endregion

            #region add setHostItem

            foreach(DataGridViewRow row in dataGridViewSetHostItem.Rows)
            {
                XmlNode setHostItem = Helper.AddG2SElement("setHostItem", setCommChange);

                #region add setHostItem attributes

                foreach(DataGridViewCell attr in row.Cells.Cast<DataGridViewCell>().Where(attr => attr.Value != null))
                {
                    switch(attr.ColumnIndex)
                    {
                        case 0:
                            hostIndex = attr.Value.ToString();
                            Helper.AddG2SAttribute("hostIndex", hostIndex, setHostItem);
                            break;
                        case 1:
                            hostId = attr.Value.ToString();
                            Helper.AddG2SAttribute("hostId", hostId, setHostItem);
                            break;
                        case 2:
                            Helper.AddG2SAttribute("hostLocation", attr.Value.ToString(), setHostItem);
                            break;
                        case 3:
                            if(attr.Value.ToString() != "Indeterminate")
                                Helper.AddG2SAttribute("hostRegistered",
                                    Convert.ToBoolean(attr.Value) ? "true" : "false", setHostItem);
                            break;
                        case 4:
                            if(attr.Value.ToString() != "Indeterminate")
                                Helper.AddG2SAttribute("useDefaultConfig",
                                    Convert.ToBoolean(attr.Value) ? "true" : "false", setHostItem);
                            break;
                        case 5:
                            if(attr.Value.ToString() != "Indeterminate")
                                Helper.AddG2SAttribute("requiredForPlay",
                                    Convert.ToBoolean(attr.Value) ? "true" : "false", setHostItem);
                            break;
                        case 6:
                            Helper.AddG2SAttribute("timeToLive", attr.Value.ToString(), setHostItem);
                            break;
                        case 7:
                            Helper.AddG2SAttribute("noResponseTimer", attr.Value.ToString(), setHostItem);
                            break;
                        case 8:
                            if(attr.Value.ToString() != "Indeterminate")
                                Helper.AddG2SAttribute("allowMulticast",
                                    Convert.ToBoolean(attr.Value) ? "true" : "false", setHostItem);
                            break;
                        case 9:
                            if(attr.Value.ToString() != "Indeterminate")
                                Helper.AddG2SAttribute("canModLocal",
                                    Convert.ToBoolean(attr.Value) ? "true" : "false", setHostItem);
                            break;
                        case 10:
                            if(attr.Value.ToString() != "Indeterminate")
                                Helper.AddG2SAttribute("displayCommFault",
                                    Convert.ToBoolean(attr.Value) ? "true" : "false", setHostItem);
                            break;
                        case 11:
                            if(attr.Value.ToString() != "Indeterminate")
                                Helper.AddG2SAttribute("canModRemote",
                                    Convert.ToBoolean(attr.Value) ? "true" : "false", setHostItem);
                            break;
                    }
                }

                #endregion

                #region add *Device element(s) and attributes

                var tag = (Dictionary<string, Dictionary<string, Dictionary<string, bool>>>)row.Tag;
                foreach(var element in hostElements)
                {
                    foreach(var deviceClass in tag.Keys)
                    {
                        foreach(var deviceId in tag[deviceClass].Keys)
                        {
                            if(tag[deviceClass][deviceId].ContainsKey(element) &&
                               tag[deviceClass][deviceId][element])
                            {
                                XmlNode setHostItemChild = Helper.AddG2SElement(element, setHostItem);
                                Helper.AddG2SAttribute("deviceClass", deviceClass, setHostItemChild);
                                if(Array.IndexOf(hostDevices, deviceClass) > -1 &&
                                   dicHostIndex[hostIndex] == deviceId)
                                {
                                    Helper.AddG2SAttribute("deviceId", hostId, setHostItemChild);
                                }
                                else
                                {
                                    Helper.AddG2SAttribute("deviceId", deviceId, setHostItemChild);
                                }
                                Helper.AddG2SAttribute("deviceActive",
                                    tag[deviceClass][deviceId]["deviceActive"].ToString().ToLower(),
                                    setHostItemChild);
                            }
                        }
                    }
                }

                #endregion
            }

            #endregion

            #region add authorizeList

            if(dataGridViewAuthorizeItem.Rows.Count > 0)
            {
                XmlNode authorizeList = Helper.AddG2SElement("authorizeList", setCommChange);
                foreach(DataGridViewRow row in dataGridViewAuthorizeItem.Rows)
                {
                    XmlNode authorizeItem = Helper.AddG2SElement("authorizeItem", authorizeList);
                    foreach(DataGridViewCell attr in row.Cells.Cast<DataGridViewCell>().Where(attr => attr.Value != null))
                    {
                        switch(attr.ColumnIndex)
                        {
                            case 0:
                                Helper.AddG2SAttribute("hostId", attr.Value.ToString(), authorizeItem);
                                break;
                            case 1:
                                Helper.AddG2SAttribute("timeoutDate",
                                    ((DateTime)attr.Value).ToUniversalTime().ToString(dateTimeFormat),
                                    authorizeItem);
                                break;
                            case 2:
                                Helper.AddG2SAttribute("timeoutAction", attr.Value.ToString(), authorizeItem);
                                break;
                        }
                    }
                }
            }

            #endregion

            return
                xcmd.ChildNodes[1].OuterXml.Replace("xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"", "");
        }

        /// <summary>
        /// Adds a new host to the setHostItem list.
        /// </summary>
        private void buttonAddHost_Click(object sender, EventArgs e)
        {
            var row = new DataGridViewRow {Height = 18};
            row.CreateCells(dataGridViewSetHostItem);
            row.Cells[0].Value = "?";
            row.Cells[0].ToolTipText = "The attribute will not be included in the command when its value is left blank.";
            row.Cells[1].Value = "?";
            row.Cells[1].ToolTipText = "The attribute will not be included in the command when its value is left blank.";
            row.Cells[2].Value = "?";
            row.Cells[2].ToolTipText = "The attribute will not be included in the command when its value is left blank.";
            row.Cells[3].Value = true;
            row.Cells[3].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";
            row.Cells[4].Value = false;
            row.Cells[4].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";
            row.Cells[5].Value = false;
            row.Cells[5].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";
            row.Cells[6].Value = "30000";
            row.Cells[6].ToolTipText = "The attribute will not be included in the command when its value is left blank.";
            row.Cells[7].Value = "300000";
            row.Cells[7].ToolTipText = "The attribute will not be included in the command when its value is left blank.";
            row.Cells[8].Value = true;
            row.Cells[8].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";
            row.Cells[9].Value = true;
            row.Cells[9].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";
            row.Cells[10].Value = true;
            row.Cells[10].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";
            row.Cells[11].Value = true;
            row.Cells[11].ToolTipText = "The attribute will not be included in the command when the state of the check box is indeterminate.";
            Dictionary<string, Dictionary<string, Dictionary<string, bool>>> tag = InitializeDictionary();
            row.Tag = tag;
            dataGridViewSetHostItem.Rows.Add(row);
        }

        /// <summary>
        /// Removes the selected hosts from the setHostItem list.
        /// </summary>
        private void buttonDeleteHost_Click(object sender, EventArgs e)
        {
            foreach(DataGridViewRow row in dataGridViewSetHostItem.SelectedRows)
            {
                dataGridViewSetHostItem.Rows.Remove(row);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonSendCommand_Click(object sender, EventArgs e) {
            // Check configurationID is filled
            var cmd = GetCmdValue();
            DialogResult result = DialogResult.OK;
            if (!cmd.Contains("configurationId")) {
                if (DialogResult.Cancel == MessageBox.Show("The command does not have a configurationID set, would you still like to send the command?", "No ConfigurationID set", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning)) {
                    return;
                }
            }
            this.DialogResult = result;
        }

        /// <summary>
        /// Reset a host to default values
        /// </summary>
        private void btnResetHost_Click(object sender, EventArgs e)
        {
            int i = 0;
            int[] arrIndeterminate = {4, 5, 8, 10};

            foreach(DataGridViewRow row in dataGridViewSetHostItem.SelectedRows)
            {
                // Remove reset host devices from other hosts' device lists
                UpdateHostDeviceLists(row.Cells[1].Value.ToString(), "ResetHost", "0");

                row.Cells[0].Value = dataGridViewSetHostItem.SelectedRows[i].Index; // Reset hostIndex to row value
                row.Cells[1].Value = "0"; // Reset hostId to 0
                row.Cells[2].Value = "localhost"; // Reset hostLocation to localhost
                row.Cells[3].Value = false; // Reset hostRegistered to false
                i++;
                // Reset useDefaultConfig, requiredForPlay, allowMulticast, and displayCommFault to Indeterminate
                foreach(var j in arrIndeterminate)
                {
                    row.Cells[j].Value = "Indeterminate";
                }
                row.Cells[6].Value = "30000"; // Reset timeToLive to 30 seconds
                row.Cells[7].Value = "300000"; // Reset noResponseTimer to 300 seconds
                row.Tag = InitializeDictionary(); // Remove devices from reset host
            }
        }

        /// <summary>
        /// Updates the Tag/dictionary for each selected row in setHostItem with the user's choices.
        /// </summary>
        private void buttonEditDevices_Click(object sender, EventArgs e)
        {
            foreach(DataGridViewRow row in dataGridViewSetHostItem.SelectedRows)
            {
                var scc = new FormSetCommChange2((Dictionary<string, Dictionary<string, Dictionary<string, bool>>>)row.Tag, row.Cells[1].Value.ToString());
                if(scc.ShowDialog() == DialogResult.OK)
                {
                    row.Tag = scc.Tag;
                }
                scc.Close();
                scc.Dispose();
            }
        }

        /// <summary>
        /// Removes the selected hosts from the authorizeItem list.
        /// </summary>
        private void buttonDeleteAuthorizeHost_Click(object sender, EventArgs e)
        {
            foreach(DataGridViewCell cell in dataGridViewAuthorizeItem.SelectedCells)
            {
                try
                {
                    dataGridViewAuthorizeItem.Rows.Remove(dataGridViewAuthorizeItem.Rows[cell.RowIndex]);
                }
                catch(Exception)
                {
                }
            }
        }

        /// <summary>
        /// Add a new host to the authorizeItem list.
        /// </summary>
        private void buttonAddAuthorizeHost_Click(object sender, EventArgs e)
        {
            var row = new DataGridViewRow {Height = 20};
            row.CreateCells(dataGridViewAuthorizeItem);
            foreach(DataGridViewCell attr in row.Cells)
            {
                attr.ToolTipText = "The attribute will not be included in the command when its value is left blank.";
            }
            dataGridViewAuthorizeItem.Rows.Add(row);
        }

        /// <summary>
        /// If the hostId is changed, update the device list for all other hosts to reflect the change.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dataGridViewSetHostItem_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // if hostId changed, update the associated devices for all hosts

            // if there is at least one row in the datagridview and the hostId (1) or hostRegistered (3) cell changed
            if(e.RowIndex > -1 && (e.ColumnIndex == 1 || e.ColumnIndex == 3))
            {
                // if hostRegistered (3) is true or indeterminate
                if((dataGridViewSetHostItem[3, e.RowIndex].Value.ToString() == "true"
                    || dataGridViewSetHostItem[3, e.RowIndex].Value.ToString() == "Indeterminate"))
                {
                    // if the hostId in the datagridview doesn't match the running hostIndex and hostId dictionary values
                    if(e.ToString() != dicHostIndex[dataGridViewSetHostItem[0, e.RowIndex].Value.ToString()])
                    {
                        // if the new hostId is not 0
                        if(dataGridViewSetHostItem[1, e.RowIndex].Value.ToString() != "0")
                        {
                            // update related devices ids for host specific devices to match the hostId (1)
                            UpdateHostDeviceLists(dataGridViewSetHostItem[1, e.RowIndex].Value.ToString(),
                                "UpdateHostId",
                                dicHostIndex[dataGridViewSetHostItem[0, e.RowIndex].Value.ToString()]);

                            // update running hostIndex and hostId dictionary
                            dicHostIndex[dataGridViewSetHostItem[0, e.RowIndex].Value.ToString()] =
                                dataGridViewSetHostItem[e.ColumnIndex, e.RowIndex].Value.ToString();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// UpdateHostDevicesLists updates the device list for all hosts when a change is made to reset a host or change the hostId.
        /// </summary>
        /// <param name="deviceId">The hostId matching the host specific deviceIds</param>
        /// <param name="operation">Reset host or update hostId.</param>
        /// <param name="oldDeviceId">The value of the previous hostId.</param>
        private void UpdateHostDeviceLists(string deviceId, string operation, string oldDeviceId)
        {
            foreach(DataGridViewRow hostItem in dataGridViewSetHostItem.Rows)
            {
                var tag = (Dictionary<string, Dictionary<string, Dictionary<string, bool>>>)hostItem.Tag;
                foreach(var device in hostDevices.Where(tag.ContainsKey))
                {
                    switch(operation)
                    {
                        case "ResetHost":
                            if(tag[device].ContainsKey(deviceId))
                                tag[device].Remove(deviceId);
                            break;
                        case "UpdateHostId":
                            if(!tag[device].ContainsKey(deviceId))
                            {
                                tag[device].Add(deviceId, new Dictionary<string, bool>());
                            }
                            // Remove devices that are no longer configured to a host ID.
                            var hostIdList =
                                dataGridViewSetHostItem.Rows.Cast<DataGridViewRow>()
                                    .Select(r => r.Cells[1].Value.ToString())
                                    .ToArray();
                            var removeHostIdList = tag[device].Keys.Where(k => !hostIdList.Contains(k)).ToArray();
                            foreach(var deviceIdKey in removeHostIdList)
                            {
                                if(tag[device].ContainsKey(deviceIdKey))
                                {
                                    tag[device].Remove(deviceIdKey);
                                }
                            }
                            // Update device permissions.
                            if(deviceId != oldDeviceId)
                            {
                                if(tag[device].ContainsKey(oldDeviceId))
                                {
                                    foreach(var type in tag[device][oldDeviceId].Keys)
                                    {
                                        if(!tag[device][deviceId].ContainsKey(type))
                                        {
                                            tag[device][deviceId].Add(type, tag[device][oldDeviceId][type]);
                                        }
                                    }
                                }
                                else
                                {
                                    // set guestDevice to false
                                    // set owned and config to true if hostId matches deviceId, otherwise set owner and config to false
                                    foreach(var element in hostElements)
                                    {
                                        bool boolConfig = !element.Contains("guest") &&
                                                            (hostItem.Cells[1].Value.ToString() == deviceId);
                                        if(!tag[device][deviceId].ContainsKey(element))
                                        {
                                            tag[device][deviceId].Add(element, boolConfig);
                                        }
                                    }
                                    if(!tag[device][deviceId].ContainsKey("deviceActive"))
                                    {
                                        tag[device][deviceId].Add("deviceActive", true);
                                    }
                                }
                            }
                            break;
                    }
                }
                hostItem.Tag = tag;
            }
        }


        /// <summary>
        /// Creates and returns a new dictionary ([deviceClass][deviceId][ownedDevice|configDevice|guestDevice] = [true|false]) with
        /// all entries set to false.
        /// </summary>
        /// <returns>A new dictionary ([deviceClass][deviceId][ownedDevice|configDevice|guestDevice] = false.</returns>
        private Dictionary<string, Dictionary<string, Dictionary<string, bool>>> InitializeDictionary()
        {
            var host = new Dictionary<string, Dictionary<string, Dictionary<string, bool>>>();

            foreach(XmlNode myhost in commHostList.GetElementsByTagName("g2s:commHostItem"))
            {
                foreach(XmlNode descriptor in myhost.ChildNodes)
                {
                    if(descriptor.Name == "g2s:ownedDevice")
                    {
                        // if the class is not in the dictionary add it to it
                        if(!host.ContainsKey(descriptor.Attributes["g2s:deviceClass"].Value))
                        {
                            host.Add(descriptor.Attributes["g2s:deviceClass"].Value, new Dictionary<string, Dictionary<string, bool>>());
                        }
                        // add class id
                        host[descriptor.Attributes["g2s:deviceClass"].Value].Add( descriptor.Attributes["g2s:deviceId"].Value, new Dictionary<string, bool>());
                        // add ownedDevice, configDevice, guestDevice, deviceActive
                        host[descriptor.Attributes["g2s:deviceClass"].Value][descriptor.Attributes["g2s:deviceId"].Value].Add("ownedDevice", false);
                        host[descriptor.Attributes["g2s:deviceClass"].Value][descriptor.Attributes["g2s:deviceId"].Value].Add("configDevice", false);
                        host[descriptor.Attributes["g2s:deviceClass"].Value][descriptor.Attributes["g2s:deviceId"].Value].Add("guestDevice", false);
                        bool result;
                        if(descriptor.Attributes["g2s:deviceActive"] != null && Boolean.TryParse(descriptor.Attributes["g2s:deviceActive"].Value, out result))
                        {
                            host[descriptor.Attributes["g2s:deviceClass"].Value][descriptor.Attributes["g2s:deviceId"].Value].Add("deviceActive", Convert.ToBoolean(descriptor.Attributes["g2s:deviceActive"].Value));
                        }
                        else
                        {
                            host[descriptor.Attributes["g2s:deviceClass"].Value][descriptor.Attributes["g2s:deviceId"].Value].Add("deviceActive", false);
                        }
                    }
                }
            }

            return host;
        }

        #endregion Private Methods
    }

    #region Helper Classes

    /// <summary>
    /// Class copied from Microsoft.
    /// </summary>
    public class CalendarColumn : DataGridViewColumn
    {
        // copied from http://msdn.microsoft.com/en-us/library/7tas5c80.aspx
        public CalendarColumn() : base(new CalendarCell())
        {
        }

        public override DataGridViewCell CellTemplate
        {
            get { return base.CellTemplate; }
            set
            {
                // ensure that the cell used for the template is a CalendarCell
                if(value != null && !value.GetType().IsAssignableFrom(typeof(CalendarCell)))
                {
                    throw new InvalidCastException("Must be a CalendarCell.");
                }
                base.CellTemplate = value;
            }
        }
    }

    public class CalendarCell : DataGridViewTextBoxCell
    {
        // copied from http://msdn.microsoft.com/en-us/library/7tas5c80.aspx
        public CalendarCell() : base()
        {
            Style.Format = "MM/dd/yyyy  HH:mm:ss";
        }

        public override Type EditType
        {
            get
            {
                // return the type of the editing control that CalendarCell uses.
                return typeof(CalendarEditingControl);
            }
        }

        public override Type ValueType
        {
            get
            {
                // return the type of the value that Calendar Cell contains
                return typeof(DateTime);
            }
        }

        public override object DefaultNewRowValue
        {
            get
            {
                // use the current date and time as the default value
                return DateTime.Now;
            }
        }

        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue,
            DataGridViewCellStyle dataGridViewCellStyle)
        {
            // set the value of the editing control to the current cell value
            base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);
            var ctl = DataGridView.EditingControl as CalendarEditingControl;
            try
            {
                ctl.Value = (DateTime)Value;
            }
            catch(NullReferenceException)
            {
                ctl.Value = DateTime.Now;
            }
        }
    }

    public class CalendarEditingControl : DateTimePicker, IDataGridViewEditingControl
    {
        // copied from http://msdn.microsoft.com/en-us/library/7tas5c80.aspx
        private bool valueChanged = false;

        public CalendarEditingControl()
        {
            Format = DateTimePickerFormat.Custom;
            CustomFormat = "MM/dd/yyyy  HH:mm:ss";
        }

        // implements the IDataGridViewEditingControl.EditingControlFormattedValue property
        public object EditingControlFormattedValue
        {
            get { return Value.ToString("MM/dd/yyyy  HH:mm:ss"); }
            set
            {
                if(value is String)
                {
                    Value = DateTime.Parse((String)value);
                }
            }
        }

        // implements the IDataGridViewEditingControl.GetEditingControlFomattedValue method
        public object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context)
        {
            return EditingControlFormattedValue;
        }

        // implements the IDataGridViewEditingControl.ApplyCellStyleToEditingControl method
        public void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
        {
            Font = dataGridViewCellStyle.Font;
            CalendarForeColor = dataGridViewCellStyle.ForeColor;
            CalendarMonthBackground = dataGridViewCellStyle.BackColor;
        }

        // implements the IDataGridViewEditingControl.EditingControlRowIndex property
        public int EditingControlRowIndex { get; set; }

        // implements the IDataGridViewEditingControl.EditingControlWantsInputKey method
        public bool EditingControlWantsInputKey(Keys key, bool dataGridViewWantsInputKey)
        {
            // let the DateTimePicker handle the keys listed
            switch(key & Keys.KeyCode)
            {
                case Keys.Left:
                case Keys.Up:
                case Keys.Down:
                case Keys.Right:
                case Keys.Home:
                case Keys.End:
                case Keys.PageDown:
                case Keys.PageUp:
                    return true;
                default:
                    return !dataGridViewWantsInputKey;
            }
        }

        // implements the IDataGridViewEditingControl.PrepareEditingControlForEdit method
        public void PrepareEditingControlForEdit(bool selectAll)
        {
            // no preparation needs to be done
        }

        // implements the IDataGridViewEditingControl.RepositionEditingControlOnValueChange property
        public bool RepositionEditingControlOnValueChange
        {
            get { return false; }
        }

        // implements the IDataGridViewEditingControl.EditingControlDataGridView property
        public DataGridView EditingControlDataGridView { get; set; }

        // Implements the IDataGridViewEditingControl.EditingControlValueChanged property.
        public bool EditingControlValueChanged
        {
            get { return valueChanged; }
            set { valueChanged = value; }
        }

        // Implements the IDataGridViewEditingControl.EditingPanelCursor property.
        public Cursor EditingPanelCursor
        {
            get { return base.Cursor; }
        }

        protected override void OnValueChanged(EventArgs eventargs)
        {
            // Notify the DataGridView that the contents of the cell have changed.
            valueChanged = true;
            EditingControlDataGridView.NotifyCurrentCellDirty(true);
            base.OnValueChanged(eventargs);
        }
    }

    #endregion Helper Classes
}