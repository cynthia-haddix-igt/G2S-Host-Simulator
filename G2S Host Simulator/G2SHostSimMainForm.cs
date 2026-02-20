using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using XmlSchemaDoc;
using System.Xml.Linq;
using G2S_Host_Simulator.ProtocolObjects;
using IGT.PA.aCloudAnalyticsApi;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace G2S_Host_Simulator
{
    /// <summary>
    /// EGM operations.
    /// </summary>
    public enum Operation { Add, Remove };

    /// <summary>
    /// ListView panes.
    /// </summary>
    public enum LvName { G2S, Events, Errors };

    /// <summary>
    /// XML message encoding.
    /// </summary>
    public enum MsgEncoding { Utf8, Utf16, Utf16Be };
    
    /// <summary>
    /// Main form.
    /// </summary>
    public partial class G2SHostSimMainForm : Form
    {
        #region Public Fields
        
        /// <summary>
        /// Override host id value.
        /// </summary>
        public string HostIdOverride = null;

        /// <summary>
        /// Host inbound queue size, 0 default, [0-1000].
        /// </summary>
        public int InboundQueueSize = Properties.Settings.Default.queueSize;

        /// <summary>
        /// Size of the inbound message queue.
        /// </summary>
        public List<QueueItem> Queue = new List<QueueItem>();

        /// <summary>
        /// Show UTF-16 message byte array before sending (for debug).
        /// </summary>
        public bool ShowByteArray = false;

        /// <summary>
        /// List of gamePlay theme information.
        /// </summary>
        public Dictionary<int, string> GamePlayThemes;

        /// <summary>
        /// Flag to display only supported game device denoms.
        /// </summary>
        public bool GamePlayDenoms { get { return getGamePlayDenomsToolStripMenuItem.Checked; } }

        /// <summary>
        /// Flag to allow saving user default xml scripts.
        /// </summary>
        public bool XmlSaveDefault { get { return xmlSaveDefault; } }

        /// <summary>
        /// Stores a list of searched words.
        /// </summary>
        public List<string> SearchList = new List<string>();

        /// <summary>
        /// List of unique EGM and HostId connections and read only public version.
        /// </summary>
        public List<EgmHostItem> EgmHostList { get; private set; }

        /// <summary>
        /// Enable an EGM in sync state
        /// </summary>
        public bool syncCheckBox { get { return SyncCheckBox.Checked; } }

        /// <summary>
        /// Get device IDs
        /// </summary>
        public bool descriptorCheckBox { get { return DescriptorCheckBox.Checked; } }

        /// <summary>
        /// Send g2sAck to EGM flag.
        /// </summary>
        public bool CheckBoxSendG2SAck;

        public bool CheckBoxValidateCommandIds { get { return this.checkBoxValidateCommandIds.Checked; } }

        /// <summary>
        /// G2S message session type.
        /// </summary>
        public string ComboBoxSessionType;

        /// <summary>
        /// G2S message session retry flag.
        /// </summary>
        public string ComboBoxSessionRetry;

        /// <summary>
        /// G2S message session more flag.
        /// </summary>
        public string ComboBoxSessionMore;

        /// <summary>
        /// G2S message timeToLive value.
        /// </summary>
        public string TextBoxTimeToLive;

        #endregion Public Fields

        #region Private Fields

        /// <summary>
        /// Maximum number of most recently used items to be displayed in the script menu.
        /// </summary>
        private const int MaxMruItems = 10;

        /// <summary>
        /// List of most recently used items.
        /// </summary>
        private readonly List<string> mruList = new List<string>();

        /// <summary>
        /// Script containing g2s commands to be sent to the egm at address scriptEgmIp.
        /// </summary>
        private XmlDocument script;
        
        /// <summary>
        /// Gets data from EGM(s) and passes it to the host(s).
        /// </summary>
        private HttpServer server;

        /// <summary>
        /// TCP port number on which the application is listening for connections.
        /// </summary>
        private int portNumber;

        /// <summary>
        /// Hide classes that are not supported by the EGM.
        /// </summary>
        private bool boolHideClasses = Properties.Settings.Default.ckbHideClasses;

        /// <summary>
        /// Enable ability to save user default xml scripts.
        /// </summary>
        private bool xmlSaveDefault = Properties.Settings.Default.chkXmlSaveDefault;
        
        /// <summary>
        /// Selected item in the ClassesListView.
        /// </summary>
        private ListViewItem lvItem;

        /// <summary>
        /// Instance of FormEditCommand.
        /// </summary>
        private FormEditCommand editCommand;

        /// <summary>
        /// Instance of FormEditResponse.
        /// </summary>
        private FormEditResponse editResponse;

        /// <summary>
        /// Instance of HostPing.
        /// </summary>
        private FormEditResponse editHostPing;

        /// <summary>
        /// Instance of FormLicensePayload.
        /// </summary>
        private FormLicensePayload licensePayloadForm;

        /// <summary>
        /// Message encoding format - UTF-8, UTF-16le, UTF16-be
        /// </summary>
        private MsgEncoding messageEncodeFormat = MsgEncoding.Utf8;

        /// <summary>
        /// Instance of the transcript log.
        /// </summary>
        private readonly TranscriptLog tLog = new TranscriptLog();
        
        /// <summary>
        /// Instance of ProtocolImplemented.
        /// </summary>
        private ProtocolImplemented classesImplemented;

        /// <summary>
        /// Instance of the XmlSchemaList.
        /// </summary>
        private XmlSchemaList schemaList;

        /// <summary>
        /// Local list of filtered transactions.
        /// </summary>
        private readonly Dictionary<string, bool> localFilteredList = new Dictionary<string, bool>();
        
        /// <summary>
        /// Column indices for ListViews. Only columns referenced in code are declared here.
        /// </summary>
        private enum ColumnIndex
        {
            // Connected EGMs Pane
            Conn_Index = 0,
            Conn_EgmId = 1,
            Conn_EgmIp = 2,
            Conn_DateTime = 4,
            // Classes Pane
            Class_Name = 0,
            Class_Id = 1,
            Command_Name = 0,
            // Transactions Pane
            Trans_Message = 1,
            Trans_SessionId = 4,
            Trans_Direction = 5,
            Trans_DateTime = 6,
            // Events Pane
            Event_DateTime = 6,
            // Errors Pane
            Error_DateTime = 3
        }

        #region report data
        /// <summary>
        /// Boolean flag to generate a report.
        /// </summary>
        private bool generateReport;

        /// <summary>
        /// Count of the scripts sent.
        /// </summary>
        private int scriptSentCount;

        /// <summary>
        /// Values for egmId, egmIp, and the number of scripts sent.
        /// </summary>
        private string EGM_ID, EGM_IP, scriptSent;

        /// <summary>
        /// The start and end script times.
        /// </summary>
        private DateTime startTime, endTime;
        #endregion

        /// <summary>
        /// used by the treeview in responses tab
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        private CheckBoxState state(string state) 
        {
            switch (state) 
            {
                case "Indeterminate":
                    return CheckBoxState.Indeterminate;
                case "Checked":
                    return CheckBoxState.Checked;
                case "Unchecked":
                    return CheckBoxState.Unchecked;
                default:
                    return CheckBoxState.None;
            }
        }

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Constructor.
        /// </summary>
        public G2SHostSimMainForm() 
        {
            EgmHostList = new List<EgmHostItem>();
            InitializeComponent();
            #region G2SHostSimMainForm.Designer.cs
            // The treeViewResponses has to be instantiated after the StateImageList and before the tableLayoutPanel1. However, VS2005
            // rearranges the order of StateImageList, tableLayoutPanel1, and treeViewResponses and removes the instantiation line.
            treeViewResponses = new TriStateTreeView(StateImageList);
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(buttonEditResponse, 0, 1);
            tableLayoutPanel1.Controls.Add(treeViewResponses, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tableLayoutPanel1.Size = new Size(309, 127);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // treeViewResponses
            // 
            treeViewResponses.Dock = DockStyle.Fill;
            treeViewResponses.HideSelection = false;
            treeViewResponses.Location = new Point(0, 0);
            treeViewResponses.Margin = new Padding(0);
            treeViewResponses.Name = "treeViewResponses";
            treeViewResponses.Size = new Size(309, 98);
            treeViewResponses.TabIndex = 1;
            treeViewResponses.AfterSelect += treeViewResponses_AfterSelect;
            treeViewResponses.AfterCheck += treeViewResponses_AfterCheck;
            #endregion

            // append the verion number to the caption bar
            var version = System.Reflection.Assembly.GetAssembly(new Helper().GetType()).GetName().Version;
            Text += " v" + version.ToString(4);

            // Upgrade user settings if required.
            if(Properties.Settings.Default.UpgradeRequired)
            {
                Properties.Settings.Default.Upgrade();
                Properties.Settings.Default.UpgradeRequired = false;
                Properties.Settings.Default.Save();
            }
            CheckVersion(version);
            promptForUpdatesToolStripMenuItem.Checked = Properties.Settings.Default.AskForUpdate;

            AnalyticsSession.CreateSession("G2SHostSimulator", version.ToString(4), DevelopmentTeam.FOUNDATIONSDET);

            // Security Icon visibility
            SecurityIcon.Visible = Properties.Settings.Default.chkUsingSSL;

            #region add tool tips to the controls in the Options group box
            var t = new ToolTip {IsBalloon = true, AutoPopDelay = 10000};
            t.SetToolTip(SecurityIcon, "While 'SSL/TLS Security' is enabled, the host will use \nSSL/TLS to secure HTTP communication between the\nhost and client. \nEnable/disable security and\nrequest certificates through the 'Configure EGM > Security' \nmenu item.");
            t.SetToolTip(SyncCheckBox, "When the 'Enable an EGM in sync state' is checked the\nhost will send communications.setCommsState with\nenable attribute set to true when it receives\ncommunications.commsDisabled from the EGM. Otherwise,\nthe host only sends the commsDisabledAck response.");
            t.SetToolTip(DescriptorCheckBox, "If the 'Get device IDs' is checked and the host\nreceives communications.commsStatus it will send\ncommunications.getDescriptor to get a list with\nall supported devices.");
            t.SetToolTip(SendCmd2ClientCheckBox, "When the 'Send command to EGM's client port as well'\nis checked the host will send all commands to the\nserver and client ports of the EGM in an attempt\nto crash the EGM.");
            t.SetToolTip(CleanUpCheckBox, "When the 'Remove messages older than 5 minutes' is\nchecked the application will remove, every minute,\nmessages that are older than 5 minutes, from the\nTransactions, Events, and Errors lists.");
            #endregion

            // Update menu item settings
            hideClassesMenuItem.Checked = boolHideClasses;
            SaveUserXMLMenuItem.Checked = xmlSaveDefault;
            UseOutcomeGeneratorMenuItem.Checked = Properties.Settings.Default.chkUseOutcomeGenerator;
            sendGsaTransportOptionsToolStripMenuItem.Checked = Properties.Settings.Default.sendGsaTransportOptions;

            Init();

            // Check for valid sbX license
            WarnLicenseExpiredToolStripMenuItem.Checked = Properties.Settings.Default.licenseCheck;
            if (WarnLicenseExpiredToolStripMenuItem.Checked)
            {
                var sbxLicenseValid = new CheckLicensing();
            }
        }

        /// <summary>
        /// Adds a new EGM to the 'Connected EGMs' list.
        /// </summary>
        /// <param name="egmid">EGM ID</param>
        /// <param name="ip">TCP/IP address of the EGM.</param>
        /// <param name="hostid">Host ID</param>
        /// <param name="time">Connection time and date.</param>
        /// <param name="hostRef">Reference to the host object.</param>
        public int AddEgm(string egmid, string ip, string hostid, string time, Host hostRef)
        {
            EgmHostList.Add(new EgmHostItem(egmid, ip, hostid, time, ref hostRef));
            int egmIndex = EgmHostList.Count - 1;
            EgmHostList[egmIndex].Host.EgmIndex = egmIndex;
            AddRemoveToConnectedEgMsListView(egmIndex, Operation.Add);

            AddAnalytics("EGM", "Add");

            return egmIndex;
        }

        /// <summary>
        /// Removes the EGM from the 'Connected EGMs' list.
        /// </summary>
        /// <param name="egmHostIndex">Index of the EGM.</param>
        public void RemoveEgm(int egmHostIndex)
        {
            AddAnalytics("EGM", "Remove");
            AddRemoveToConnectedEgMsListView(egmHostIndex, Operation.Remove);
        }

        delegate void AddToG2SMessagesListViewDelegate(int egmIndex, string classCommand, string devid, string cmdid, string sessionid, string direction, string transactiondate, string message);
        /// <summary>
        /// Adds a message to the Transactions list and scrolls to this message.
        /// </summary>
        /// @Nic Herndon
        /// <param name="egmIndex">Index of the EGM</param>
        /// <param name="classCommand">g2sClass.g2sCommand</param>
        /// <param name="devid">Device Id</param>
        /// <param name="cmdid">Command ID</param>
        /// <param name="sessionid">Session ID</param>
        /// <param name="direction">Sent/Received</param>
        /// <param name="transactiondate">Date and time when the message was sent/received</param>
        /// <param name="message">The whole message, including HTTP header and SOAP envelope</param>
        public void AddToG2SMessagesListView(int egmIndex, string classCommand, string devid, string cmdid, string sessionid, string direction, string transactiondate, string message)
        {
            if(G2SMessagesListView.InvokeRequired)
            {   // the calling thread is different from the thread that created the G2SMessagesListView
                // create a delegate and call AddToG2SMessagesListView asynchronously
                try 
                {
                    Invoke(new AddToG2SMessagesListViewDelegate(AddToG2SMessagesListView),
                        new object[] { egmIndex, classCommand, devid, cmdid, sessionid, direction, transactiondate, message });
                }
                catch(Exception) { }
            }
            else
            {   // the calling thread is the same as the thread that created the G2SMessagesListView
                if(!ValidateEgmIndex(egmIndex))
                    return;

                var lvi = new ListViewItem(EgmHostList[egmIndex].EgmId);
                lvi.SubItems.Add(StripNamespaces(classCommand, "", ":"));
                lvi.SubItems.Add(devid);
                lvi.SubItems.Add(cmdid);
                lvi.SubItems.Add(lvi.SubItems[(int)ColumnIndex.Trans_Message].Text.Contains("Multicast") ? "" : sessionid);
                lvi.SubItems.Add(direction);
                lvi.SubItems.Add(transactiondate);
                //lvi.Tag = message;
                lvi.UseItemStyleForSubItems = true;
                lvi.ForeColor = (direction == "Sent") ? Color.RoyalBlue : Color.Black;
                lvi.ForeColor = (classCommand != "") ? lvi.ForeColor : Color.Red;
                EgmHostList[egmIndex].AddMessage(LvName.G2S, lvi, message);
                //lastMessageSizeToolStripMenuItem.Text = String.Format("Last Message Size: {0} kb", size/1024);

                try
                {
                    if(ConnectedEGMsListView.SelectedItems.Count > 0 && ConnectedEGMsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Conn_Index].Text == egmIndex.ToString())
                    {
                        string msgText = lvi.SubItems[(int)ColumnIndex.Trans_Message].Text;
                        // Simplify ns:class.ns.command to 'class' and 'command'
                        // Set g2sAck as the command with no class for searching/filtering purposes
                        string tmpClass = msgText.Contains(".") && msgText.Split('.')[0] != "g2sAck"
                            ? msgText.Split('.')[0].Contains(":") 
                                ? msgText.Split('.')[0].Split(':')[1]
                                : msgText.Split('.')[0]
                            : "";
                        string tmpCommand = msgText.Contains(".")
                            ? msgText.Split('.')[0] == "g2sAck"
                                ? msgText.Split('.')[0]
                                : msgText.Split('.')[1].Contains(":")
                                    ? msgText.Split('.')[1].Split(':')[1]
                                    : msgText.Split('.')[1]
                            : msgText;
                        
                        // Keep a local list of filtered transactions for faster response; this is reset when filtered transactions change
                        if(!localFilteredList.ContainsKey(tmpClass + "." + tmpCommand))
                        {
                            localFilteredList.Add(tmpClass + "." + tmpCommand, classesImplemented.GetFilterStatus(tmpCommand, tmpClass));
                        }
                        // Always display raw messages; check the filter status for all other commands
                        if(tmpCommand == "raw" || localFilteredList[tmpClass + "." + tmpCommand])
                        {
                            G2SMessagesListView.BeginUpdate();
                            G2SMessagesListView.Items.Add(lvi);
                            G2SMessagesListView.Items[G2SMessagesListView.Items.Count - 1].EnsureVisible();
                            G2SMessagesListView.EndUpdate();
                        }
                    }

                    // If not an import, add to transcript log
                    for(int i = 0; i < ConnectedEGMsListView.Items.Count; i++)
                    {
                        if(ConnectedEGMsListView.Items[i].SubItems[(int)ColumnIndex.Conn_Index].Text == egmIndex.ToString()
                            && ConnectedEGMsListView.Items[i].SubItems[(int)ColumnIndex.Conn_DateTime].Text != "Not Connected")
                        {
                            tLog.WriteTranscriptLog(message);
                            break;
                        }
                    }
                }
                catch(ArgumentOutOfRangeException) { }
                catch(Exception) { }
            }
        }

        delegate void AddToEventsListViewDelegate(int egmIndex, string deviceClass, string deviceId, string eventId, string eventcode, string eventtitle, string transactiondate, string message);
        /// <summary>
        /// Adds an event to the Events list and scrolls to this event.
        /// </summary>
        /// @ Nic Herndon
        /// <param name="egmIndex">EGM ID</param>
        /// <param name="deviceClass">Device Class</param>
        /// <param name="deviceId">Device Id</param>
        /// <param name="eventId">Event Id</param>
        /// <param name="eventcode">Event Code</param>
        /// <param name="eventtitle">Event Title</param>
        /// <param name="transactiondate">Date and time when the event was received</param>
        /// <param name="message">The whole message that contains this event</param>
        public void AddToEventsListView(int egmIndex, string deviceClass, string deviceId, string eventId, string eventcode, string eventtitle, string transactiondate, string message)
        {
            if(EventsListView.InvokeRequired)
            {   // the calling thread is different from the thread that created the EventsListView
                // create a delegate and call addToEventsListView asynchronously
                AddToEventsListViewDelegate d = AddToEventsListView;
                Invoke(d, new object[] { egmIndex, deviceClass, deviceId, eventId, eventcode, eventtitle, transactiondate, message });
            }
            else
            {   // the calling thread is the same as the thread that created the EventsListView
                if(!ValidateEgmIndex(egmIndex))
                {
                    return;
                }

                ListViewItem lvi = new ListViewItem(EgmHostList[egmIndex].EgmId);
                lvi.SubItems.Add(deviceClass);
                lvi.SubItems.Add(deviceId);
                lvi.SubItems.Add(eventId);
                lvi.SubItems.Add(eventcode);
                lvi.SubItems.Add(eventtitle);
                lvi.SubItems.Add(transactiondate);
                //lvi.Tag = message;
                EgmHostList[egmIndex].AddMessage(LvName.Events, lvi, message);
                try
                {
                    if(ConnectedEGMsListView.SelectedItems.Count > 0 & ConnectedEGMsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Conn_Index].Text == egmIndex.ToString())
                    {
                        EventsListView.BeginUpdate();
                        EventsListView.Items.Add(lvi);
                        lvi.EnsureVisible();
                        EventsListView.EndUpdate();
                    }
                }
                catch(ArgumentOutOfRangeException) { }
            }
        }

        delegate void AddToErrorsListViewDelegate(int egmIndex, string errorcode, string errortitle, string transactiondate, string message);
        /// <summary>
        /// Adds an error to the Errors list and scrolls to this error.
        /// </summary>
        /// @ Nic Herndon
        /// <param name="egmIndex">EGM ID</param>
        /// <param name="errorcode">Error code</param>
        /// <param name="errortitle">Error text description</param>
        /// <param name="transactiondate">Date and time when the error was received</param>
        /// <param name="message">The whole message that contains this error</param>
        public void AddToErrorsListView(int egmIndex, string errorcode, string errortitle, string transactiondate, string message)
        {
            if(ErrorsListView.InvokeRequired)
            {   // the calling thread is different from the thread that created the ErrorsListView
                // create a delegate and call addToErrorsListView asynchronously
                AddToErrorsListViewDelegate d = AddToErrorsListView;
                Invoke(d, new object[] { egmIndex, errorcode, errortitle, transactiondate, message });
            }
            else
            {   // the calling thread is the same as the thread that created the ErrorsListView

                if(!ValidateEgmIndex(egmIndex))
                {
                    return;
                }
                ListViewItem lvi = new ListViewItem(EgmHostList[egmIndex].EgmId);
                lvi.SubItems.Add(errorcode);
                lvi.SubItems.Add(errortitle);
                lvi.SubItems.Add(transactiondate);
                //lvi.Tag = message;
                EgmHostList[egmIndex].AddMessage(LvName.Errors, lvi, message);
                try
                {
                    if(ConnectedEGMsListView.SelectedItems.Count > 0 & ConnectedEGMsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Conn_Index].Text == egmIndex.ToString())
                    {
                        ErrorsListView.BeginUpdate();
                        ErrorsListView.Items.Add(lvi);
                        if(errortitle.Contains("(host)"))
                        {
                            lvi.ForeColor = Color.Firebrick;
                        }
                        lvi.EnsureVisible();
                        ErrorsListView.EndUpdate();
                    }
                }
                catch(ArgumentOutOfRangeException) { }
            }
        }

        delegate void UpdateClassIdsDelegate(int egmIndex);
        /// <summary>
        /// Displays the class IDs for the newly selected egm.
        /// </summary>
        /// <param name="egmIndex">TCP/IP address of the EGM.</param>
        public void UpdateClassIds(int egmIndex)
        {
            // the calling thread is different from the thread that created the ConnectedEGMsListView
            // create a delegate and call updateClassIds asynchronously
            if (ClassesListView.InvokeRequired)
            {
                // Errors in error log say "InvalidArgument=Value of '0' is not valid for 'index'."
                // Zero shouldn't be an issue, but adding error checking anyway.
                if (egmIndex >= 0 && EgmHostList.Count > 0)
                {
                    try
                    {
                        UpdateClassIdsDelegate d = UpdateClassIds;
                        Invoke(d, new object[] { egmIndex });
                    }
                    catch (System.IndexOutOfRangeException e)
                    {
                        DialogResult result = MessageBox.Show(
                            "The supported classes directory (\"ClassData\") could not be found. Please reinstall the simulator.",
                            "Error loading classes", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        if (result == DialogResult.OK)
                        {
                            Close();
                        }
                    }
                }
            }
            else
            {   // the calling thread is the same as the thread that created the ErrorsListView
                if (egmIndex >= 0 && EgmHostList.Count > 0 && ValidateEgmIndex(egmIndex) && ConnectedEGMsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Conn_Index].Text == egmIndex.ToString())
                    UpdateClassIds();
            }
        }

        /// <summary>
        /// Returns true if the response has the checkbox checked in the responses treeview, or false otherwise.
        /// </summary>
        /// <param name="response">Response name as listed in the responses treeview.</param>
        /// <returns></returns>
        public string SendResponse(string response)
        {
            return treeViewResponses.GetTreeNodeState(FindTreeNode(response, treeViewResponses.Nodes[0])).ToString();
        }

        /// <summary>
        /// Get the previous message in the G2SMessagesListView.
        /// </summary>
        public Tuple<List<string>, bool, bool> DisplayMsgListView(string direction, LvName callingLv)
        {
            // Decide which ListView to use based on the callingLV
            switch(callingLv)
            {
                case LvName.G2S:
                    return DisplayMsgPrevNext(direction, callingLv, G2SMessagesListView);
                case LvName.Events:
                    return DisplayMsgPrevNext(direction, callingLv, EventsListView);
                case LvName.Errors:
                    return DisplayMsgPrevNext(direction, callingLv, ErrorsListView);
            }
            return new Tuple<List<string>, bool, bool>(null, false, false);
        }

        /// <summary>
        /// In the g2sAck tab, reduce the number of g2sAcks
        /// </summary>
        public void G2SAckDecrement()
        {
            Invoke((MethodInvoker)delegate { g2sAckListBox.SelectedIndex = (g2sAckListBox.SelectedIndex > 0) ? (g2sAckListBox.SelectedIndex - 1) : 0; });
        }

        /// <summary>
        /// Override the class deviceId.
        /// </summary>
        /// <returns></returns>
        public bool ManualOverrideClassDeviceId()
        {
            return overrideDevIdCheckBox.Checked;
        }

        /// <summary>
        /// Strip namespaces from string value.
        /// </summary>
        /// <param name="strOld">original string value</param>
        /// <param name="prefix">prefix to namespace value, such as (a less than sign)</param>
        /// <param name="postfix">postfix to namespace value, such as colon (:)</param>
        /// <returns>String without namespace prefixes.</returns>
        public string StripNamespaces(string strOld, string prefix, string postfix)
        {
            return classesImplemented.NamespacePrefixes.Where(strOld.Contains).Aggregate(strOld, (current, nmsp) => current.Replace(prefix + nmsp + postfix, ""));
        }

        /// <summary>
        /// Update the EGM after a transcript import
        /// </summary>
        /// <param name="egmIndex">egmIndex value</param>
        /// <param name="addRemove">enum to add or remove egm</param>
        public void ImportTranscriptsUpdateEgm(int egmIndex, string addRemove)
        {
            switch(addRemove)
            {
                case "add":
                    if(egmIndex >= 0)
                    {
                        ObjectDelegate objDel = UpdateLvSelect;
                        objDel.Invoke(egmIndex);
                    }
                    break;
                case "remove":
                    AddRemoveToConnectedEgMsListView(egmIndex, Operation.Remove);
                    break;
            }
        }

        /// <summary>
        /// Get the selected EGM's index
        /// </summary>
        /// <returns>egmIndex</returns>
        public int GetSelectedEgmIndex()
        {
            int egmIndex = -1;
            if(ConnectedEGMsListView.SelectedItems.Count > 0)
            {
                Int32.TryParse(ConnectedEGMsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Conn_Index].Text, out egmIndex);
            }
            return egmIndex;
        }

        /// <summary>
        /// Validate the egmIndex is a usable index
        /// </summary>
        /// <param name="egmIndex">The egmIndex to validate</param>
        /// <returns>Whether the egmIndex is valid</returns>
        public bool ValidateEgmIndex(int egmIndex)
        {
            return egmIndex > -1
                && egmIndex < EgmHostList.Count
                && EgmHostList[egmIndex] != null;
        }

        /// <summary>
        /// Verify the hostId for the specified EGM Host connection has not changed
        /// </summary>
        /// <param name="egmIndex">The egmIndex to validate</param>
        /// <param name="hostId">The hostId to check</param>
        /// <returns></returns>
        public bool CheckEgmHostId(int egmIndex, string hostId)
        {
            var result = false;
            if(egmIndex > -1 && egmIndex < EgmHostList.Count && EgmHostList[egmIndex] != null)
            {
                result = (EgmHostList[egmIndex].HostId == hostId);
            }
            return result;
        }

        /// <summary>
        /// Get the egmIndex for a specified egmId and hostId pair
        /// </summary>
        /// <param name="egmId">The egmId to find</param>
        /// <param name="hostId">The hostId to find</param>
        /// <returns></returns>
        public int GetEgmHostIndex(string egmId, string hostId)
        {
            return EgmHostList.FindIndex(egm => (egm != null && egm.EgmId == egmId && egm.HostId == hostId));
        }

        /// <summary>
        /// Runs the script selected by the user in 'loop' or 'run once' mode.
        /// </summary>
        /// <param name="path"> path of script to be run </param>
        /// <param name="mode"> optional parameter, if null will prompt user with the run script dialog box. Can be set to 'loop' or 'run once' modes</param>
        public void runScript(string path, string mode = null, int egmIndex = -1)
        {
            // get the ip address of the selected egm
            if (egmIndex == -1)
            {
                egmIndex = GetSelectedEgmIndex();
            }
            DialogResult dialogResult = DialogResult.OK;

            var rs = new RunScriptForm();
            if (path != null && path != "\"\"")
            {
                rs.Path = path;
            }
            if (mode == null)
            {
                dialogResult = rs.ShowDialog();
            }
            if (dialogResult == DialogResult.OK && egmIndex > -1)
            {
                var xScr = new XmlDocument();

                // Verify the script is valid
                try
                {
                    if (!String.IsNullOrEmpty(rs.Path))
                        xScr.Load(rs.Path);
                    var checkMessage = xScr.GetElementsByTagName("message");
                }
                catch (Exception e)
                {
                    MessageBox.Show(String.Format("The script at \"{0}\" does not contain a valid G2S Host Simulator script.", rs.Path));
                    return;
                }

                List<string> classList = new List<string>(),
                    commandList = new List<string>(),
                    commandXmlList = new List<string>();
                #region Script - Run once
                if (rs.Mode == "Run once")
                {
                    var namespaces = new List<string>();
                    foreach (XmlNode msg in xScr.GetElementsByTagName("message"))
                    {
                        namespaces.Clear();
                        foreach (XmlNode cmd in msg.ChildNodes)
                        {
                            classList.Add(StripNamespaces(cmd.ChildNodes[0].Name, "", ":"));
                            commandList.Add(StripNamespaces(cmd.ChildNodes[0].ChildNodes[0].Name, "", ":"));
                            string c = cmd.ChildNodes[0].OuterXml;
                            foreach (var a in xScr.DocumentElement.Attributes.Cast<XmlAttribute>().Where(a => a.Name.Contains("xmlns:")))
                            {
                                c = c.Replace(a.Name + "=\"" + a.Value + "\"", "");
                                if (!namespaces.Contains(a.Name + "=\"" + a.Value + "\""))
                                {
                                    namespaces.Add(a.Name + "=\"" + a.Value + "\"");
                                }
                            }

                            // "Autofill-INT", -EPOCH
                            // Find all autofills, dictionary with index of substring and the autofill-Int
                            // 
                            if (c.IndexOf("autofill", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                // Check for INT
                                if (c.IndexOf("autofill-INT", StringComparison.OrdinalIgnoreCase) >= 0)
                                {
                                    // Generate a random number
                                    Random rnd = new Random();
                                    int newInt = rnd.Next(1, 100000);
                                    // Replace all instances with that number
                                    c = Regex.Replace(c, "autofill-INT", newInt.ToString(), RegexOptions.IgnoreCase);
                                }

                                if (c.IndexOf("autofill-EPOCH", StringComparison.OrdinalIgnoreCase) >= 0)
                                {
                                    TimeSpan t = DateTime.UtcNow - new DateTime(1970, 1, 1);
                                    int secondsSinceEpoch = (int)t.TotalSeconds;
                                    c = Regex.Replace(c, "autofill-EPOCH", t.ToString(), RegexOptions.IgnoreCase);
                                }
                            }
                                commandXmlList.Add(c);
                        }
                        try
                        {
                            if (ValidateEgmIndex(egmIndex))
                            {
                                EgmHostList[egmIndex].Host.SendCmd(classList, commandList, commandXmlList, namespaces,
                                    editCommand.MulticastId);
                            }
                        } catch (KeyNotFoundException)
                        {
                            MessageBox.Show("EGM Host Index " + egmIndex + " not found."); return;
                        }
                        classList.Clear();
                        commandList.Clear();
                        commandXmlList.Clear();
                    }
                }
                #endregion
                #region Script - Loop
                else
                {   // loop
                    runToolStripMenuItem.Text = "Stop";
                    script = xScr;
                    LoopTimer.Enabled = true;

                    generateReport = rs.GenerateReport;
                    if (generateReport)
                    {
                        egmIndex = GetSelectedEgmIndex();
                        if (!ValidateEgmIndex(egmIndex))
                        {
                            MessageBox.Show("EGM Host Index " + egmIndex + " not found.");
                        }
                        else
                        {
                            // start collecting data for the report
                            EGM_IP = EgmHostList[egmIndex].EgmIp;
                            EGM_ID = EgmHostList[egmIndex].EgmId;
                            startTime = DateTime.Now;
                            scriptSent = script.ChildNodes[1].InnerXml.ToString();
                            scriptSentCount = 0;
                        }
                    }
                }
                #endregion
                if (mode == null)
                {
                    UpdateMru(rs.Path);
                }
            }
            rs.Close();
            rs.Dispose();
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Loads the XML schema definitions (XSDs) in memory.
        /// Instantiates the connection server that listens for EGM connection requests.
        /// Adds the classes supported to the ClassesListView.
        /// Loads into memory the response details and updates checkboxes in the responses/tree view.
        /// </summary>
        /// @Nic Herndon
        private void Init()
        {
            classesImplemented = ProtocolImplemented.Instance;
            try
            {
                classesImplemented.LoadSupportedClasses();
            }
            // If there was an error loading g2s class information, alert the user and exit.
            catch(ProtocolErrorLoadingClassesException)
            {
                var result = MessageBox.Show(
                    "The supported classes directory (\"ClassData\") could not be found. Please reinstall the simulator.", 
                    "Error loading classes", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if(result == DialogResult.OK)
                {
                    Close();
                }
            }
            if(Properties.Settings.Default.SchemaMode != null && Properties.Settings.Default.SchemaMode == "Italy")
            {
                classesImplemented.SchemaMode = SchemaMode.Italy;
                defaultToolStripMenuItem.Checked = false;
                italyToolStripMenuItem.Checked = true;
            }
            schemaList = XmlSchemaList.Instance;
            schemaList.SetSchemaMode((int)classesImplemented.SchemaMode);

            // display the first error code in the the combo box (g2sAck tab)
            g2sAckComboBox1.SelectedIndex = 0;
            // remove or not messages older than 5 minutes
            CleanUpTimer.Enabled = CleanUpCheckBox.Checked;
            if(!Int32.TryParse(ServerPortTextBox.Text, out portNumber))
            {
                portNumber = 21777;
            }
            server = new HttpServer(this, portNumber);
            UpdateClassListView();

            // Load responses implemented
            var rootTreeNode = treeViewResponses.AddTreeNode(treeViewResponses.Nodes, "all", 0, 
                classesImplemented.All.SendResponses ? CheckBoxState.Checked : CheckBoxState.Unchecked);
            foreach (var currClass in classesImplemented.ClassesInCurrentMode())
            {
                if(currClass.HasResponses())
                {
                    var clsTreeNode = treeViewResponses.AddTreeNode(rootTreeNode.Nodes, currClass.Name, 0, 
                        currClass.SendResponses ? CheckBoxState.Checked : CheckBoxState.Unchecked);
                    foreach (var resp in classesImplemented.ResponsesInCurrentMode(currClass.Name))
                    {
                        treeViewResponses.AddTreeNode(clsTreeNode.Nodes, String.Format("{0}:{1} - {0}:{2}", resp.Namespace, resp.EgmRequest, resp.Name), 0, 
                            (resp.SendResponse && !String.IsNullOrEmpty(resp.ResponseXml)) ? CheckBoxState.Checked : CheckBoxState.Unchecked);
                    }
                }
            }
            treeViewResponses.Nodes[0].Nodes[0].EnsureVisible();
            
            // Initialize Edit Command and Edit Response forms
            editCommand = new FormEditCommand();
            editCommand.EnableSaveUserXml(xmlSaveDefault);
            editResponse = new FormEditResponse();
           
            #region initialize host license dictionary

            var payload = new LicensePayload();
            if (File.Exists(payload.FileLicenses) && (new FileInfo(payload.FileLicenses)).Length > 0)
            {
                var licenseIdReader = new XmlTextReader(payload.FileLicenses);
                var licenseIdDoc = new XmlDocument();
                licenseIdDoc.Load(licenseIdReader);

                foreach(XmlNode licenseNode in licenseIdDoc.ChildNodes[1].ChildNodes.Cast<XmlNode>()
                    .Where(licenseNode => licenseNode.NodeType == XmlNodeType.Element))
                {
                    payload.LicenseIds.Add(licenseNode.Attributes["featureId"].Value,
                        licenseNode.Attributes["licenseId"].Value);
                }
                licenseIdReader.Close();
            }

            #endregion
            
            playerContextTimer.Enabled = ckbPCHeartbeat.Checked;
            validateTimerInterval(playerContextTimer, txbPCInterval);
            if(ckbPCHeartbeat.Checked)
            {
                playerContextTimer.Start();
            }

            ProgressiveTimer.Enabled = ckbSetProgValue.Checked;
            validateTimerInterval(ProgressiveTimer, txbSetProgValue);
            if(ckbSetProgValue.Checked)
            {
                ProgressiveTimer.Start();
            }

            // If SSL Security is enabled, don't let the port be changed
            ServerPortTextBox.Enabled = !Properties.Settings.Default.chkUsingSSL;
        }

        /// <summary>
        /// Check for updates to the tool.
        /// </summary>
        /// <param name="currentVersion">The current version of the tool.</param>
        private void CheckVersion(Version currentVersion)
        {
            try
            {
                const string latestVersionFile = @"\\engfile6\Transfer\PublicDrop\G2S_Host_Simulator\version.txt";

                // Only check if the user allows it and the files exist.
                if(Properties.Settings.Default.AskForUpdate && File.Exists(latestVersionFile))
                {
                    // Open the latest version file.
                    using(var sr = new StreamReader(latestVersionFile))
                    {
                        var latestVersionString = sr.ReadToEnd();
                        if(!string.IsNullOrEmpty(latestVersionString))
                        {
                            var latestVersion = new Version(latestVersionString);
                            // If the current version is out of date, prompt the user to update.
                            if(latestVersion > currentVersion)
                            {
                                var updateNotice = new UpdateAvailable(latestVersion);
                                updateNotice.ShowDialog();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + "\n" + ex.StackTrace, true);
            }
        }

        delegate void AddRemoveToConnectedEgMsListViewDelegate(int egmHostIndex, Operation op);
        /// <summary>
        /// Adds/removes an EGM to/from 'Connected EGMs' list in a thread safe way.
        /// In the latter case clear the messages, events, and errors lists.
        /// </summary>
        /// (For a detailed example consult the Visual Studio 2005 Documentation - How to: Make Thread-Safe Calls to Windows Forms Controls)
        /// @Nic Herndon
        /// <param name="egmHostIndex">Index of the EGM</param>
        /// <param name="op">operation.add/remove to add/remove the EGM to/from 'Connected EGMs' list</param>
        private void AddRemoveToConnectedEgMsListView(int egmHostIndex, Operation op)
        {
            if (ConnectedEGMsListView.InvokeRequired) 
            {   // the calling thread is different from the thread that created the ConnectedEGMsListView
                // create a delegate and call AddRemoveToConnectedEGMsListView asynchronously
                AddRemoveToConnectedEgMsListViewDelegate d = AddRemoveToConnectedEgMsListView;
                Invoke(d, new object[] { egmHostIndex, op });
            }
            else 
            {   // the calling thread is the same as the thread that created the ConnectedEGMsListView
                ConnectedEGMsListView.BeginUpdate();
                switch (op) 
                {
                    case Operation.Add:
                        ListViewItem lvi = new ListViewItem(egmHostIndex.ToString());
                        lvi.SubItems.Add(EgmHostList[egmHostIndex].EgmId);
                        lvi.SubItems.Add(EgmHostList[egmHostIndex].EgmIp);
                        lvi.SubItems.Add(EgmHostList[egmHostIndex].HostId);
                        lvi.SubItems.Add(EgmHostList[egmHostIndex].DateConnected);
                        for (int i = 0; i < ConnectedEGMsListView.Items.Count; i++) 
                        {
                            if (ConnectedEGMsListView.Items[i].SubItems[(int)ColumnIndex.Conn_Index].Text == egmHostIndex.ToString())
                            {
                                ConnectedEGMsListView.Items.RemoveAt(i);
                                ConnectedEGMsListView.Items.Insert(i, lvi);
                                ConnectedEGMsListView.EndUpdate();
                                return;
                            }
                        }
                        ConnectedEGMsListView.Items.Add(lvi);
                        break;
                    case Operation.Remove:
                        for (int i = 0; i < ConnectedEGMsListView.Items.Count; i++) 
                        {
                            if (ConnectedEGMsListView.Items[i].SubItems[(int)ColumnIndex.Conn_Index].Text == egmHostIndex.ToString())
                            {
                                server.RemoveEgm(EgmHostList[egmHostIndex].EgmIp, EgmHostList[egmHostIndex].HostId, EgmHostList[egmHostIndex].EgmId);
                                EgmHostList[egmHostIndex].Dispose();
                                EgmHostList[egmHostIndex] = null;
                                ConnectedEGMsListView.Items.RemoveAt(i);
                                break;
                            }
                        }
                        break;
                }
                ConnectedEGMsListView.EndUpdate();

                // If no EGMs are selected, select the first EGM in the list if there are any EGMs in the list
                if(ConnectedEGMsListView.SelectedItems.Count == 0 && ConnectedEGMsListView.Items.Count > 0)
                {
                    ConnectedEGMsListView.Items[0].Selected = true;
                }
            }
        }

        delegate void ClearG2SMessagesListViewDelegate();
        /// <summary>
        /// Deletes all messages from the Events list.
        /// </summary>
        private void ClearG2SMessagesListView()
        {
            if(G2SMessagesListView.InvokeRequired)
            {
                ClearG2SMessagesListViewDelegate d = ClearG2SMessagesListView;
                Invoke(d);
            }
            else
            {
                G2SMessagesListView.BeginUpdate();
                G2SMessagesListView.Items.Clear();
                G2SMessagesListView.EndUpdate();
                int egmIndex = GetSelectedEgmIndex();
                if(ValidateEgmIndex(egmIndex))
                {
                    EgmHostList[egmIndex].RemoveMessage(LvName.G2S);
                }
                GC.Collect();
            }
        }

        delegate void ClearEventsListViewDelegate();
        /// <summary>
        /// Deletes all messages from the Events list.
        /// </summary>
        private void ClearEventsListView()
        {
            if(EventsListView.InvokeRequired)
            {
                ClearEventsListViewDelegate d = ClearEventsListView;
                Invoke(d);
            }
            else
            {
                EventsListView.BeginUpdate();
                EventsListView.Items.Clear();
                EventsListView.EndUpdate();
                int egmIndex = GetSelectedEgmIndex();
                if(ValidateEgmIndex(egmIndex))
                {
                    EgmHostList[egmIndex].RemoveMessage(LvName.Events);
                }
            }
        }

        delegate void ClearErrorsListViewDelegate();
        /// <summary>
        /// Deletes all messages from the Errors list.
        /// </summary>
        private void ClearErrorsListView()
        {
            if(ErrorsListView.InvokeRequired)
            {
                ClearErrorsListViewDelegate d = ClearErrorsListView;
                Invoke(d);
            }
            else
            {
                ErrorsListView.BeginUpdate();
                ErrorsListView.Items.Clear();
                ErrorsListView.EndUpdate();
                int egmIndex = GetSelectedEgmIndex();
                if(ValidateEgmIndex(egmIndex))
                {
                    EgmHostList[egmIndex].RemoveMessage(LvName.Errors);
                }
            }
        }

        /// <summary>
        /// Get the current deviceIds for the currently selected EGM.
        /// </summary>
        /// <returns>Dictionary of deviceIds for the current EGM.</returns>
        private Dictionary<string, string[]> GetCurrentDeviceIds()
        {
            var result = new Dictionary<string, string[]>();
            var egmIndex = GetSelectedEgmIndex();
            if(ValidateEgmIndex(egmIndex) && EgmHostList[egmIndex].Host.ClassIds != null)
            {
                result = EgmHostList[egmIndex].Host.ClassIds;
            }
            return result;
        }

        /// <summary>
        /// Displays the class IDs for the newly selected egm. For the devices with multiple IDs, it sets the ID background to a darker blue
        /// and adds a tool tip to the device to indicate that it has multiple IDs.
        /// </summary>
        /// @Nic Herndon
        private void UpdateClassIds() 
        {
            var egmIndex = GetSelectedEgmIndex();
            if(!ValidateEgmIndex(egmIndex))
            {
                return;
            }

            // Update classes if necessary
            if(boolHideClasses && EgmHostList[egmIndex].Host.DescriptorList != null)
            {
                UpdateClassListView();
            }

            foreach (ListViewItem lvi in ClassesListView.Items)
            {
                var classItem = lvi.SubItems[(int)ColumnIndex.Class_Name];
                var deviceIds = GetCurrentDeviceIds();

                // If the class is supported, set the text color to black; if not, set the text color to gray
                classItem.ForeColor = classesImplemented[classItem.Text].Supported ? Color.Black : Color.Gray;

                lvi.UseItemStyleForSubItems = false;
                // Check if a device id for this class was selected before; if so, reselect it
                if(EgmHostList[egmIndex].Host.SelectedClassId != null &&
                   EgmHostList[egmIndex].Host.SelectedClassId.ContainsKey(classItem.Text))
                {
                    lvi.SubItems[(int)ColumnIndex.Class_Id].Text =
                        EgmHostList[egmIndex].Host.SelectedClassId[classItem.Text];
                }

                // Populate the device ids with text or a dropdown.
                if(deviceIds.ContainsKey(classItem.Text) && deviceIds[classItem.Text].Length > 1)
                {
                    lvi.SubItems[(int)ColumnIndex.Class_Id].BackColor = Color.PaleTurquoise;
                    lvi.ToolTipText = "Device with multiple IDs.\n\nChange the device ID by clicking in the ID column\nand selecting a different ID from the list.";
                }
                else 
                {
                    lvi.SubItems[(int)ColumnIndex.Class_Id].BackColor = Color.LightCyan;
                    lvi.ToolTipText = null;
                }

                // If a class was selected before, select it again
                if(ClassesListView.SelectedItems.ContainsKey(classItem.Text))
                {
                    lvi.Selected = true;
                }
            }

        }

        /// <summary>
        /// Updates the commands displayed in the Commands list when the selection changes in Classes list to display only
        /// the commands for the selected class and enables/disables the Send Command button.
        /// </summary>
        /// @ Nic Herndon
        private void ClassesListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ClassesListView.SelectedItems.Count > 0)
            {
                CommandsListView.BeginUpdate();
                CommandsListView.Items.Clear();
                if(classesImplemented.ContainsKey(ClassesListView.SelectedItems[0].Text))
                {
                    foreach(var cmd in classesImplemented.GetClassRequestNames(ClassesListView.SelectedItems[0].Text))
                    {
                        ListViewItem lvi = new ListViewItem(cmd);
                        switch(cmd)
                        {
                            case "setOptionChange":
                                lvi.ToolTipText =
                                    "If the host has received optionList from the EGM a custom command editor will be displayed to edit this command. Otherwise, the regular command editor will be displayed.";
                                lvi.BackColor = Color.PaleTurquoise;
                                break;
                            case "setCommChange":
                                lvi.ToolTipText =
                                    "If the host has received communications.descriptorList and commConfig.commHostList from the EGM a custom command editor can be displayed to edit this command. Otherwise, the regular command editor will be displayed.";
                                lvi.BackColor = Color.PaleTurquoise;
                                break;
                            default:
                                lvi.ToolTipText = null;
                                lvi.BackColor = Color.LightCyan;
                                break;
                        }
                        CommandsListView.Items.Add(lvi);
                    }
                }
                CommandsListView.Sort();
                CommandsListView.Items[0].Selected = true;
                CommandsListView.EndUpdate();
            }
            else
            {
                CommandsListView.Items.Clear();
            }
            // enable/disable the Send Command button
            SendButtonsStates();
        }

        /// <summary>
        /// Enables/disables the two send buttons. Displays the messages, events, and errors for the selected EGM.
        /// </summary>
        /// @ Nic Herndon
        private void ConnectedEGMsListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            SendButtonsStates();
            try
            {
                if (ConnectedEGMsListView.SelectedItems.Count == 1)
                { 
                    int egmIndex = GetSelectedEgmIndex();
                    if(!ValidateEgmIndex(egmIndex))
                    {
                        return;
                    }

                    UpdateClassListView();
                    UpdateClassIds();
                    
                    // Display G2S Messages
                    FilterTransactions();
                    
                    EventsListView.BeginUpdate();
                    EventsListView.Items.Clear();
                    EventsListView.Items.AddRange(EgmHostList[egmIndex].GetAllMesssages(LvName.Events).ToArray());
                    EventsListView.EndUpdate();
                    EventsListView.Refresh();

                    ErrorsListView.BeginUpdate();
                    ErrorsListView.Items.Clear();
                    ErrorsListView.Items.AddRange(EgmHostList[egmIndex].GetAllMesssages(LvName.Errors).ToArray());
                    ErrorsListView.EndUpdate();
                    ErrorsListView.Refresh();
                }
                else
                {
                    foreach (ListViewItem lvi in ClassesListView.Items)
                    {
                        lvi.SubItems[(int)ColumnIndex.Class_Id].Text = "";
                        lvi.SubItems[(int)ColumnIndex.Class_Id].BackColor = Color.LightCyan;
                    }

                    G2SMessagesListView.BeginUpdate();
                    G2SMessagesListView.Items.Clear();
                    G2SMessagesListView.EndUpdate();

                    EventsListView.BeginUpdate();
                    EventsListView.Items.Clear();
                    EventsListView.EndUpdate();

                    ErrorsListView.BeginUpdate();
                    ErrorsListView.Items.Clear();
                    ErrorsListView.EndUpdate();
                }
            }
            catch (Exception) { }
        }

        /// <summary>
        /// Enables/disables the Send Command button if the user selected a command from the Commands list or not.
        /// </summary>
        private void CommandsListView_SelectedIndexChanged(object sender, EventArgs e) 
        {
            SendButtonsStates();
        }

        /// <summary>
        /// Sends the command or prompts the user for attribute values if an EGM and a class are selected.
        /// </summary>
        /// @Nic Herndon
        private void CommandsListView_DoubleClick(object sender, EventArgs e) 
        {
            if(SendCommandButton.Enabled)
            {
                SendCommandButton_Click(sender, e);
            }
        }

        /// <summary>
        /// Searches recursivelly for the response in the treeview. If it finds the response it returns a reference to its node, null otherwise.
        /// </summary>
        /// <param name="response">Response name as listed in the responses treeview.</param>
        /// <param name="node">Parent tree node.</param>
        /// <returns>Reference to the tree node.</returns>
        private static TreeNode FindTreeNode(string response, TreeNode node)
        {
            return node.Text == response 
                ? node 
                : (node.Nodes.Cast<TreeNode>().Select(n => FindTreeNode(response, n)).FirstOrDefault(tmp => tmp != null));
        }

        /// <summary>
        /// Enables/disables the timer that removes the messages older than 5 minutes.
        /// </summary>
        /// @ Nic Herndon
        private void CleanUpCheckBox_CheckedChanged(object sender, EventArgs e) 
        {
            CleanUpTimer.Enabled = CleanUpCheckBox.Checked;
        }

        /// <summary>
        /// Saves the settings to '%USERPROFILE%\Local Settings\Application Data\International_Game_Techno' folder.
        /// </summary>
        /// @ Nic Herndon
        private void G2SHostSimMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.colWidthConnectedEGMs0 = ConnectedEGMsListView.Columns[0].Width;
            Properties.Settings.Default.colWidthConnectedEGMs1 = ConnectedEGMsListView.Columns[1].Width;
            Properties.Settings.Default.colWidthConnectedEGMs2 = ConnectedEGMsListView.Columns[2].Width;
            Properties.Settings.Default.colWidthConnectedEGMs3 = ConnectedEGMsListView.Columns[3].Width;
            Properties.Settings.Default.colWidthConnectedEGMs4 = ConnectedEGMsListView.Columns[4].Width;
            Properties.Settings.Default.colWidthClasses0 = ClassesListView.Columns[0].Width;
            Properties.Settings.Default.colWidthClasses1 = ClassesListView.Columns[1].Width;
            Properties.Settings.Default.colWidthListView0 = G2SMessagesListView.Columns[0].Width;
            Properties.Settings.Default.colWidthListView1 = G2SMessagesListView.Columns[1].Width;
            Properties.Settings.Default.colWidthListView2 = G2SMessagesListView.Columns[2].Width;
            Properties.Settings.Default.colWidthListView3 = G2SMessagesListView.Columns[3].Width;
            Properties.Settings.Default.colWidthListView4 = G2SMessagesListView.Columns[4].Width;
            Properties.Settings.Default.colWidthListView5 = G2SMessagesListView.Columns[5].Width;
            Properties.Settings.Default.colWidthListView6 = G2SMessagesListView.Columns[6].Width;
            Properties.Settings.Default.colWidthEventsListView0 = EventsListView.Columns[0].Width;
            Properties.Settings.Default.colWidthEventsListView1 = EventsListView.Columns[1].Width;
            Properties.Settings.Default.colWidthEventsListView2 = EventsListView.Columns[2].Width;
            Properties.Settings.Default.colWidthEventsListView3 = EventsListView.Columns[3].Width;
            Properties.Settings.Default.colWidthEventsListView4 = EventsListView.Columns[4].Width;
            Properties.Settings.Default.colWidthEventsListView5 = EventsListView.Columns[5].Width;
            Properties.Settings.Default.colWidthEventsListView6 = EventsListView.Columns[6].Width;
            Properties.Settings.Default.colWidthErrorsListView0 = ErrorsListView.Columns[0].Width;
            Properties.Settings.Default.colWidthErrorsListView1 = ErrorsListView.Columns[1].Width;
            Properties.Settings.Default.colWidthErrorsListView2 = ErrorsListView.Columns[2].Width;
            Properties.Settings.Default.colWidthErrorsListView3 = ErrorsListView.Columns[3].Width;
            Properties.Settings.Default.MRU = new StringCollection();
            if ((mruList.Count > 0))
            {
                Properties.Settings.Default.MRU.AddRange(mruList.ToArray());
            }
            Properties.Settings.Default.queueSize = InboundQueueSize;
            Properties.Settings.Default.ckbHideClasses = boolHideClasses;
            Properties.Settings.Default.chkXmlSaveDefault = xmlSaveDefault;
            if(WindowState == FormWindowState.Normal || WindowState == FormWindowState.Maximized)
            {
                Properties.Settings.Default.Save();
            }
        }
    
        /// <summary>
        /// If the command has attributes and/or elements (except idReader.setIdValidation) it prompts the user to graphically edit the command.
        /// Otherwise, it sends the command to the EGM.
        /// </summary>
        private void SendCommandButton_Click(object sender, EventArgs e) 
        {
            List<string> Cls = new List<string>(), 
                Cmd = new List<string>(), 
                Command = new List<string>();
            int egmIndex = GetSelectedEgmIndex();
            if(!ValidateEgmIndex(egmIndex))
            {
                return;
            }

            #region Special case: optionConfig.setOptionChange
            // if the user tries to send optionConfig.setOptionChange command after the host previously received optionConfig.optionList
            // then display the OptionConfigForm that prompts the user to graphically modify the request
            if (ClassesListView.SelectedItems[0].SubItems[(int)ColumnIndex.Class_Name].Text == "optionConfig"
                && CommandsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Class_Name].Text == "setOptionChange"
                && EgmHostList[egmIndex].Host.OptionList != null)
            {
                var ocf = new optionConfig.MainFormOptionConfig(EgmHostList[egmIndex].Host.OptionList);
                
                if (ocf.ShowDialog() == DialogResult.OK)
                {
                    Cls.Add(ClassesListView.SelectedItems[0].SubItems[(int)ColumnIndex.Class_Name].Text);
                    Cmd.Add(CommandsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Command_Name].Text);
                    Command.Add(ocf.cmd);
                    EgmHostList[egmIndex].Host.SendCmd(Cls, Cmd, Command, 
                        new List<string>(new string[] {"xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\""}), editCommand.MulticastId);
                }
                ocf.Close();
                ocf.Dispose();

                AddAnalytics("Send Command", "setOptionChange");
            }
            #endregion

            #region Special case: commConfig.setCommChange
            // if the user tries to send commConfig.setCommChange command after the host previously received communications.descriptorList
            // and commConfig.commHostList then display the FormSetCommChange1 that prompts the user to graphically modify the request
            else if (ClassesListView.SelectedItems[0].SubItems[(int)ColumnIndex.Class_Name].Text == "commConfig"
                && CommandsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Class_Name].Text == "setCommChange"
                && EgmHostList[egmIndex].Host.DescriptorList != null
                && EgmHostList[egmIndex].Host.CommHostList != null)
            {
                if (MessageBox.Show("Use the custom command editor for commConfig.setCommChange?", "Select command editor", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    try
                    {
                        var scc = new FormSetCommChange1(EgmHostList[egmIndex].Host.CommHostList);
                        if (scc.ShowDialog() == DialogResult.OK)
                        {
                            Cls.Add(ClassesListView.SelectedItems[0].SubItems[(int)ColumnIndex.Class_Name].Text);
                            Cmd.Add(CommandsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Command_Name].Text);
                            Command.Add(scc.Cmd);
                            EgmHostList[egmIndex].Host.SendCmd(Cls, Cmd, Command, 
                                new List<string>(new string[] { "xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"" }), editCommand.MulticastId);
                        }
                        scc.Close();
                        scc.Dispose();

                        AddAnalytics("Send Command", "setCommChange");
                    }
                    catch (Exception exceptionCommChange)
                    {
                        MessageBox.Show("An error occurred.\r\n\r\n"
                            + "This may be caused by an outdated commConfig.getCommHostList or communications.getDescriptorList.\r\n\r\n"
                            + "If you still see this error with current data, please press CTRL-C while this error window is in focus, paste into an "
                            + "email, and send the information to the G2S Host Simulator owner, found in the Help > About information.\r\n\r\n" 
                            + exceptionCommChange.Message + "\r\n" + exceptionCommChange.StackTrace, 
                            "Set Comm Change error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                else
                {
                    editCommand.SetCommand(ClassesListView.SelectedItems[0].SubItems[(int)ColumnIndex.Class_Name].Text, 
                        CommandsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Command_Name].Text);
                    if (editCommand.ShowDialog() == DialogResult.OK)
                    {
                        if (editCommand.Raw)
                        {
                            if (editCommand.XCmd != null)
                                EgmHostList[egmIndex].Host.sendRaw(editCommand.XCmd);
                        }
                        else
                        {
                            string tmp = editCommand.XCmd;
                            Cls.Add(StripNamespaces(tmp.Substring(0, tmp.IndexOf("<", 1)), "<", ":").Replace(">", ""));
                            tmp = tmp.Substring(tmp.IndexOf("<", 1));
                            tmp = tmp.Substring(0, tmp.IndexOf(">"));
                            tmp = (tmp.IndexOf(" ") > 0) ? StripNamespaces(tmp.Substring(0, tmp.IndexOf(" ")), "<", ":") : StripNamespaces(tmp, "<", ":");
                            Cmd.Add(tmp);
                            Command.Add(editCommand.XCmd);
                            EgmHostList[egmIndex].Host.SendCmd(Cls, Cmd, Command, new List<string>(new string[] { "xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"" }), editCommand.MulticastId);
                        }
                    }
                }
            }
            #endregion

            #region Special case: noteAcceptorMulticast.getNoteAcceptorStatus
            //if the user tries to send "noteAcceptor.getNoteAcceptorStatus" command via multicast
            else if (ClassesListView.SelectedItems[0].SubItems[(int)ColumnIndex.Class_Name].Text.Contains("Multicast")
                && CommandsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Command_Name].Text.Contains("getNoteAcceptorStatus")) 
            {
                editCommand.SetCommand(ClassesListView.SelectedItems[0].SubItems[(int)ColumnIndex.Class_Name].Text,
                        CommandsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Command_Name].Text);
                if(editCommand.ShowDialog() == DialogResult.OK)
                {
                    Cls.Add("noteAcceptorMulticast");
                    Cmd.Add("getNoteAcceptorStatus");
                    Command.Add(editCommand.XCmd);
                    EgmHostList[egmIndex].Host.SendCmd(Cls, Cmd, Command, editCommand.CmdNamespaces,
                        editCommand.MulticastId);
                }
            }
            #endregion

            #region General case
            else
            {
                #region gamePlay.setActiveDenoms if gamePlayDenomsMenuItem.Checked
                // Send list of active denoms if command is gamePlay.setActiveDenoms and denoms are available
                if(getGamePlayDenomsToolStripMenuItem.Checked &&
                   CommandsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Command_Name].Text == "setActiveDenoms")
                {
                    string[] gameDenoms = EgmHostList[egmIndex].Host.GetGamePlayDeviceDenoms();
                    if(gameDenoms != null)
                    {
                        XmlDocument xmlDenomDoc = new XmlDocument();
                        XmlElement xmlClass = xmlDenomDoc.CreateElement("gamePlay");
                        XmlElement xmlCommand = xmlDenomDoc.CreateElement("setActiveDenoms");
                        foreach(string denom in gameDenoms)
                        {
                            XmlElement xmlActiveDenom = xmlDenomDoc.CreateElement("activeDenom");
                            xmlActiveDenom.SetAttribute("denomId", denom);
                            xmlCommand.AppendChild(xmlActiveDenom);
                        }
                        xmlClass.AppendChild(xmlCommand);
                        xmlDenomDoc.AppendChild(xmlClass);
                        editCommand.SetCommand(xmlDenomDoc.FirstChild);
                    }
                }
                    #endregion gamePlay.setActiveDenoms if gamePlayDenomsMenuItem.Checked

                else
                {
                    editCommand.SetCommand(ClassesListView.SelectedItems[0].SubItems[(int)ColumnIndex.Class_Name].Text, 
                        CommandsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Command_Name].Text);
                }
                
                // if the command has no attributes and no child elements then send the command
                if (editCommand.SimpleCommand)
                {
                    Cls.Add(ClassesListView.SelectedItems[0].SubItems[(int)ColumnIndex.Class_Name].Text);
                    Cmd.Add(CommandsListView.SelectedItems[0].SubItems[(int)ColumnIndex.Command_Name].Text);
                    Command.Add(editCommand.XCmd);
                    EgmHostList[egmIndex].Host.SendCmd(Cls, Cmd, Command, editCommand.CmdNamespaces, editCommand.MulticastId);

                    AddAnalytics("Send Command", "Simple command");
                }
                // if the command has attributes and/or child elements then display the FormEditCommand that prompts the user to graphically modify the request
                else if(editCommand.ShowDialog() == DialogResult.OK)
                {
                    if(editCommand.Raw)
                    {
                        if(editCommand.XCmd != null)
                        {
                            EgmHostList[egmIndex].Host.sendRaw(editCommand.XCmd);

                            AddAnalytics("Send Command", "Raw command");
                        }
                    }
                    else
                    {
                        string tmp = editCommand.XCmd;
                        Cls.Add(
                            StripNamespaces(tmp.Substring(0, tmp.IndexOf("<", 1)), "<", ":")
                                .Replace(">", "")
                                .Replace(" ", ""));
                        tmp = tmp.Substring(tmp.IndexOf("<", 1));
                        tmp = tmp.Substring(0, tmp.IndexOf(">"));
                        tmp = (tmp.IndexOf(" ") > 0)
                            ? StripNamespaces(tmp.Substring(0, tmp.IndexOf(" ")), "<", ":")
                            : StripNamespaces(tmp, "<", ":");
                        Cmd.Add(tmp);
                        Command.Add(editCommand.XCmd);
                        EgmHostList[egmIndex].Host.SendCmd(Cls, Cmd, Command, editCommand.CmdNamespaces,
                            editCommand.MulticastId);

                        AddAnalytics("Send Command", "Standard command");
                    }
                }
            }
            #endregion
        }

        /// <summary>
        /// Prompts the user to edit a raw XML command and sends the command to the EGM.
        /// </summary>
        /// @Nic Herndon
        private void SendRawXMLButton_Click(object sender, EventArgs e)
        {
            var ecf = new EditCommandForm();
            if (ecf.ShowDialog() == DialogResult.OK) 
            {
                int egmIndex = GetSelectedEgmIndex();
                switch (ecf.MessageFormat)
                {
                    case "radioButtonClassCommandXML":
                        EgmHostList[egmIndex].Host.sendRaw(ecf.Cmd);
                        break;
                    case "radioButtonG2SAckSOAP":
                        EgmHostList[egmIndex].Host.SendRawG2SAck(ecf.Cmd);
                        break;
                    case "radioButtonClassCommandSOAP":
                        EgmHostList[egmIndex].Host.SendRawSoapClassCommand(ecf.Cmd);
                        break;
                }
            }
            ecf.Close();
            ecf.Dispose();

            AddAnalytics("Send Command", "Raw command");
        }


        /// <summary>
        /// Deletes all the messages from the Transactions, Events, or Errors list.
        /// </summary>
        private void deleteAllMessagesToolStripMenuItem_Click(object sender, EventArgs e) 
        {
            if(G2SMessagesListView.ContainsFocus)
            {
                ClearG2SMessagesListView();
            }
            else if(ErrorsListView.ContainsFocus)
            {
                ClearErrorsListView();
            }
            else
            {
                ClearEventsListView();
            }
        }


        /// <summary>
        /// Displays the selected message(s) from the Transactions, Events, or Errors list.
        /// </summary>
        private void viewSelectedMessagesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(G2SMessagesListView.ContainsFocus)
            {
                ShowListViewMessages(G2SMessagesListView, LvName.G2S);
            }
            else if(ErrorsListView.ContainsFocus)
            {
                ShowListViewMessages(ErrorsListView, LvName.Errors);
            }
            else
            {
                ShowListViewMessages(EventsListView, LvName.Events);
            }
        }


        /// <summary>
        /// Displays the selected message from Transactions list.
        /// </summary>
        /// @Nic Herndon
        private void G2SMessagesListView_DoubleClick(object sender, EventArgs e)
        {
            ShowListViewMessages(G2SMessagesListView, LvName.G2S);
        }


        /// <summary>
        /// Displays the selected event from the Events list.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EventsListView_DoubleClick(object sender, EventArgs e) {
            ShowListViewMessages(EventsListView, LvName.Events);
        }

        /// <summary>
        /// Displays the selected error from Errors list
        /// </summary>
        /// @Nic Herndon
        private void ErrorsListView_DoubleClick(object sender, EventArgs e)
        {
            ShowListViewMessages(ErrorsListView, LvName.Errors);
        }

        /// <summary>
        /// Display the previous or next message contents.
        /// </summary>
        /// <param name="direction">Previous or next.</param>
        /// <param name="callingLv">G2S messages, events, or errors.</param>
        /// <param name="lvSelected">The selected ListViewItem.</param>
        /// <returns>A tuple with the message and flags for previous and next messages.</returns>
        private Tuple<List<string>, bool, bool> DisplayMsgPrevNext(string direction, LvName callingLv, ListView lvSelected)
        {
            var tuple = new Tuple<List<string>, bool, bool> (new List<string>(), false, false);
            if (lvSelected.SelectedItems.Count > 0)
            {
                int index = 0;
                bool proceed = false;

                // Set up the index and decide whether there is a previous item to show
                if (direction == "previous")
                {
                    index = lvSelected.SelectedIndices[0] - 1;
                    if(index >= 0)
                    {
                        proceed = true;
                    }
                }
                // Set up the index and decide whether there is a next item to show
                else if (direction == "next")
                {
                    index = lvSelected.SelectedIndices[lvSelected.SelectedIndices.Count - 1] + 1;
                    if(index <= lvSelected.Items.Count)
                    {
                        proceed = true;
                    }
                }

                // Show the next item if it's available
                if (proceed)
                {
                    lvSelected.SelectedItems.Clear();
                    lvSelected.Items[index].Selected = true;
                    lvSelected.SelectedItems[0].EnsureVisible();
                    if(direction == "previous")
                    {
                        lvSelected.Update();
                    }
                    else if(direction == "next")
                    {
                        lvSelected.Refresh();
                    }

                    //ShowListViewMessages(lvSelected, callingLV);
                    List<string> sMsgs = GetListMessagesToDisplay(lvSelected, callingLv);
                    bool prevBtn = (lvSelected.SelectedIndices[0] - 1 < 0);
                    bool nextBtn = (lvSelected.SelectedIndices[0] + 1 >= lvSelected.Items.Count);
                    return new Tuple<List<string>, bool, bool>(sMsgs, prevBtn, nextBtn);
                }
            }
            // Return blank tuple
            return tuple;
        }

        /// <summary>
        /// Get the list of mesages to display.
        /// </summary>
        /// <param name="selectedLv">The selected ListViewItem</param>
        /// <param name="callingLv">G2S messages, events, or errors.</param>
        /// <returns>The list of messages.</returns>
        private List<string> GetListMessagesToDisplay(ListView selectedLv, LvName callingLv)
        {
            int egmIndex = GetSelectedEgmIndex();
            var sMsgs = new List<string>();

            if (ValidateEgmIndex(egmIndex))
            {
                sMsgs.AddRange(from ListViewItem lviCollection in selectedLv.SelectedItems 
                               select EgmHostList[egmIndex].GetTag(callingLv, lviCollection));
            }
            return sMsgs;
        }
        
        /// <summary>
        /// Show the selected messages from the incoming list view.
        /// </summary>
        private void ShowListViewMessages(ListView selectedLv, LvName callingLv)
        {
            if (selectedLv.SelectedItems.Count != 0)
            {
                var dmf = new DisplayMessageForm(GetListMessagesToDisplay(selectedLv, callingLv), this, callingLv);
                if(selectedLv.SelectedIndices[0] - 1 < 0)
                {
                    dmf.PrevButtonDisabled(true);
                }
                if(selectedLv.SelectedIndices[0] + 1 >= selectedLv.Items.Count)
                {
                    dmf.NextButtonDisabled(true);
                }
                dmf.Show();
            }
        }

        /// <summary>
        /// Hides the combo box that displays a list of device IDs in the Classes list when the user has selected an ID from it.
        /// </summary>
        /// @Nic Herndon
        private void cmbBox_SelectedValueChanged(object sender, EventArgs e) 
        {
            cmbBox.Visible = false;
        }

        /// <summary>
        /// Updates the class ID in Classes list when the user selected one from the combo box.
        /// </summary>
        /// @Nic Herndon
        private void cmbBox_Leave(object sender, EventArgs e)
        {
            int egmIndex = GetSelectedEgmIndex();
            if(!ValidateEgmIndex(egmIndex))
            {
                return;
            }

            lvItem.SubItems[(int)ColumnIndex.Class_Id].Text = cmbBox.Text; // set id = cmbBox.Text
            EgmHostList[egmIndex].Host.SelectedClassId[lvItem.SubItems[(int)ColumnIndex.Class_Name].Text] = cmbBox.Text;
            cmbBox.Visible = false;
        }

        /// <summary>
        /// Captures the Esc and Enter keys when the combo box is shown.
        /// For the former it leaves the ID value unchanged and for the latter it updates the Id value.
        /// </summary>
        /// @Nic Herndon
        private void cmbBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            switch (e.KeyChar)
            {
                case (char)(int)Keys.Escape:
                    // Reset the original text value, and then hide the ComboBox.
                    cmbBox.Text = lvItem.SubItems[(int)ColumnIndex.Class_Id].Text;
                    cmbBox.Visible = false;
                    break;
                case (char)(int)Keys.Enter:
                    // Hide the ComboBox.
                    cmbBox.Visible = false;
                    break;
            }
        }

        /// <summary>
        /// Displays the combo box if the user clicked in the ID column of Classes list and that class has more than one ID.
        /// </summary>
        /// @Nic Herndon
        private void ClassesListView_MouseUp(object sender, MouseEventArgs e)
        {
            var classIds = GetCurrentDeviceIds();

            // get the item on the row that is clicked
            lvItem = ClassesListView.GetItemAt(e.X, e.Y);

            // if an item is selected and the Id subitem is clicked
            if (lvItem != null && e.X > ClassesListView.Columns[0].Width && e.X < ClassesListView.Columns[0].Width + ClassesListView.Columns[1].Width)
            {
                // if an EGM is selected in the Connected EGMs list and the class for the selected EGM has multiple IDs
                if (classIds.Count > 0
                    && (classIds[lvItem.SubItems[(int)ColumnIndex.Class_Name].Text] != null)
                    && (classIds[lvItem.SubItems[(int)ColumnIndex.Class_Name].Text].Length > 1)) 
                {
                    // set the size and the location of the combo box
                    cmbBox.Size = new Size(ClassesListView.Columns[(int)ColumnIndex.Class_Id].Width, lvItem.Bounds.Bottom - lvItem.Bounds.Top);
                    cmbBox.DropDownWidth = ClassesListView.Columns[(int)ColumnIndex.Class_Id].Width;
                    cmbBox.Location = new Point(ClassesListView.Columns[(int)ColumnIndex.Class_Name].Width + ClassesListView.Left + 2, lvItem.Bounds.Y + ClassesListView.Top);

                    // copy the current subitem value
                    var text = lvItem.SubItems[(int)ColumnIndex.Class_Id].Text;
                    cmbBox.Items.Clear();
                    foreach (var id in classIds[lvItem.SubItems[(int)ColumnIndex.Class_Name].Text])
                    {
                        cmbBox.Items.Add(id);
                        // if gameplay info has been added, update selected text to full information
                        if(id.Contains(" ") &&
                           (text == id.Split(' ')[0] || (text.Contains(" ") && text.Split(' ')[0] == id.Split(' ')[0])))
                        {
                            text = id;
                        }
                        // Extend width if text is longer than original width
                        var checkWidth = (int)cmbBox.CreateGraphics().MeasureString(id, cmbBox.Font).Width + SystemInformation.VerticalScrollBarWidth;
                        if(cmbBox.DropDownWidth < checkWidth)
                        {
                            cmbBox.DropDownWidth = checkWidth;
                        }
                    }
                    // select the subitem value
                    cmbBox.Text = text;
                    cmbBox.Visible = true;
                    cmbBox.DroppedDown = true;
                    cmbBox.BringToFront();
                    cmbBox.Focus();
                }
            }
        }

        /// <summary>
        /// Removes messages older than 5 minutes from Transactions, Events, and Errors lists.
        /// </summary>
        /// @Nic Herndon
        private void CleanUpTimer_Tick(object sender, EventArgs e)
        {
            TimeSpan fiveMinutes = new TimeSpan(0, 5, 0);
            bool messageModified = false, 
                eventModified = false, 
                errorModified = false;
            // If not an imported EGM
            foreach(ListViewItem lvi in ConnectedEGMsListView.Items.Cast<ListViewItem>().Where(lvi => !lvi.SubItems[(int)ColumnIndex.Conn_EgmId].Text.Contains("Import")))
            {
                int egmIndex;
                if (!Int32.TryParse(lvi.SubItems[(int)ColumnIndex.Conn_Index].Text, out egmIndex))
                {
                    MessageBox.Show("Clean up timer:\nEGM Host Index could not be determined for " + lvi.SubItems[(int)ColumnIndex.Conn_Index].Text);
                    return;
                }

                if (EgmHostList[egmIndex] != null)
                {
                    #region messages
                    List<ListViewItem> tempList = EgmHostList[egmIndex].GetAllMesssages(LvName.G2S);
                    int i;
                    for (i = tempList.Count - 1; i >= 0; i--)
                    {
                        if (tempList[i].SubItems[(int)ColumnIndex.Trans_Direction].Text == "Received")
                        {
                            DateTime tempDate = toDate(tempList[i].SubItems[(int)ColumnIndex.Trans_DateTime].Text);
                            tempDate = tempDate.Add(fiveMinutes);
                            int val = DateTime.UtcNow.CompareTo(tempDate);
                            if(val > 0)
                            {
                                break;
                            }
                        }
                    }
                    if (i >= 0)
                    {
                        EgmHostList[egmIndex].RemoveMessage(LvName.G2S, 0, i);
                        messageModified = true;
                    }
                    #endregion

                    #region events
                    tempList = EgmHostList[egmIndex].GetAllMesssages(LvName.Events);
                    for (i = tempList.Count - 1; i >= 0; i--)
                    {
                        if(DateTime.UtcNow.CompareTo(toDate(tempList[i].SubItems[(int)ColumnIndex.Event_DateTime].Text).Add(fiveMinutes)) > 0)
                        {
                            break;
                        }
                    }
                    if (i >= 0)
                    {
                        EgmHostList[egmIndex].RemoveMessage(LvName.Events, 0, i);
                        eventModified = true;
                    }
                    #endregion

                    #region errors
                    tempList = EgmHostList[egmIndex].GetAllMesssages(LvName.Errors);
                    for (i = tempList.Count - 1; i >= 0; i--)
                    {
                        if(DateTime.UtcNow.CompareTo(toDate(tempList[i].SubItems[(int)ColumnIndex.Error_DateTime].Text).Add(fiveMinutes)) > 0)
                        {
                            break;
                        }
                    }
                    if (i >= 0)
                    {
                        EgmHostList[egmIndex].RemoveMessage(LvName.Errors, 0, i);
                        errorModified = true;
                    }
                    #endregion

                    tempList.Clear();

                    try
                    {
                        if(ConnectedEGMsListView.SelectedItems.Count > 0 &&
                           lvi == ConnectedEGMsListView.SelectedItems[0])
                        {
                            // update the currently selected EGM messages
                            egmIndex = GetSelectedEgmIndex();
                            if(ValidateEgmIndex(egmIndex))
                            {
                                if(messageModified)
                                {
                                    G2SMessagesListView.BeginUpdate();
                                    G2SMessagesListView.Items.Clear();
                                    G2SMessagesListView.Items.AddRange(
                                        EgmHostList[egmIndex].GetAllMesssages(LvName.G2S).ToArray());
                                    if(G2SMessagesListView.Items.Count > 0)
                                    {
                                        G2SMessagesListView.EnsureVisible(G2SMessagesListView.Items.Count - 1);
                                    }
                                    G2SMessagesListView.EndUpdate();
                                }

                                if(eventModified)
                                {
                                    EventsListView.BeginUpdate();
                                    EventsListView.Items.Clear();
                                    EventsListView.Items.AddRange(
                                        EgmHostList[egmIndex].GetAllMesssages(LvName.Events).ToArray());
                                    if(EventsListView.Items.Count > 0)
                                    {
                                        EventsListView.EnsureVisible(EventsListView.Items.Count - 1);
                                    }
                                    EventsListView.EndUpdate();
                                }

                                if(errorModified)
                                {
                                    ErrorsListView.BeginUpdate();
                                    ErrorsListView.Items.Clear();
                                    ErrorsListView.Items.AddRange(
                                        EgmHostList[egmIndex].GetAllMesssages(LvName.Errors).ToArray());
                                    if(ErrorsListView.Items.Count > 0)
                                    {
                                        ErrorsListView.EnsureVisible(ErrorsListView.Items.Count - 1);
                                    }
                                    ErrorsListView.EndUpdate();
                                }
                            }
                        }
                    }
                    catch(ArgumentOutOfRangeException exp)
                    {
                        MessageBox.Show(exp.Message + "\n\n" + exp.StackTrace);
                    }
                }
            }
        }

        /// <summary>
        /// Converts the given date string to a DateTime object.
        /// </summary>
        /// @Nic Herndon
        /// <param name="date">Date and time in yyyy-MM-ddTHH:mm:ss format</param>
        /// <returns>DateTime object that represent the date and time yyyy-MM-ddTHH:mm:ss</returns>
        private DateTime toDate(string date) 
        {
            string[] format = { "yyyy-MM-dd'T'HH:mm:ss.FFFzzz", "yyyy-MM-dd'T'HH:mm:ss.FFFZ" };
            DateTime parsedBackUtc;
            DateTime.TryParseExact(date, format, new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.AdjustToUniversal, out parsedBackUtc);
            return parsedBackUtc;
        }

        /// <summary>
        /// Creates a new script and opens it for editing.
        /// </summary>
        /// @Nic Herndon
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ScriptFormDisplay("New Script");
            AddAnalytics("Script", "New script");
        }

        /// <summary>
        /// Opens the selected script for editing.
        /// </summary>
        /// @Nic Herndon
        private void openToolStripMenuItem_Click(object sender, EventArgs e) 
        {
            ScriptFormDisplay("Open Script");
            AddAnalytics("Script", "Open script");
        }

        /// <summary>
        /// Common function to open the New or Open Script form
        /// </summary>
        /// <param name="title"></param>
        private void ScriptFormDisplay(string title)
        {
            var firstScriptForm = new FirstScriptForm(title);
            if (firstScriptForm.ShowDialog() == DialogResult.OK)
            {
                var formInteriorScript = new FormInteriorScript(title, firstScriptForm.path, firstScriptForm.description);
                formInteriorScript.ShowDialog();
                formInteriorScript.Close();
                formInteriorScript.Dispose();
            }
            firstScriptForm.Close();
            firstScriptForm.Dispose();
        }

        /// <summary>
        /// Runs the script selected by the user in 'loop' or 'run once' mode, or stops the script running in loop mode.
        /// </summary>
        /// @Nic Herndon
        private void runToolStripMenuItem_Click(object sender, EventArgs e) 
        {
            if (runToolStripMenuItem.Text == "Stop") 
            {
                runToolStripMenuItem.Text = "Run ...";
                LoopTimer.Enabled = false;
                if (generateReport) 
                {
                    // stop collecting data for the report
                    endTime = DateTime.Now;
                    generateReport = false;
                    GenerateReport("User request.");
                }
            }
            else if(ConnectedEGMsListView.SelectedIndices.Count > 0 && runToolStripMenuItem.Text == "Run ...")
            {
                runScript(null);
            }
            AddAnalytics("Script", "Run script");
        }

        /// <summary>
        /// Open form for user to select a start up script.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void startupToolStripMenuItem_Click(object sender, EventArgs e) {
            StartupScriptSelectorForm form = new StartupScriptSelectorForm();
            form.ShowDialog();
        }

        /// <summary>
        /// Adds the indicated script to the most recently used list.
        /// </summary>
        /// <param name="path">Path to the script.</param>
        private void UpdateMru(string path) 
        {
            // update MRUList
            if (!mruList.Contains(path)) 
            {
                mruList.Insert(0, path);
                if(mruList.Count > MaxMruItems)
                {
                    mruList.RemoveAt(mruList.Count - 1);
                }
            }
            else 
            {
                mruList.Remove(path);
                mruList.Insert(0, path);
            }
            AddMruItemsToScriptMenu();
        }

        /// <summary>
        /// Updates the Script menu with the MRU items.
        /// </summary>
        private void AddMruItemsToScriptMenu() 
        {
            // remove MRU items from script menu
            while(scriptToolStripMenuItem.DropDownItems.Count > 4)
            {
                scriptToolStripMenuItem.DropDownItems.RemoveAt(4);
            }
            // add tool strip separator
            if (mruList.Count > 0)
            {
                var separator = new ToolStripSeparator {Size = new Size(149, 6)};
                scriptToolStripMenuItem.DropDownItems.Add(separator);
            }
            // add MRU items to Script menu
            for (int i = 0; i < mruList.Count; i++)
            {
                var item = new ToolStripMenuItem((i + 1) + " " + mruList[i]) {Text = (i + 1) + " "};
                if(mruList[i].Length > 55)
                {
                    item.Text += mruList[i].Substring(0, 3) + "..." + mruList[i].Substring(mruList[i].Length - 49);
                }
                else
                {
                    item.Text += mruList[i];
                }
                item.Name = "MRU" + (i + 1);
                item.Size = new Size(126, 22);
                item.Tag = mruList[i];
                item.Click += MRUItem_Click;
                scriptToolStripMenuItem.DropDownItems.Add(item);
            }
        }

        /// <summary>
        /// Runs the script selected by the user in 'loop' or 'run once' mode.
        /// </summary>
        /// @Nic Herndon
        private void MRUItem_Click(object sender, EventArgs e) 
        {
            runScript((string)((ToolStripMenuItem)sender).Tag);
        }

        /// <summary>
        /// Enables/disables the Script/Run... menu option based on whether an EGM is selected/deselected.
        /// Enables/disables the MRU items based on whether an EGM is selected/deselected and whether a script is running or not.
        /// </summary>
        /// @Nic Herndon
        private void scriptToolStripMenuItem_DropDownOpening(object sender, EventArgs e) 
        {
            if (ConnectedEGMsListView.SelectedIndices.Count == 0) 
            {
                runToolStripMenuItem.Enabled = false;
                // disable MRU items
                for(int i = 4; i < scriptToolStripMenuItem.DropDownItems.Count; i++)
                {
                    scriptToolStripMenuItem.DropDownItems[i].Enabled = false;
                }
            }
            else 
            {
                runToolStripMenuItem.Enabled = true;
                // enable/disable MRU items
                for(int i = 4; i < scriptToolStripMenuItem.DropDownItems.Count; i++)
                {
                    scriptToolStripMenuItem.DropDownItems[i].Enabled = (runToolStripMenuItem.Text == "Run ...");
                }
            }
        }

        /// <summary>
        /// Sends the script messages/commands to the EGM selected in the Connected EGMs list.
        /// </summary>
        /// @Nic Herndon
        private void LoopTimer_Tick(object sender, EventArgs e) 
        {
            int egmIndex = GetSelectedEgmIndex();
            if(!ValidateEgmIndex(egmIndex))
            {
                return;
            }

            LoopTimer.Enabled = false;  // stop the timer
            List<string> classList = new List<string>(),
                commandList = new List<string>(),
                commandXmlList = new List<string>();

            try 
            {
                var namespaces = new List<string>();
                foreach (XmlNode msg in script.GetElementsByTagName("message"))
                {
                    namespaces.Clear();
                    foreach (XmlNode cmd in msg.ChildNodes) 
                    {
                        classList.Add(StripNamespaces(cmd.ChildNodes[0].Name, "", ":"));
                        commandList.Add(StripNamespaces(cmd.ChildNodes[0].ChildNodes[0].Name, "", ":"));
                        string c = cmd.ChildNodes[0].OuterXml;
                        foreach(var a in script.DocumentElement.Attributes.Cast<XmlAttribute>().Where(a => a.Name.Contains("xmlns:")))
                        {
                            c = c.Replace(a.Name + "=\"" + a.Value + "\"", "");
                            if(!namespaces.Contains(a.Name + "=\"" + a.Value + "\""))
                            {
                                namespaces.Add(a.Name + "=\"" + a.Value + "\"");
                            }
                        }
                        commandXmlList.Add(c);
                    }
                    EgmHostList[egmIndex].Host.SendCmd(classList, commandList, commandXmlList, namespaces, editCommand.MulticastId);
                    classList.Clear();
                    commandList.Clear();
                    commandXmlList.Clear();
                }
                if(generateReport)
                {
                    scriptSentCount++;
                }
                LoopTimer.Enabled = true;   // start the timer
            }
            catch (KeyNotFoundException)
            {
                LoopTimer.Enabled = false;  // stop the timer
                if (generateReport) 
                {
                    // stop collecting data for the report
                    endTime = DateTime.Now;
                    generateReport = false;
                    GenerateReport("Lost connection to EGM.");
                }
            }
        }

        /// <summary>
        /// Generates and displays the 'Stress Test Report'.
        /// This function is invoked if the user runs a script in a loop and checks the Generate Report checkbox,
        /// and then stops the script from running.
        /// </summary>
        /// <param name="reason">The reason the script stopped running.</param>
        private void GenerateReport(string reason)
        {
            if(File.Exists("report.htm"))
            {
                File.Delete("report.htm");
            }

            using (StreamWriter sw = File.CreateText(Application.StartupPath + "/report.htm"))
            {
                sw.WriteLine("<html>\n<head><title>Stress Test Report</title></head>\n<body>");
                sw.WriteLine("<center><h1>Stress Test Report</h1></center>");
                sw.WriteLine("<b>EGM ID:</b> {0}<br/>", EGM_ID);
                sw.WriteLine("<b>EGM IP:</b> {0}<br/>", EGM_IP);
                sw.WriteLine("<b>Start time:</b> {0}<br/>", startTime);
                sw.WriteLine("<b>End time:</b> {0}<br/>", endTime);
                sw.WriteLine("<b>Reason test stopped:</b> {0}<br/>", reason);
                sw.WriteLine("<b>Command(s) sent:</b><br/>");
                sw.WriteLine("{0}<br/>", scriptSent.Replace("<", "&lt;").Replace(">", "&gt;"));
                sw.WriteLine("<b>Command(s) sent {0} time(s).</b>", scriptSentCount);
                sw.WriteLine("</body>\n</html>");
            }
            System.Diagnostics.Process.Start("IExplore.exe", Application.StartupPath + "\\report.htm");
        }

        /// <summary>
        /// Displays the disclaimer form.
        /// </summary>
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e) 
        {
            var df = new DisclaimerForm {OkButton = {Visible = true}};
            df.AcceptButton = df.OkButton;
            df.CancelButton = df.OkButton;
            df.ShowDialog();
            df.Close();
            df.Dispose();
        }
        
        #region Help Menu Items

        /// <summary>
        /// Displays the CHM Help File.
        /// </summary>
        private void viewHelpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(Application.StartupPath + "\\files\\G2SHostSimulator.chm");
            AddAnalytics("Help", "Help file");
        }

        /// <summary>
        /// Displays the CHM Help File on F1 key press.
        /// </summary>
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.F1) 
            {
                System.Diagnostics.Process.Start(Application.StartupPath + "\\files\\G2SHostSimulator.chm");
                AddAnalytics("Help", "Help file");
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        // Open .pfx for installation
        private void installCertificateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(Application.StartupPath + "\\files\\IGT_Licensing_TestCer.pfx");
        }

        // Open licensing help file
        private void helpFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(Application.StartupPath + "\\files\\InstallLicensingCertificate.pdf");
            AddAnalytics("Help", "sbX License");
        }

        // Configure warnings for expired licenses
        private void WarnLicenseExpiredToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool warning = !WarnLicenseExpiredToolStripMenuItem.Checked;
            Properties.Settings.Default.licenseCheck = warning;
            WarnLicenseExpiredToolStripMenuItem.Checked = warning;
        }

        #endregion Help Menu Items

        /// <summary>
        /// Updates the Error Text in the g2sAck tab when the Error Code has changed.
        /// </summary>
        private void g2sAckComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (g2sAckComboBox1.SelectedIndex)
            {
                case 0:
                    g2sAckLabel3.Text = "Incorrect hostId Specified";
                    break;
                case 1:
                    g2sAckLabel3.Text = "Incorrect egmId Specified";
                    break;
                case 2:
                    g2sAckLabel3.Text = "Communications Not Online";
                    break;
                case 3:
                    g2sAckLabel3.Text = "Incomplete/Malformed XML";
                    break;
                case 4:
                    g2sAckLabel3.Text = "Invalid Data Type Encountered";
                    break;
                case 5:
                    g2sAckLabel3.Text = "Inbound Command Queue Full";
                    break;
                case 6:
                    g2sAckLabel3.Text = "Commands Not In commandId Order";
                    break;
                case 7:
                    g2sAckLabel3.Text = "HTTP 403 Forbidden";
                    break;
                //case 8://G2S_APX001 
                //    g2sAckLabel3.Text = "Invalid Host Identifier";
                //    break;
                //case 9: //G2S_APX002 
                //    g2sAckLabel3.Text = "Invalid EGM Identifier";
                //    break;
                //case 10://G2S_APX003 
                //    g2sAckLabel3.Text = "Invalid Device Identifier";
                //    break;
                //case 11://G2S_APX004 
                //    g2sAckLabel3.Text = "Incomplete/Malformed XML";
                //    break;
                //case 12://G2S_APX007 
                //    g2sAckLabel3.Text = "Class Not Supported";
                //    break;
                //case 13://G2S_APX008 
                //    g2sAckLabel3.Text = "Command Not Supported";
                //    break;
                //case 14://G2S_APX009 
                //    g2sAckLabel3.Text = "Command Contained At Least One Syntax/Semantic Error";
                //    break;
                //case 15://G2S_APX010 
                //    g2sAckLabel3.Text = "Command Restricted To Owner";
                //    break;
                //case 16://G2S_APX011 
                //    g2sAckLabel3.Text = "Time-to-live Expired";
                //    break;
                //case 17://G2S_APX012 
                //    g2sAckLabel3.Text = "Command Restricted To Owner and Guests";
                //    break;
                //case 18://G2S_APX013 
                //    g2sAckLabel3.Text = "Command Not In commandId Order";
                //    break;
                //case 19://G2S_APX014 
                //    g2sAckLabel3.Text = "Unknown Class Encountered";
                //    break;
                //case 20://G2S_APX015 
                //    g2sAckLabel3.Text = "Unknown Command Encountered";
                //    break;
                //case 21://G2S_APX016 
                //    g2sAckLabel3.Text = "Command Not Processed, Device Disabled";
                //    break;
                //case 22://G2S_APX018 
                //    g2sAckLabel3.Text = "Inbound Command Too Large";
                //    break;
                //case 23://G2S_APX019 
                //    g2sAckLabel3.Text = "Command Not Processed, communications Device In sync State";
                //    break;
                //case 24://G2S_APX999
                //    g2sAckLabel3.Text = "Undefined Error";
                //    break;
            }
        }

        /// <summary>
        /// Adds the IDs of all the EGMs displayed in the Connected EGMs list to the EGM ID combo box in the g2sAck tab
        /// right before the combo box is expened/dropped.
        /// </summary>
        private void g2sAckComboBox0_Enter(object sender, EventArgs e)
        {
            g2sAckComboBox0.BeginUpdate();
            g2sAckComboBox0.Items.Clear();
            foreach(ListViewItem lvi in ConnectedEGMsListView.Items)
            {
                g2sAckComboBox0.Items.Add(lvi.SubItems[(int)ColumnIndex.Conn_EgmId].Text);
            }
            if(g2sAckComboBox0.Items.Count > 0)
            {
                g2sAckComboBox0.SelectedIndex = 0;
            }
            g2sAckComboBox0.EndUpdate();
        }

        /// <summary>
        /// When the user selects in the g2sAck tab an EGM, an error code and how many times the modified g2sAck to be sent it sets the host
        /// to send modified g2sAcks as indicated by the user's selection.
        /// </summary>
        private void g2sAckListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (g2sAckComboBox0.SelectedIndex != -1 && g2sAckListBox.Text != "0")
            {
                // if an EGM ID was selected in the combo box, find the IP address of the selected EGM
                foreach(var lvi in ConnectedEGMsListView.Items.Cast<ListViewItem>()
                    .Where(lvi => lvi.SubItems[(int)ColumnIndex.Conn_EgmId].Text == g2sAckComboBox0.Text))
                {
                    int egmIndex;
                    if(Int32.TryParse(lvi.SubItems[(int)ColumnIndex.Conn_Index].Text, out egmIndex) &&
                       ValidateEgmIndex(egmIndex))
                    {
                        EgmHostList[egmIndex].Host.G2SAck(g2sAckComboBox1.Text, g2sAckLabel3.Text, System.Convert.ToInt16(g2sAckListBox.Text));
                    }
                }
                AddAnalytics("Custom command", "Modified g2sAck");
            }
        }

        /// <summary>
        /// In the g2sAck tab it selects the first item in each combo/list box.
        /// </summary>
        private void g2sAckTimer_Tick(object sender, EventArgs e) 
        {
            g2sAckTimer.Enabled = false;
            g2sAckComboBox0.SelectedIndex = 0;
            g2sAckComboBox1.SelectedIndex = 0;
            g2sAckListBox.SelectedIndex = 0;
        }

        private void PortChanged()
        {
            int newPort;
            if(Int32.TryParse(ServerPortTextBox.Text, out newPort) && portNumber != newPort)
            {
                portNumber = newPort;
                server.ResetServer();
                server = new HttpServer(this, portNumber);
            }

        }

        /// <summary>
        /// In the main tab, if the Server TCP Port value has been changed, it disconnects all previously connected EGMs and
        /// starts listening on the new port.
        /// </summary>
        private void ServerPortTextBox_Leave(object sender, EventArgs e)
        {
            PortChanged();
        }

        private void ServerPortTextBox_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private void ServerPortTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Enter) || (e.KeyCode == Keys.Return))
            {
                PortChanged();
            }
        }



        /// <summary>
        /// Enables/disables the Edit Response button in the responses tab based on whether the application allows a response to be edited or not.
        /// </summary>
        private void treeViewResponses_AfterSelect(object sender, TreeViewEventArgs e)
        {
            buttonEditResponse.Enabled = e.Node.Parent != null && e.Node.Parent.Text != "all";
        }

        /// <summary>
        /// Update the SendResponses flag when a response is changed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void treeViewResponses_AfterCheck(object sender, TreeViewEventArgs e)
        {
            // Save the event argument so it doesn't get lost or lose permissions.
            var node = e.Node;

            // "All" or class level check change
            if(node.Parent == null || node.Parent.Text == "all")
            {
                classesImplemented.UpdateSendResponse(node.Text, (treeViewResponses.GetTreeNodeState(node) != CheckBoxState.Unchecked));
            }
            // Command level check change
            else
            {
                var parentChecked = (treeViewResponses.GetTreeNodeState(node.Parent) != CheckBoxState.Unchecked);
                var command = node.Text.Contains(":") ? node.Text.Split(':').Last() : node.Text;
                classesImplemented.UpdateSendResponse(node.Parent.Text, parentChecked, command, (treeViewResponses.GetTreeNodeState(node) != CheckBoxState.Unchecked));
            }
            // Save only the updated class
            classesImplemented.SaveClassXml(true);
        }

        /// <summary>
        /// If the application allows the reponse to be edited, it prompts the user to edit the selected response.
        /// </summary>
        private void buttonEditResponse_Click(object sender, EventArgs e) 
        {
            if (treeViewResponses.SelectedNode.Text.Contains("getCentralOutcome") && Properties.Settings.Default.chkUseOutcomeGenerator) {
                MessageBox.Show("Disable 'Enable Outcome Generation' in simulator configuration to edit responses", "Edit getCentralCoutcome");
                return;
            }
            try
            {
                
                editResponse.SetCommand(treeViewResponses.SelectedNode.Parent.Text, treeViewResponses.SelectedNode.Text);
                if(editResponse.ShowDialog() == DialogResult.OK)
                {
                    treeViewResponses.SelectedNode.Checked = true;
                    AddAnalytics("Custom command", "Edit response");
                }
            }
            catch(Exception exc)
            {
                MessageBox.Show(exc.Message + "\n\n" + exc.StackTrace);
            }
        }

        /// <summary>
        /// Updates the items displayed and their status in the context menu, right before it is displayed.
        /// This menu is available, through right-click, in the Transactions, Events, and Errors lists.
        /// </summary>
        private void contextMenuStrip_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            #region messages
            if (G2SMessagesListView.ContainsFocus) 
            {
                viewSelectedMessagesToolStripMenuItem.Text = "View selected message(s)";
                deleteAllMessagesToolStripMenuItem.Text = "Delete all messages";
                deleteSelectedMessagesToolStripMenuItem.Text = "Delete selected message(s)";
                resendSelectedMessagesToolStripMenuItem.Visible = true;
                editAndResendSelectedMessageToolStripMenuItem.Visible = true;
                findToolStripMenuItem.Enabled = true;
                saveEventsToolStripMenuItem.Visible = false;
                if (G2SMessagesListView.SelectedItems.Count == 0)
                {
                    viewSelectedMessagesToolStripMenuItem.Enabled = false;
                    deleteSelectedMessagesToolStripMenuItem.Enabled = false;
                    resendSelectedMessagesToolStripMenuItem.Enabled = false;
                    editAndResendSelectedMessageToolStripMenuItem.Enabled = false;
                    findToolStripMenuItem.Enabled = false;
                }
                else 
                {
                    viewSelectedMessagesToolStripMenuItem.Enabled = true;
                    deleteSelectedMessagesToolStripMenuItem.Enabled = true;
                    resendSelectedMessagesToolStripMenuItem.Enabled = false;
                    editAndResendSelectedMessageToolStripMenuItem.Enabled = false;
                    findToolStripMenuItem.Enabled = true;
                    foreach (ListViewItem lvi in G2SMessagesListView.SelectedItems)
                    {
                        if (lvi.SubItems[(int)ColumnIndex.Trans_Direction].Text == "Sent" && !lvi.SubItems[(int)ColumnIndex.Trans_Message].Text.Contains("g2sAck") 
                            && !lvi.SubItems[(int)ColumnIndex.Trans_Message].Text.Contains("raw") && SendCommandButton.Enabled) 
                        {
                            resendSelectedMessagesToolStripMenuItem.Enabled = true;
                            editAndResendSelectedMessageToolStripMenuItem.Enabled = true;
                        }
                    }
                }
                deleteAllMessagesToolStripMenuItem.Enabled = G2SMessagesListView.Items.Count != 0;

            }
            #endregion
            #region events
            else if (EventsListView.ContainsFocus) 
            {
                viewSelectedMessagesToolStripMenuItem.Text = "View selected event(s)";
                deleteAllMessagesToolStripMenuItem.Text = "Delete all events";
                deleteSelectedMessagesToolStripMenuItem.Text = "Delete selected event(s)";
                resendSelectedMessagesToolStripMenuItem.Visible = false;
                editAndResendSelectedMessageToolStripMenuItem.Visible = false;
                findToolStripMenuItem.Enabled = true;
                saveEventsToolStripMenuItem.Visible = true;
                if (EventsListView.SelectedItems.Count == 0)
                {
                    viewSelectedMessagesToolStripMenuItem.Enabled = false;
                    deleteSelectedMessagesToolStripMenuItem.Enabled = false;
                    findToolStripMenuItem.Enabled = false;
                    saveSelectedEventsToolStripMenuItem.Enabled = false;
                }
                else
                {
                    viewSelectedMessagesToolStripMenuItem.Enabled = true;
                    deleteSelectedMessagesToolStripMenuItem.Enabled = true;
                    findToolStripMenuItem.Enabled = true;
                    saveSelectedEventsToolStripMenuItem.Enabled = true;
                }
                deleteAllMessagesToolStripMenuItem.Enabled = EventsListView.Items.Count != 0;

            }
            #endregion
            #region errors
            else if (ErrorsListView.ContainsFocus)
            {
                viewSelectedMessagesToolStripMenuItem.Text = "View selected error(s)";
                deleteAllMessagesToolStripMenuItem.Text = "Delete all errors";
                deleteSelectedMessagesToolStripMenuItem.Text = "Delete selected error(s)";
                resendSelectedMessagesToolStripMenuItem.Visible = false;
                editAndResendSelectedMessageToolStripMenuItem.Visible = false;
                findToolStripMenuItem.Enabled = true;
                saveEventsToolStripMenuItem.Visible = false;
                if (ErrorsListView.SelectedItems.Count == 0)
                {
                    viewSelectedMessagesToolStripMenuItem.Enabled = false;
                    deleteSelectedMessagesToolStripMenuItem.Enabled = false;
                    findToolStripMenuItem.Enabled = false;
                }
                else 
                {
                    viewSelectedMessagesToolStripMenuItem.Enabled = true;
                    deleteSelectedMessagesToolStripMenuItem.Enabled = true;
                    findToolStripMenuItem.Enabled = true;
                }
                deleteAllMessagesToolStripMenuItem.Enabled = ErrorsListView.Items.Count != 0;     
            }
            #endregion
        }

        /// <summary>
        /// Deletes the selected items from the Transactions, Events, or Errors list.
        /// </summary>
        private void deleteSelectedItemsToolStripMenuItem_Click(object sender, EventArgs e) 
        {
            if(G2SMessagesListView.ContainsFocus)
            {
                DeleteMessages(LvName.G2S, G2SMessagesListView);
            }
            else if(EventsListView.ContainsFocus)
            {
                DeleteMessages(LvName.Events, EventsListView);
            }
            else
            {
                DeleteMessages(LvName.Errors, ErrorsListView);
            }
        }

        delegate void DeleteMessagesDelegate(LvName callingLv, ListView currentLv);
        /// <summary>
        /// Deletes selected messages from the specified calling ListView item.
        /// </summary>
        private void DeleteMessages(LvName callingLv, ListView currentLv)
        {
            if (G2SMessagesListView.InvokeRequired || EventsListView.InvokeRequired || ErrorsListView.InvokeRequired)
            {
                DeleteMessagesDelegate d = DeleteMessages;
                Invoke(d);
            }
            else 
            {
                int egmIndex = GetSelectedEgmIndex();
                if (ValidateEgmIndex(egmIndex))
                {
                    currentLv.BeginUpdate();
                    foreach (ListViewItem lvi in currentLv.SelectedItems)
                    {
                        currentLv.Items.Remove(lvi);
                        EgmHostList[egmIndex].RemoveMessage(callingLv, lvi);
                    }
                    currentLv.EndUpdate();
                }
            }
        }
        
        /// <summary>
        /// Resends the selected messages (from the Transactions list) to the EGM. It only resends the host originated commands.
        /// In other words, it skips the EGM originated commands and the g2sAcks.
        /// </summary>
        private void resendSelectedMessagesToolStripMenuItem_Click(object sender, EventArgs e) 
        {
            List<string> msgs = new List<string>();

            int egmIndex = GetSelectedEgmIndex();
            if(!ValidateEgmIndex(egmIndex))
                return;

            foreach(ListViewItem lvi in G2SMessagesListView.SelectedItems)
            {
                // resend only host messages excluding acknowledgements and commands edited manually
                if(lvi.SubItems[(int)ColumnIndex.Trans_Direction].Text == "Sent" &&
                   !lvi.SubItems[(int)ColumnIndex.Trans_Message].Text.Contains("g2sAck") &&
                   !lvi.SubItems[(int)ColumnIndex.Trans_Message].Text.Contains("raw"))
                {
                    string msgTag = EgmHostList[egmIndex].GetTag(LvName.G2S, lvi);

                    // Update for webSockets.  They don't have a SOAP wrapper, but the messages are stored with a SOAP wrapper.
                    if (msgTag.Contains("SOAP-ENV:Envelope") == false)
                        msgTag = CreateRequestWrapper(msgTag, EgmHostList[egmIndex].EgmId, EgmHostList[egmIndex].HostId);

                    // some messages contain more than one command and each command is displayed with the tag set to the whole message
                    // therefore, prevent multiple command messages to be added for each command
                    if (msgs.Count > 0)
                    {
                        if (msgs[msgs.Count - 1] != msgTag)
                            msgs.Add(msgTag);
                    }
                    else
                        msgs.Add(msgTag);
                }
            }

            if (msgs.Count > 0)
            {
                try 
                {
                    EgmHostList[egmIndex].Host.ResendMessage(msgs);
                }
                catch (Exception ex)
                {
                }
            }
        }

        /// <summary>
        /// Save listing of selected events to a file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void saveSelectedEventsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var lvSelect = new ListView();
            foreach(ListViewItem lvi in EventsListView.SelectedItems)
            {
                lvSelect.Items.Add((ListViewItem)lvi.Clone());
            }
            SaveEventsToFile(lvSelect);
        }

        /// <summary>
        /// Save listing of all events to a file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void saveAllEventsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveEventsToFile(EventsListView);
        }

        /// <summary>
        /// Save the events requested in the parameter to a text file
        /// </summary>
        /// <param name="lv">ListView object</param>
        private void SaveEventsToFile(ListView lv)
        {
            var saveCsvFile = new SaveFileDialog
            {
                Filter = "text files (*.txt)|*.txt",
                Title = "Export to Tab Delimited File"
            };
            saveCsvFile.ShowDialog();
            
            // The user provided a file name
            if (saveCsvFile.FileName != "")
            {
                var sb = new System.Text.StringBuilder();
                // Store the column headers
                foreach(ColumnHeader ch in EventsListView.Columns)
                {
                    sb.Append(ch.Text + "\t");
                }
                sb.AppendLine();
                foreach (ListViewItem lvi in lv.Items)
                {
                    foreach(ListViewItem.ListViewSubItem lvs in lvi.SubItems)
                    {
                        sb.Append(((lvs.Text.Trim() == string.Empty) ? " " : lvs.Text.Trim().Replace("\t", "    ")) + "\t");
                    }
                    sb.AppendLine();
                }
                // Save to file
                using(var sw = new StreamWriter(saveCsvFile.FileName))
                {
                    sw.Write(sb.ToString());
                    sw.Flush();
                    sw.Close();
                }
                sb.Clear();
            }
            saveCsvFile.Dispose();
            AddAnalytics("Transcript", "Save events");
        }

        /// <summary>
        /// Enables/disables g2sAckGroupBox and its controls.
        /// </summary>
        private void checkBoxSendG2SAck_CheckedChanged(object sender, EventArgs e)
        {//G2SACK
            if (checkBoxSendG2SAck.Focused) 
            {
                g2sAckGroupBox.Enabled = checkBoxSendG2SAck.Checked;
                CheckBoxSendG2SAck = checkBoxSendG2SAck.Checked; 
            }
        }

        /// <summary>
        /// Loads the settings that are not automatically saved/loaded.
        /// </summary>
        private void G2SHostSimMainForm_Load(object sender, EventArgs e) 
        {
            checkBoxSendG2SAck.Checked  = Properties.Settings.Default.checkBoxSendG2SAck;
            CheckBoxSendG2SAck          = Properties.Settings.Default.checkBoxSendG2SAck;
            //CheckBoxValidateCommandIds = this.checkBoxValidateCommandIds.Checked;
            comboBoxSessionType.Text    = Properties.Settings.Default.comboBoxSessionType;
            ComboBoxSessionType         = Properties.Settings.Default.comboBoxSessionType;
            comboBoxSessionRetry.Text   = Properties.Settings.Default.comboBoxSessionRetry;
            ComboBoxSessionRetry        = Properties.Settings.Default.comboBoxSessionRetry;
            comboBoxSessionMore.Text    = Properties.Settings.Default.comboBoxSessionMore;
            ComboBoxSessionMore         = Properties.Settings.Default.comboBoxSessionMore;
            TextBoxTimeToLive           = Properties.Settings.Default.textBoxTimeToLive;

            if (Properties.Settings.Default.MRU != null && Properties.Settings.Default.MRU.Count > 0)
            {
                mruList.AddRange(Properties.Settings.Default.MRU.Cast<string>().ToList());
                AddMruItemsToScriptMenu();
            }
        }

        /// <summary>
        /// Updates ComboBoxSessionType with the contents of comboBoxSessionType.
        /// </summary>
        private void comboBoxSessionType_Leave(object sender, EventArgs e)
        {
            ComboBoxSessionType = comboBoxSessionType.Text;
        }

        /// <summary>
        /// Updates ComboBoxSessionRetry with the contents of comboBoxSessionRetry.
        /// </summary>
        private void comboBoxSessionRetry_Leave(object sender, EventArgs e) 
        {
            ComboBoxSessionRetry = comboBoxSessionRetry.Text;
        }

        /// <summary>
        /// Updates ComboBoxSessionMore with the contents of comboBoxSessionMore.
        /// </summary>
        private void comboBoxSessionMore_Leave(object sender, EventArgs e) 
        {
            ComboBoxSessionMore = comboBoxSessionMore.Text;
        }

        /// <summary>
        /// Updates TextBoxTimeToLive with the contents of textBoxTimeToLive.
        /// </summary>
        private void textBoxTimeToLive_Leave(object sender, EventArgs e)
        {
            TextBoxTimeToLive = textBoxTimeToLive.Text;
        }

        private string CreateRequestWrapper(string msg, string egmId, string hostId)
        {
            string msgEncodingValue = "UTF-8";

            string newMsg = "<?xml version=\"1.0\" encoding=\"" + msgEncodingValue + "\"?>" +
         "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" " +
         "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
         "<SOAP-ENV:Body><g2sRequest xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\"><g2sRequest>" +
         msg.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
         "</g2sRequest><g2sEgmId>" + egmId + "</g2sEgmId>" +
         "<g2sHostId>" + hostId + "</g2sHostId></g2sRequest></SOAP-ENV:Body></SOAP-ENV:Envelope>";

            return newMsg;
        }
        /// <summary>
        /// Resends the selected messages (from the Transactions list) to the EGM. It only resends the host originated commands.
        /// In other words, it skips the EGM originated commands and the g2sAcks. If the command has attributes and/or subelements
        /// it prompts the user to edit the command. If the message contains more than one command each is sent in a separate message.
        /// </summary>
        private void editAndResendSelectedMessageToolStripMenuItem_Click(object sender, EventArgs e) 
        {
            int egmIndex = GetSelectedEgmIndex();
            if(!ValidateEgmIndex(egmIndex))
            {
                return;
            }

            foreach (ListViewItem lvi in G2SMessagesListView.SelectedItems)
            {
                // resend only host messages excluding acknowledgements and commands edited manually
                if (lvi.SubItems[(int)ColumnIndex.Trans_Direction].Text == "Sent" 
                    && !lvi.SubItems[(int)ColumnIndex.Trans_Message].Text.Contains("g2sAck") 
                    && !lvi.SubItems[(int)ColumnIndex.Trans_Message].Text.Contains("raw"))
                {
                    XmlDocument soapEnvelope = new XmlDocument(),
                                g2SMessage = new XmlDocument();

                    // Update for WebSockets
                    // If this is a WS message, it won't have the SOAP wrapper, so when it searches for the message, it won't be found.
                    string msg = EgmHostList[egmIndex].GetTag(LvName.G2S, lvi);
                    /*                msg = "<?xml version=\"1.0\" encoding=\"" + msgEncodingValue + "\"?>" +
                         "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" " +
                         "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
                         "<SOAP-ENV:Body><g2sRequest xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\"><g2sRequest>" +
                         command.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                         "</g2sRequest><g2sEgmId>" + egmInfo.Id + "</g2sEgmId>" +
                         "<g2sHostId>" + hostInfo.Id + "</g2sHostId></g2sRequest></SOAP-ENV:Body></SOAP-ENV:Envelope>";
*/

                            if (msg.Contains("SOAP-ENV:Envelope") == false)
                        msg = CreateRequestWrapper(msg, EgmHostList[egmIndex].EgmId, EgmHostList[egmIndex].HostId);

                    soapEnvelope.LoadXml(msg); //(lvi.Tag as string);
                    g2SMessage.LoadXml(StripNamespaces(soapEnvelope.GetElementsByTagName("g2sRequest")[1].InnerText, "", ":"));
                    foreach (XmlNode commandNode in (g2SMessage.GetElementsByTagName("g2sBody")[0] != null 
                        ? g2SMessage.GetElementsByTagName("g2sBody")[0].ChildNodes 
                        : g2SMessage.GetElementsByTagName("g2sMulticast")[0].ChildNodes))
                    {
                        List<string> classList = new List<string>(), 
                            commandList = new List<string>(), 
                            commandXmlList = new List<string>();
                        editCommand.SetCommand(commandNode);
                        // if the command has no attributes and no child elements then send the command
                        if (editCommand.SimpleCommand)
                        {
                            classList.Add(commandNode.Name);
                            commandList.Add(commandNode.ChildNodes[0].Name);
                            commandXmlList.Add(editCommand.XCmd);
                            EgmHostList[egmIndex].Host.SendCmd(classList, commandList, commandXmlList, editCommand.CmdNamespaces, editCommand.MulticastId);
                        }
                        // if the command has attributes and/or child elements then display the FormEditCommand that prompts the user to graphically modify the request
                        else if(editCommand.ShowDialog() == DialogResult.OK)
                        {
                            if(editCommand.Raw)
                            {
                                EgmHostList[egmIndex].Host.sendRaw(editCommand.XCmd);
                            }
                            else
                            {
                                string tmp = editCommand.XCmd;
                                classList.Add(
                                    StripNamespaces(tmp.Substring(0, tmp.IndexOf("<", 1)), "<", ":")
                                        .Replace(">", "")
                                        .Replace(" ", ""));
                                tmp = tmp.Substring(tmp.IndexOf("<", 1));
                                tmp = tmp.Substring(0, tmp.IndexOf(">"));
                                tmp = (tmp.IndexOf(" ") > 0)
                                    ? StripNamespaces(tmp.Substring(0, tmp.IndexOf(" ")), "<", ":")
                                    : StripNamespaces(tmp, "<", ":");
                                commandList.Add(tmp);
                                commandXmlList.Add(editCommand.XCmd);
                                EgmHostList[egmIndex].Host.SendCmd(classList, commandList, commandXmlList,
                                    editCommand.CmdNamespaces, editCommand.MulticastId);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Show the Filter Transactions popup.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void filterTransactionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var filterCommandForm = new FormFilterForm();
            if (filterCommandForm.ShowDialog() == DialogResult.OK)
            {
                FilterTransactions();
            }
            filterCommandForm.Dispose();
            AddAnalytics("Custom command", "Filter commands");
        }

        /// <summary>
        /// Filter the transactions for the transactions for the currently selected EGM
        /// </summary>
        private void FilterTransactions()
        {
            // Clear the local filter list
            localFilteredList.Clear();

            int egmIndex = GetSelectedEgmIndex();
            if(egmIndex > -1)
            {
                if(EgmHostList[egmIndex].AnyMessages() && classesImplemented.AnyShown())
                {
                    // Create a local copy of the filter list so we don't search for every message every time
                    var knownFilters = new Dictionary<string, bool>();
                    var toShow = new List<ListViewItem>();

                    foreach(ListViewItem tempListViewItem in EgmHostList[egmIndex].GetAllMesssages(LvName.G2S))
                    {
                        var currentMessage = tempListViewItem.SubItems[(int)ColumnIndex.Trans_Message].Text;
                        currentMessage = (currentMessage.Contains("."))
                            ? (currentMessage.Split('.')[0] == "g2sAck")
                                ? currentMessage.Split('.')[0]
                                : currentMessage.Split('.')[1]
                            : currentMessage;
                        // If the current running list does not contain the message, get the filter status
                        if(!knownFilters.ContainsKey(currentMessage))
                        {
                            knownFilters.Add(currentMessage, classesImplemented.GetFilterStatus(currentMessage));
                        }
                        // Display shown messages
                        if(knownFilters[currentMessage])
                        {
                            toShow.Add((ListViewItem)tempListViewItem.Clone());
                            toShow.Last().BackColor = Color.PapayaWhip;
                        }
                    }

                    G2SMessagesListView.BeginUpdate();
                    G2SMessagesListView.Items.Clear();
                    G2SMessagesListView.Items.AddRange(toShow.ToArray());
                    G2SMessagesListView.BackColor = Color.PapayaWhip;
                    G2SMessagesListView.EndUpdate();
                    G2SMessagesListView.EnsureVisible(G2SMessagesListView.Items.Count-1);
                }
            }
        }

        /// <summary>
        /// Supported Classes tool strip menu item.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void supportedClassesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Show the supported classes form.
            var supportedClassesForm = new FormSupportedClasses();
            // If the form was closed with "OK," update the supported classes list.
            if (supportedClassesForm.ShowDialog() == DialogResult.OK)
            {
                // Update the text color of the supported classes in the form.
                foreach(ListViewItem lvi in ClassesListView.Items)
                {
                    lvi.SubItems[(int)ColumnIndex.Class_Name].ForeColor =
                        classesImplemented.GetSupportedStatus(lvi.SubItems[(int)ColumnIndex.Class_Name].Text) ? Color.Black : Color.Gray;
                }
            }
            supportedClassesForm.Dispose();
            AddAnalytics("Custom command", "Supported classes");
        }

        /// <summary>
        /// Display the Find window.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void findToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var listView = new ListView();
            string formTitle = "";

            if (G2SMessagesListView.ContainsFocus && G2SMessagesListView.SelectedItems.Count > 0)
            {
                listView = G2SMessagesListView;
                formTitle = "Find in Transactions";
            }
            else if (EventsListView.ContainsFocus && EventsListView.SelectedItems.Count > 0)
            {
                listView = EventsListView;
                formTitle = "Find in Events";
            }
            else if (ErrorsListView.ContainsFocus && ErrorsListView.SelectedItems.Count > 0)
            {
                listView = ErrorsListView;
                formTitle = "Find in Errors";
            }

            var findCommandForm = new FormFindForm(listView, formTitle) {mainForm = this};
            findCommandForm.Show();
            AddAnalytics("Custom command", "Find");
        }

        #region Host Heartbeat Methods

        /// <summary>
        /// Update the selected heartbeat interval textbox.
        /// Update the selected heartbeat timer.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HostHeartbeat_Changed(object sender, EventArgs e)
        {
            CheckBox checkbox = null;
            TextBox textbox = null;
            Timer timer = null;
            
            string callerName = (sender is CheckBox) ? ((CheckBox)sender).Name : ((TextBox)sender).Name;

            switch(callerName)
            {
                case "ckbSetProgValue":
                case "txbSetProgValue":
                    checkbox = ckbSetProgValue;
                    textbox = txbSetProgValue;
                    timer = ProgressiveTimer;
                    break;
                case "ckbPCHeartbeat":
                case "txbPCInterval":
                    checkbox = ckbPCHeartbeat;
                    textbox = txbPCInterval;
                    timer = playerContextTimer;
                    break;
                case "ckbIPHeartbeat":
                case "txbIPInterval":
                    checkbox = ckbIPHeartbeat;
                    textbox = txbIPInterval;
                    timer = InformedPlayerTimer;
                    break;
                case "ckbMPHeartbeat":
                case "txbMPInterval":
                    checkbox = ckbMPHeartbeat;
                    textbox = txbMPInterval;
                    timer = MysteryProgTimer;
                    break;
            }
            
            validateTimerInterval(timer, textbox);
            if(checkbox.Checked)
            {
                timer.Start();
            }
            else
            {
                timer.Stop();
            }
        }

         /// <summary>
         /// If there are connected EGMs, send out the setProgressiveValue heartbeat at determined intervals.
         /// </summary>
         /// <param name="sender"></param>
         /// <param name="e"></param>
        private void ProgressiveTimer_Tick(object sender, EventArgs e)
         {
            validateTimerInterval(ProgressiveTimer, txbSetProgValue);
            ExecuteHeartbeatTimer("g2s:progressive", "g2s:setProgressiveValue");
         }

         /// <summary>
         /// If there are connected EGMs, send out the playerContextHeartbeat at determined intervals.
         /// </summary>
         /// <param name="sender"></param>
         /// <param name="e"></param>
         private void playerContextTimer_Tick(object sender, EventArgs e)
         {
             validateTimerInterval(playerContextTimer, txbPCInterval);
             ExecuteHeartbeatTimer("igtPC:playerContext", "igtPC:playerContextHeartbeat");
         }

        /// <summary>
        /// If there are connected EGMs, send out the setIpState heartbeat at determined intervals.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void InformedPlayerTimer_Tick(object sender, EventArgs e)
        {
            validateTimerInterval(InformedPlayerTimer, txbIPInterval);
            ExecuteHeartbeatTimer("tleIP:informedPlayer", "tleIP:setIpState");
        }

        /// <summary>
        /// If there are connected EGMs, send out the getMysteryStatus heartbeat at determined intervals.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MysteryProgTimer_Tick(object sender, EventArgs e)
        {
            validateTimerInterval(MysteryProgTimer, txbMPInterval);
            ExecuteHeartbeatTimer("g2sMP:mystery", "g2sMP:getMysteryStatus");
        }

        /// <summary>
        /// Send the host heartbeat command to connected EGMs.
        /// </summary>
        /// <param name="cls">Heartbeat class</param>
        /// <param name="cmd">Heartbeat command</param>
        private void ExecuteHeartbeatTimer(string cls, string cmd)
        {
            for(int i = 0; i < ConnectedEGMsListView.Items.Count; i++)
            {
                int egmIndex;
                Int32.TryParse(ConnectedEGMsListView.Items[i].SubItems[(int)ColumnIndex.Conn_Index].Text, out egmIndex);
                if(ValidateEgmIndex(egmIndex) && EgmHostList[egmIndex].DateConnected != "Not Connected")
                {
                    EgmHostList[egmIndex].Host.SendHostPing(cls);
                }
            }
        }
        
        /// <summary>
        /// Validate the entered timer interval and update the timer interval and textbox accordingly.
        /// </summary>
        private void validateTimerInterval(Timer sentTimer, TextBox sentInterval)
        {
            int intInterval, intDefaultTimer = 30000;

            if (int.TryParse(sentInterval.Text, out intInterval) == false || sentTimer.Interval != int.Parse(sentInterval.Text))
            {
                sentTimer.Interval = int.TryParse(sentInterval.Text, out intInterval)
                    ? ((intInterval <= 0 || intInterval > int.MaxValue) ? intDefaultTimer : intInterval)
                    : intDefaultTimer;
                sentInterval.Text = sentTimer.Interval.ToString();
            }
        }

        /// <summary>
        /// Edit the host ping XML for progressive.setProgressiveValue
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEditProgValue_Click(object sender, EventArgs e)
        {
            string[] cls = { "g2s", "progressive" };
            string[] cmd = { "g2s", "setProgressiveValue" };
            UpdateHostPingCommand(cls, cmd);
        }
        
        /// <summary>
        /// Edit the host ping XML for informedPlayer.setIpState
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEditIpStateValue_Click(object sender, EventArgs e)
        {
            string[] cls = { "tleIP", "informedPlayer" };
            string[] cmd = { "tleIP", "setIpState" };
            UpdateHostPingCommand(cls, cmd);
        }

        /// <summary>
        /// Edit the host ping XML for the requested class and command.
        /// </summary>
        /// <param name="cls"></param>
        /// <param name="cmd"></param>
        private void UpdateHostPingCommand(string[] cls, string[] cmd)
        {
            editHostPing = new FormEditResponse();
            editHostPing.SetCommand(cls[1], cmd[0] + ":" + cmd[1]);
            editHostPing.ShowDialog();
        }

        #endregion Host Heartbeat Methods
        
        /// <summary>
        /// Toggle the "Prompt for updates" setting on click.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void promptForUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            promptForUpdatesToolStripMenuItem.Checked = !promptForUpdatesToolStripMenuItem.Checked;
            Properties.Settings.Default.AskForUpdate = promptForUpdatesToolStripMenuItem.Checked;
            Properties.Settings.Default.Save();
        }

        /// <summary>
        /// Open license payload encode/decode form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void licensePayloadsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(licensePayloadForm == null)
            {
                licensePayloadForm = new FormLicensePayload();
            }
            licensePayloadForm.Show();
            licensePayloadForm.Focus();
            AddAnalytics("Custom command", "License payload");
        }

        /// <summary>
        /// Get the theme and paytable information about all the gamePlay devices
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void getGamePlayThemesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ConnectedEGMsListView.SelectedItems.Count > 0)
            {
                var egmIndex = GetSelectedEgmIndex();
                if(ValidateEgmIndex(egmIndex))
                {
                    EgmHostList[egmIndex].Host.GetGamePlayThemes();
                    AddAnalytics("Custom command", "getGamePlayThemes");
                }
            }
        }

        /// <summary>
        /// Get supported denoms for the all the gamePlay devices
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void getGamePlayDenomsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            getGamePlayDenomsToolStripMenuItem.Checked = !getGamePlayDenomsToolStripMenuItem.Checked;
            if (getGamePlayDenomsToolStripMenuItem.Checked)
            {
                if (ConnectedEGMsListView.Items.Count > 0)
                {
                    for (var i = 0; i < ConnectedEGMsListView.Items.Count; i ++ )
                    {
                        int egmIndex;
                        Int32.TryParse(ConnectedEGMsListView.Items[i].SubItems[(int)ColumnIndex.Conn_Index].Text, out egmIndex);
                        if(ValidateEgmIndex(egmIndex) && EgmHostList[egmIndex].DateConnected != "Not Connected")
                        {
                            EgmHostList[egmIndex].Host.GetGamePlayDenoms();
                            AddAnalytics("Custom command", "getGamePlayDenoms");
                        }
                    }
                }
                else
                {
                    DialogResult DenomChecked = MessageBox.Show(
                        "There are no currently connected EGMs, so the gamePlay denoms could not be requested.\n\n"
                        + "If this menu item remains checked, sending a gamePlay.getGameDenoms manually for a specific "
                        + "device will auto-populate that specific device's gamePlay.setActiveDenoms denomIds.\n\n"
                        + "If this menu item is unchecked, the checking it again when there is a connected EGM will "
                        + "request the supported denoms for all gamePlay devices.\n\n"
                        + "Do you want to leave this menu item checked?", 
                        "No EGM Connected", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    getGamePlayDenomsToolStripMenuItem.Checked = (DenomChecked == DialogResult.Yes);
                }
            }
        }

        /// <summary>
        /// Hide or show classes that are not supported by the EGM
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void hideClassesMenuItem_Click(object sender, EventArgs e)
        {
            if (hideClassesMenuItem.Checked)
            {
                boolHideClasses = false;
                hideClassesMenuItem.Checked = false;
            }
            else
            {
                boolHideClasses = true;
                hideClassesMenuItem.Checked = true;
            }
            UpdateClassListView();
            UpdateClassIds();
        }

        /// <summary>
        /// Populate the classes list view for the current EGM or the default view
        /// </summary>
        private void UpdateClassListView()
        {
            string[] arrClassList = null;

            // If the user requests to hide classes not supported by the EGM, and an EGM is connected
            int egmIndex = GetSelectedEgmIndex();
            // Create a list if the EGM's supported classes are known
            if(boolHideClasses && egmIndex > -1 && ValidateEgmIndex(egmIndex) &&
               EgmHostList[egmIndex].Host.DescriptorList != null)
            {
                var devList = EgmHostList[egmIndex].Host.DescriptorList.GetElementsByTagName("g2s:descriptor");
                var arrDeviceList = new List<string>();
                foreach(XmlNode devNode in devList.Cast<XmlNode>().Where(d => d.Attributes != null))
                {
                    var tClassName = devNode.Attributes["g2s:deviceClass"].Value;
                    tClassName = tClassName.Substring(tClassName.IndexOf("_") + 1);
                    // If the class name hasn't already been added and the class is supported in the simulator
                    if(!arrDeviceList.Contains(tClassName) && classesImplemented.ContainsKey(tClassName))
                    {
                        arrDeviceList.Add(tClassName);
                    }
                }
                // Ensure that the last requested descriptorList contains at least Communications and Cabinet to ensure 
                // that the last requested list was not a partial list and that the Communications device is not lost
                if(arrDeviceList.Contains("communications") && arrDeviceList.Contains("cabinet"))
                {
                    arrClassList = arrDeviceList.ToArray();
                }
                arrDeviceList.Clear();
            }
            // Show all host simulator supported classes
            if (arrClassList == null)
            {
                arrClassList = classesImplemented.GetClassNames();
            }

            // Add classes to list view
            ClassesListView.BeginUpdate();
            ClassesListView.Items.Clear();
            foreach (var cls in arrClassList)
            {
                var lvi = new ListViewItem(cls);
                lvi.SubItems.Add("");
                ClassesListView.Items.Add(lvi);
                if(classesImplemented.ContainsKey(cls) && !classesImplemented[cls].Supported)
                {
                    ClassesListView.Items[ClassesListView.Items.Count - 1].ForeColor = Color.Gray;
                }
            }
            ClassesListView.Items[0].Selected = true;
            ClassesListView.EndUpdate();
        }

        /// <summary>
        /// Enable the ability to save user default XML scripts from Edit Command window
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SaveUserXMLMenuItem_Click(object sender, EventArgs e)
        {
            SaveUserXMLMenuItem.Checked = !SaveUserXMLMenuItem.Checked;
            xmlSaveDefault = SaveUserXMLMenuItem.Checked;
            editCommand.EnableSaveUserXml(xmlSaveDefault);
        }

        /// <summary>
        /// Configure the encoding of the messages - only UTF8 is currently supported
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UTF_ToolStripMenu_Click(object sender, EventArgs e)
        {
            // Uncheck all items
            uTF8ToolStripMenuItem.Checked = false;
            uTF16leToolStripMenuItem.Checked = false;
            uTF16beToolStripMenuItem.Checked = false;

            // Determine which menu item was checked, check the menu item, and set the encoding flag
            // UTF-16le
            if (sender == uTF16leToolStripMenuItem)
            {
                uTF16leToolStripMenuItem.Checked = true;
                messageEncodeFormat = MsgEncoding.Utf16;
            }
            // UTF-16-be
            else if (sender == uTF16beToolStripMenuItem)
            {
                uTF16beToolStripMenuItem.Checked = true;
                messageEncodeFormat = MsgEncoding.Utf16Be;
            }
            // UTF-8
            else
            {
                uTF8ToolStripMenuItem.Checked = true;
                messageEncodeFormat = MsgEncoding.Utf8;
            }

            // Set the content for messages in each host
            foreach(EgmHostItem hostItem in EgmHostList.Where(hostItem => hostItem.Host != null))
            {
                hostItem.Host.SetEncodingContentType(messageEncodeFormat);
            }
        }

        /// <summary>
        /// For debugging purposes - show the UTF-16 host message byte array
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void showByteArrayMenuItem_Click(object sender, EventArgs e)
        {
            showByteArrayMenuItem.Checked = !showByteArrayMenuItem.Checked;
            ShowByteArray = showByteArrayMenuItem.Checked;
        }

        /// <summary>
        /// Show the Delete EGM option in the context menu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mnu_DeleteEGM_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(ConnectedEGMsListView.ContainsFocus)
            {
                mnuItem_DeleteEGM.Visible = true;
            }
        }

        /// <summary>
        /// Delete an EGM from the Connected EGMs list
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mnuItem_DeleteEGM_Click(object sender, EventArgs e)
        {
            if (ConnectedEGMsListView.ContainsFocus)
            {
                for (int i = 0; i < ConnectedEGMsListView.SelectedItems.Count; i++)
                {
                    int egmIndex;
                    if(Int32.TryParse(
                        ConnectedEGMsListView.SelectedItems[i].SubItems[(int)ColumnIndex.Conn_Index].Text, out egmIndex))
                    {
                        AddRemoveToConnectedEgMsListView(egmIndex, Operation.Remove);
                    }
                }
            }
        }

        /// <summary>
        /// Set the host inbound queue size to a value [0 - 1000]
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void hostInboundQueueSizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                InboundQueueSize = Convert.ToInt16(QueueSize.ShowDialog(InboundQueueSize));
            }
            catch(Exception)
            {
                InboundQueueSize = 0;
            }
        }

        /// <summary>
        /// Import XML transcripts with SOAP envelopes into the Transactions
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void importTranscriptsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var import = new ImportTranscript(this);
            AddAnalytics("Transcript", "Import transcript");
        }
        
        private delegate void ObjectDelegate(object obj);
        /// <summary>
        /// Select the imported EGM.
        /// </summary>
        /// <param name="obj"></param>
        private void UpdateLvSelect(object obj)
        {
            #region invoke main thread
            // If not the G2SHostSimMainForm thread, call it.
            if (InvokeRequired)
            {
                ObjectDelegate method = UpdateLvSelect;
                Invoke(method, obj);
                return;
            }
            #endregion invoke main thread

            // If mainform thread, find EGM with corresponding egmId and egmIp
            int egmVals = (int)obj;
            if(ConnectedEGMsListView.Items.Count > egmVals)
            {
                ConnectedEGMsListView.Items[egmVals].Selected = true;
            }
        }

        /// <summary>
        /// Set the enabled state of the Send Command and Send Raw XML buttons based on selected host, class, and command
        /// </summary>
        private void SendButtonsStates()
        {
            int egmIndex = GetSelectedEgmIndex();
            if(!ValidateEgmIndex(egmIndex))
            {
                return;
            }

            SendCommandButton.Enabled = (EgmHostList[egmIndex].DateConnected != "Not Connected"
                                         && ConnectedEGMsListView.SelectedItems.Count > 0
                                         && ClassesListView.SelectedItems.Count > 0
                                         && CommandsListView.SelectedItems.Count > 0);
            SendRawXMLButton.Enabled = (EgmHostList[egmIndex].DateConnected != "Not Connected"
                                        && ConnectedEGMsListView.SelectedItems.Count > 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void securityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var secForm = new SecurityForm(this);
            secForm.ShowDialog();
        }

        /// <summary>
        /// When a message is selected in the transactions pane, unbold any bolded messages and bold any messages with a matching sessionId as the selected message
        /// </summary>
        /// <param name="sender">sender</param>
        /// <param name="e">e</param>
        private void G2SMessagesListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Get enumerable list of all g2s messages
            var listViewItems = G2SMessagesListView.Items.Cast<ListViewItem>().ToList();

            // Find all bold messages and reset to default style
            foreach(var msg in listViewItems.Where(msg => msg.Font.Bold))
            {
                msg.Font = new Font(G2SMessagesListView.Font, G2SMessagesListView.Font.Style);
            }

            // Only look for session pairs if one message is selected and a sessionId exists (exclude g2sAck)
            if(G2SMessagesListView.SelectedItems.Count == 1)
            {
                var sessionId = G2SMessagesListView.SelectedItems[0].SubItems[(int)ColumnIndex.Trans_SessionId].Text;
                if(sessionId.Trim() != "")
                {
                    // Search for all messages with a matching sessionId and set all related messages to bold
                    foreach(var msg in listViewItems.Where(msg => msg.SubItems[(int)ColumnIndex.Trans_SessionId].Text == sessionId))
                    {
                        msg.Font = new Font(G2SMessagesListView.Font, FontStyle.Bold);
                    }
                }

                var size = EgmHostList[GetSelectedEgmIndex()].GetMessageSize(G2SMessagesListView.SelectedItems[0]);
                lastMessageSizeToolStripMenuItem.Text = String.Format("Selected Message Size: {0} kb", size / 1024);
            }
        }

        static public SortedDictionary<string, OutcomeGenerator> outcome_generators = new SortedDictionary<string, OutcomeGenerator>();
        static public SortedDictionary<string, int> egm_paytable_gen_configs = new SortedDictionary<string, int>();

        static private void InitOGs()
        {
            // Each EGM will have it's own outcome configuration... Hence each will have it's own OutcomeGenerator
            // Sample test for GTK_ABCDEF egm id
            int gen_config_id = 1;

            // For Each EGM, and each of their games (G2S can tell you wich games)            
            //egm_paytable_gen_configs.Add("GTK_ABCDEF@GTK_Brilliant_Wilds_v2_11312A", gen_config_id);
            //outcome_generators.Add("GTK_Brilliant_Wilds_v2_11312A", new OutcomeGenerator(gen_config_id, "BrilliantWildsOutcomeGen_v2.dll", "GTK_Brilliant_Wilds_v2", "GTK_Brilliant_Wilds_v2_11312A"));

            // Increment the gen_config_id for each loading outcome gerenator... this could be done during the G2S sync state when host discovers the available games on the EGM
            // Or a more dynamic approach is to wait till the game is activated on the EGM...
        }

        /// <summary>
        /// Toggle using central outcome generator
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UseOutcomeGeneratorMenuItem_Click(object sender, EventArgs e)
        {
            UseOutcomeGeneratorMenuItem.Checked = !UseOutcomeGeneratorMenuItem.Checked;
            Properties.Settings.Default.chkUseOutcomeGenerator = UseOutcomeGeneratorMenuItem.Checked;
            Properties.Settings.Default.Save();

            InitOGs();


        }

        //private void UseOutcomeGeneratorMenuItem_Click(object sender, EventArgs e)
        //{
        //    UseOutcomeGeneratorMenuItem.Checked = !UseOutcomeGeneratorMenuItem.Checked;
        //    Properties.Settings.Default.chkUseOutcomeGenerator = UseOutcomeGeneratorMenuItem.Checked;
        //    Properties.Settings.Default.Save();

        //    // Test
        //    //<generator themeId="MiniGameOG" payTableId="MiniGameOG" denomId="1000" dllFileName="MiniGameOG" />
        //    //<generator themeId="GTK_Brilliant_Wilds_v2" payTableId="GTK_Brilliant_Wilds_v2_11312A" denomId="1000" dllFileName="BrilliantWildsOutcomeGen_v2" />

        //    int gen_config_id = 1;

        //    // For Each EGM, and each of their games (G2S can tell you wich games)            
        //    //OutcomeGen.InitOGs();
        //    //OutcomeGen og = OutcomeGen.GetOutcomeGenerator("1", "GTK_Brilliant_Wilds_v2", "GTK_Brilliant_Wilds_v2_11312A", "1000");
        //    //string ver = og.GetVersion();//("MOO", "GTK_Brilliant_Wilds_v2", "GTK_Brilliant_Wilds_v2_11312A", "1000")

        //    //OutcomeGen.StandardInput input = new OutcomeGen.StandardInput
        //    //{
        //    //    genConfigId = 1234,
        //    //    denom = 1000,
        //    //    wagerAmount = 20000,
        //    //    currentBalance = 100000
        //    //};

        //    //OutcomeGen.StandardOutput output = new OutcomeGen.StandardOutput();

        //    //byte[] gamePlayInfoArray = System.Convert.FromBase64String("AAAAAAAAABQAABN0AAAAAQAAAAoAAAAAAAAAAgAAAAEAAAACAAAAAgAAAAIAAAADAAAAAgAAAAQAAAACAAAABQAAAAIAAAAGAAAAAgAAAAcAAAACAAAACAAAAAIAAAAJAAAAAgAHoSAAAAAAAAD/////");

        //    //byte[] result = og.GetCentralOutcome("MOO", 1, input, ref gamePlayInfoArray, ref output);


        //}

        /// <summary>
        /// Toggle sending of gsaTransportOption in response to gsaTransportOption request
        /// Enable for use with WebSocket communication
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sendGsaTransportOptionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sendGsaTransportOptionsToolStripMenuItem.Checked = !sendGsaTransportOptionsToolStripMenuItem.Checked;
            Properties.Settings.Default.sendGsaTransportOptions = sendGsaTransportOptionsToolStripMenuItem.Checked;
            // Also check/uncheck Send acks.
            //g2sAckGroupBox.Enabled = sendGsaTransportOptionsToolStripMenuItem.Checked;
            //CheckBoxSendG2SAck = sendGsaTransportOptionsToolStripMenuItem.Checked;
            //checkBoxSendG2SAck.Checked = sendGsaTransportOptionsToolStripMenuItem.Checked;
            g2sAckGroupBox.Enabled = !sendGsaTransportOptionsToolStripMenuItem.Checked;
            CheckBoxSendG2SAck = !sendGsaTransportOptionsToolStripMenuItem.Checked;
            checkBoxSendG2SAck.Refresh();
            //Init(); - just want to init the check box.

            Properties.Settings.Default.Save();
        }//G2SACK

/// <summary>
/// Open form to add or edit supported classes and commands.
/// </summary>
/// <param name="sender"></param>
/// <param name="e"></param>
private void addOrEditG2SClassesToolStripMenuItem_Click(object sender, EventArgs e)
{
var frmEditClasses = new CreateClassXml();
frmEditClasses.Show();
AddAnalytics("Custom command", "Edit class xml");
}

/// <summary>
/// Change the current schema mode.
/// </summary>
/// <param name="sender"></param>
/// <param name="e"></param>
private void SchemaModeMenuItemClick(object sender, EventArgs e)
{
var menuItem = (ToolStripMenuItem)sender;
defaultToolStripMenuItem.Checked = (menuItem.Name == "defaultToolStripMenuItem");
italyToolStripMenuItem.Checked = (menuItem.Name == "italyToolStripMenuItem");
var mode = (menuItem.Name == "defaultToolStripMenuItem") ? SchemaMode.Domestic : SchemaMode.Italy;
if(classesImplemented.SchemaMode != mode)
{
    Cursor.Current = Cursors.WaitCursor;

    // Set the instance mode
    classesImplemented.SchemaMode = mode;
    // Save the setting
    Properties.Settings.Default.SchemaMode = (mode == SchemaMode.Italy) ? "Italy" : "Domestic";

    // Update the class list view
    UpdateClassListView();

    // Re-initialize forms that use the XmlEditor so they load the new schema into the dll
    editCommand = new FormEditCommand();
    editCommand.EnableSaveUserXml(xmlSaveDefault);
    editResponse = new FormEditResponse();
    // Only reinstantiate the form if it has been created.
    if(licensePayloadForm != null)
    {
        licensePayloadForm = new FormLicensePayload();
    }

    // Update responses tree view
    treeViewResponses.Nodes.Clear();
    var rootTreeNode = treeViewResponses.AddTreeNode(treeViewResponses.Nodes, "all", 0,
    classesImplemented.All.SendResponses ? CheckBoxState.Checked : CheckBoxState.Unchecked);
    foreach(var currClass in classesImplemented.ClassesInCurrentMode())
    {
        if(currClass.HasResponses())
        {
            var clsTreeNode = treeViewResponses.AddTreeNode(rootTreeNode.Nodes, currClass.Name, 0,
                currClass.SendResponses ? CheckBoxState.Checked : CheckBoxState.Unchecked);
            foreach(var resp in classesImplemented.ResponsesInCurrentMode(currClass.Name))
            {
                treeViewResponses.AddTreeNode(clsTreeNode.Nodes, String.Format("{0}:{1} - {0}:{2}", resp.Namespace, resp.EgmRequest, resp.Name), 0,
                    (resp.SendResponse && !String.IsNullOrEmpty(resp.ResponseXml)) ? CheckBoxState.Checked : CheckBoxState.Unchecked);
            }
        }
    }
    treeViewResponses.Nodes[0].Nodes[0].EnsureVisible();

    Cursor.Current = Cursors.Default;

    if(descriptorCheckBox)
    {
        int egmIndex = GetSelectedEgmIndex();
        if(egmIndex > -1)
        {
            EgmHostList[egmIndex].Host.UpdateDeviceIds();
        }
    }
    AddAnalytics("Custom command", "Change schema mode");
}
}

/// <summary>
/// Add an analytics event.
/// </summary>
/// <param name="key">The event key.</param>
/// <param name="value">The event value.</param>
private void AddAnalytics(string key, string value)
{
try
{
    AnalyticsSession.AddEntry(EntryType.EVENT, key, value);
}
catch(Exception) { }
}

#endregion Private Methods
}
}