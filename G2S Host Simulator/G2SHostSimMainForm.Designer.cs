namespace G2S_Host_Simulator {
    partial class G2SHostSimMainForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            try
            {
                base.Dispose(disposing);
            }
            catch
            {
            }
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(G2SHostSimMainForm));
            this.OptionsGroupBox = new System.Windows.Forms.GroupBox();
            this.OptionsTabControl = new System.Windows.Forms.TabControl();
            this.MainTabPage = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBoxCommunications = new System.Windows.Forms.GroupBox();
            this.SecurityIcon = new System.Windows.Forms.PictureBox();
            this.DescriptorCheckBox = new System.Windows.Forms.CheckBox();
            this.SyncCheckBox = new System.Windows.Forms.CheckBox();
            this.SendCmd2ClientCheckBox = new System.Windows.Forms.CheckBox();
            this.ServerPortTextBox = new System.Windows.Forms.TextBox();
            this.ServerPortLabel = new System.Windows.Forms.Label();
            this.CleanUpCheckBox = new System.Windows.Forms.CheckBox();
            this.g2sAckTabPage = new System.Windows.Forms.TabPage();
            this.checkBoxValidateCommandIds = new System.Windows.Forms.CheckBox();
            this.checkBoxSendG2SAck = new System.Windows.Forms.CheckBox();
            this.g2sAckGroupBox = new System.Windows.Forms.GroupBox();
            this.g2sAckLabel0 = new System.Windows.Forms.Label();
            this.g2sAckLabel3 = new System.Windows.Forms.Label();
            this.g2sAckLabel4 = new System.Windows.Forms.Label();
            this.g2sAckComboBox0 = new System.Windows.Forms.ComboBox();
            this.g2sAckListBox = new System.Windows.Forms.ListBox();
            this.g2sAckLabel1 = new System.Windows.Forms.Label();
            this.g2sAckLabel2 = new System.Windows.Forms.Label();
            this.g2sAckComboBox1 = new System.Windows.Forms.ComboBox();
            this.tabPageResponses = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tabPageRequests = new System.Windows.Forms.TabPage();
            this.labelTimeToLiveMeasurement = new System.Windows.Forms.Label();
            this.textBoxTimeToLive = new System.Windows.Forms.TextBox();
            this.labelTimeToLive = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.overrideDevIdCheckBox = new System.Windows.Forms.CheckBox();
            this.comboBoxSessionMore = new System.Windows.Forms.ComboBox();
            this.comboBoxSessionRetry = new System.Windows.Forms.ComboBox();
            this.comboBoxSessionType = new System.Windows.Forms.ComboBox();
            this.labelSessionMore = new System.Windows.Forms.Label();
            this.labelSessionRetry = new System.Windows.Forms.Label();
            this.labelSessionType = new System.Windows.Forms.Label();
            this.tabProgAndPC = new System.Windows.Forms.TabPage();
            this.txbMPInterval = new System.Windows.Forms.TextBox();
            this.ckbMPHeartbeat = new System.Windows.Forms.CheckBox();
            this.txbPCInterval = new System.Windows.Forms.TextBox();
            this.txbIPInterval = new System.Windows.Forms.TextBox();
            this.txbSetProgValue = new System.Windows.Forms.TextBox();
            this.btnEditIpStateValue = new System.Windows.Forms.Button();
            this.ckbIPHeartbeat = new System.Windows.Forms.CheckBox();
            this.lblHeartbeat = new System.Windows.Forms.Label();
            this.ckbPCHeartbeat = new System.Windows.Forms.CheckBox();
            this.btnEditProgValue = new System.Windows.Forms.Button();
            this.ckbSetProgValue = new System.Windows.Forms.CheckBox();
            this.buttonEditResponse = new System.Windows.Forms.Button();
            this.StateImageList = new System.Windows.Forms.ImageList(this.components);
            this.ConnectedEGMsGgroupBox = new System.Windows.Forms.GroupBox();
            this.ConnectedEGMsListView = new System.Windows.Forms.ListView();
            this.EGMHostIndexColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.EGMIDColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.EGMIPAddressColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.HostIDColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ConnectedOnColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.mnu_DeleteEGM = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuItem_DeleteEGM = new System.Windows.Forms.ToolStripMenuItem();
            this.ClassesGroupBox = new System.Windows.Forms.GroupBox();
            this.cmbBox = new System.Windows.Forms.ComboBox();
            this.ClassesListView = new System.Windows.Forms.ListView();
            this.ClassColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.IDColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.CommandsGroupBox = new System.Windows.Forms.GroupBox();
            this.TLPCommands = new System.Windows.Forms.TableLayoutPanel();
            this.CommandsListView = new System.Windows.Forms.ListView();
            this.CommandColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TLPCommandsButtons = new System.Windows.Forms.TableLayoutPanel();
            this.SendCommandButton = new System.Windows.Forms.Button();
            this.SendRawXMLButton = new System.Windows.Forms.Button();
            this.TransactionsGroupBox = new System.Windows.Forms.GroupBox();
            this.G2SMessagesListView = new System.Windows.Forms.ListView();
            this.EGMIDColumnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.MessageColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DevIdColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.CmdIDColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SessionIDColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.CommDirectionColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DateColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.viewSelectedMessagesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteAllMessagesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteSelectedMessagesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resendSelectedMessagesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editAndResendSelectedMessageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveEventsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveSelectedEventsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAllEventsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.EventsGroupBox = new System.Windows.Forms.GroupBox();
            this.EventsListView = new System.Windows.Forms.ListView();
            this.EGMId_ColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DeviceClassColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DeviceIdColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.EventIdColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.EventCodeColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.EventTitleColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.EventTimeColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ErrorsGroupBox = new System.Windows.Forms.GroupBox();
            this.ErrorsListView = new System.Windows.Forms.ListView();
            this.EGM_IDColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ErrorCodeColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ErrorTitleColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ErrorDateColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.CleanUpTimer = new System.Windows.Forms.Timer(this.components);
            this.MainMenu = new System.Windows.Forms.MenuStrip();
            this.scriptToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.runToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.startupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.configToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.promptForUpdatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.getGamePlayThemesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.getGamePlayDenomsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.filterTransactionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.supportedClassesToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.hideClassesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SaveUserXMLMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.UseOutcomeGeneratorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sendGsaTransportOptionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.schemaModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.defaultToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.italyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.licensePayloadsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.messageSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.uTF8ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.uTF16leToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.uTF16beToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showByteArrayMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hostInboundQueueSizeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.securityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importTranscriptsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewHelpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.LicensingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.installCertificateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.WarnLicenseExpiredToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addOrEditG2SClassesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lastMessageSizeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.LoopTimer = new System.Windows.Forms.Timer(this.components);
            this.g2sAckTimer = new System.Windows.Forms.Timer(this.components);
            this.TLPMain = new System.Windows.Forms.TableLayoutPanel();
            this.TLPTopLeft = new System.Windows.Forms.TableLayoutPanel();
            this.TLPBottomLeft = new System.Windows.Forms.TableLayoutPanel();
            this.TLPBottomRight = new System.Windows.Forms.TableLayoutPanel();
            this.playerContextTimer = new System.Windows.Forms.Timer(this.components);
            this.ProgressiveTimer = new System.Windows.Forms.Timer(this.components);
            this.InformedPlayerTimer = new System.Windows.Forms.Timer(this.components);
            this.MysteryProgTimer = new System.Windows.Forms.Timer(this.components);
            this.OptionsGroupBox.SuspendLayout();
            this.OptionsTabControl.SuspendLayout();
            this.MainTabPage.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBoxCommunications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SecurityIcon)).BeginInit();
            this.g2sAckTabPage.SuspendLayout();
            this.g2sAckGroupBox.SuspendLayout();
            this.tabPageResponses.SuspendLayout();
            this.tabPageRequests.SuspendLayout();
            this.tabProgAndPC.SuspendLayout();
            this.ConnectedEGMsGgroupBox.SuspendLayout();
            this.mnu_DeleteEGM.SuspendLayout();
            this.ClassesGroupBox.SuspendLayout();
            this.CommandsGroupBox.SuspendLayout();
            this.TLPCommands.SuspendLayout();
            this.TLPCommandsButtons.SuspendLayout();
            this.TransactionsGroupBox.SuspendLayout();
            this.contextMenuStrip.SuspendLayout();
            this.EventsGroupBox.SuspendLayout();
            this.ErrorsGroupBox.SuspendLayout();
            this.MainMenu.SuspendLayout();
            this.TLPMain.SuspendLayout();
            this.TLPTopLeft.SuspendLayout();
            this.TLPBottomLeft.SuspendLayout();
            this.TLPBottomRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // OptionsGroupBox
            // 
            this.OptionsGroupBox.BackColor = System.Drawing.Color.Transparent;
            this.OptionsGroupBox.Controls.Add(this.OptionsTabControl);
            this.OptionsGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OptionsGroupBox.Location = new System.Drawing.Point(4, 5);
            this.OptionsGroupBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.OptionsGroupBox.Name = "OptionsGroupBox";
            this.OptionsGroupBox.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.OptionsGroupBox.Size = new System.Drawing.Size(494, 292);
            this.OptionsGroupBox.TabIndex = 15;
            this.OptionsGroupBox.TabStop = false;
            this.OptionsGroupBox.Text = "Options";
            // 
            // OptionsTabControl
            // 
            this.OptionsTabControl.Controls.Add(this.MainTabPage);
            this.OptionsTabControl.Controls.Add(this.g2sAckTabPage);
            this.OptionsTabControl.Controls.Add(this.tabPageResponses);
            this.OptionsTabControl.Controls.Add(this.tabPageRequests);
            this.OptionsTabControl.Controls.Add(this.tabProgAndPC);
            this.OptionsTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OptionsTabControl.Location = new System.Drawing.Point(4, 24);
            this.OptionsTabControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.OptionsTabControl.Name = "OptionsTabControl";
            this.OptionsTabControl.SelectedIndex = 0;
            this.OptionsTabControl.Size = new System.Drawing.Size(486, 263);
            this.OptionsTabControl.TabIndex = 0;
            // 
            // MainTabPage
            // 
            this.MainTabPage.BackColor = System.Drawing.Color.Transparent;
            this.MainTabPage.Controls.Add(this.tableLayoutPanel2);
            this.MainTabPage.Location = new System.Drawing.Point(4, 29);
            this.MainTabPage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MainTabPage.Name = "MainTabPage";
            this.MainTabPage.Size = new System.Drawing.Size(478, 230);
            this.MainTabPage.TabIndex = 1;
            this.MainTabPage.Text = "main";
            this.MainTabPage.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.groupBoxCommunications, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.CleanUpCheckBox, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(478, 230);
            this.tableLayoutPanel2.TabIndex = 3;
            // 
            // groupBoxCommunications
            // 
            this.groupBoxCommunications.Controls.Add(this.SecurityIcon);
            this.groupBoxCommunications.Controls.Add(this.DescriptorCheckBox);
            this.groupBoxCommunications.Controls.Add(this.SyncCheckBox);
            this.groupBoxCommunications.Controls.Add(this.SendCmd2ClientCheckBox);
            this.groupBoxCommunications.Controls.Add(this.ServerPortTextBox);
            this.groupBoxCommunications.Controls.Add(this.ServerPortLabel);
            this.groupBoxCommunications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxCommunications.Location = new System.Drawing.Point(4, 5);
            this.groupBoxCommunications.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBoxCommunications.Name = "groupBoxCommunications";
            this.groupBoxCommunications.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBoxCommunications.Size = new System.Drawing.Size(470, 185);
            this.groupBoxCommunications.TabIndex = 0;
            this.groupBoxCommunications.TabStop = false;
            this.groupBoxCommunications.Text = "communications";
            // 
            // SecurityIcon
            // 
            this.SecurityIcon.Image = global::G2S_Host_Simulator.Properties.Resources.LockIcon;
            this.SecurityIcon.Location = new System.Drawing.Point(422, 31);
            this.SecurityIcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.SecurityIcon.Name = "SecurityIcon";
            this.SecurityIcon.Size = new System.Drawing.Size(27, 28);
            this.SecurityIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.SecurityIcon.TabIndex = 5;
            this.SecurityIcon.TabStop = false;
            // 
            // DescriptorCheckBox
            // 
            this.DescriptorCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.DescriptorCheckBox.Checked = global::G2S_Host_Simulator.Properties.Settings.Default.chkGetDeviceIds;
            this.DescriptorCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.DescriptorCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::G2S_Host_Simulator.Properties.Settings.Default, "chkGetDeviceIds", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.DescriptorCheckBox.Location = new System.Drawing.Point(9, 106);
            this.DescriptorCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.DescriptorCheckBox.Name = "DescriptorCheckBox";
            this.DescriptorCheckBox.Size = new System.Drawing.Size(402, 28);
            this.DescriptorCheckBox.TabIndex = 2;
            this.DescriptorCheckBox.Text = "Get device IDs";
            this.DescriptorCheckBox.UseVisualStyleBackColor = true;
            // 
            // SyncCheckBox
            // 
            this.SyncCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.SyncCheckBox.Checked = global::G2S_Host_Simulator.Properties.Settings.Default.chkEnableEGMInSync;
            this.SyncCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.SyncCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::G2S_Host_Simulator.Properties.Settings.Default, "chkEnableEGMInSync", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.SyncCheckBox.Location = new System.Drawing.Point(9, 69);
            this.SyncCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.SyncCheckBox.Name = "SyncCheckBox";
            this.SyncCheckBox.Size = new System.Drawing.Size(402, 28);
            this.SyncCheckBox.TabIndex = 1;
            this.SyncCheckBox.Text = "Enable an EGM in sync state";
            this.SyncCheckBox.UseVisualStyleBackColor = true;
            // 
            // SendCmd2ClientCheckBox
            // 
            this.SendCmd2ClientCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.SendCmd2ClientCheckBox.Checked = global::G2S_Host_Simulator.Properties.Settings.Default.chkSendCmd2ClientPort;
            this.SendCmd2ClientCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::G2S_Host_Simulator.Properties.Settings.Default, "chkSendCmd2ClientPort", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.SendCmd2ClientCheckBox.Location = new System.Drawing.Point(9, 143);
            this.SendCmd2ClientCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.SendCmd2ClientCheckBox.Name = "SendCmd2ClientCheckBox";
            this.SendCmd2ClientCheckBox.Size = new System.Drawing.Size(402, 26);
            this.SendCmd2ClientCheckBox.TabIndex = 3;
            this.SendCmd2ClientCheckBox.Text = "Send command to EGM\'s client port as well";
            this.SendCmd2ClientCheckBox.UseVisualStyleBackColor = true;
            // 
            // ServerPortTextBox
            // 
            this.ServerPortTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::G2S_Host_Simulator.Properties.Settings.Default, "txtServerTCPPort", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ServerPortTextBox.Location = new System.Drawing.Point(260, 29);
            this.ServerPortTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ServerPortTextBox.MaxLength = 5;
            this.ServerPortTextBox.Name = "ServerPortTextBox";
            this.ServerPortTextBox.Size = new System.Drawing.Size(148, 26);
            this.ServerPortTextBox.TabIndex = 0;
            this.ServerPortTextBox.Text = global::G2S_Host_Simulator.Properties.Settings.Default.txtServerTCPPort;
            this.ServerPortTextBox.WordWrap = false;
            this.ServerPortTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ServerPortTextBox_KeyDown);
            this.ServerPortTextBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.ServerPortTextBox_KeyUp);
            this.ServerPortTextBox.Leave += new System.EventHandler(this.ServerPortTextBox_Leave);
            // 
            // ServerPortLabel
            // 
            this.ServerPortLabel.AutoSize = true;
            this.ServerPortLabel.Location = new System.Drawing.Point(10, 34);
            this.ServerPortLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ServerPortLabel.Name = "ServerPortLabel";
            this.ServerPortLabel.Size = new System.Drawing.Size(122, 20);
            this.ServerPortLabel.TabIndex = 0;
            this.ServerPortLabel.Text = "Server TCP Port";
            // 
            // CleanUpCheckBox
            // 
            this.CleanUpCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CleanUpCheckBox.Checked = global::G2S_Host_Simulator.Properties.Settings.Default.chkRemoveOldMessages;
            this.CleanUpCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::G2S_Host_Simulator.Properties.Settings.Default, "chkRemoveOldMessages", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.CleanUpCheckBox.Location = new System.Drawing.Point(14, 195);
            this.CleanUpCheckBox.Margin = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.CleanUpCheckBox.Name = "CleanUpCheckBox";
            this.CleanUpCheckBox.Size = new System.Drawing.Size(402, 26);
            this.CleanUpCheckBox.TabIndex = 4;
            this.CleanUpCheckBox.Text = "Remove messages older than 5 minutes";
            this.CleanUpCheckBox.UseVisualStyleBackColor = true;
            this.CleanUpCheckBox.CheckedChanged += new System.EventHandler(this.CleanUpCheckBox_CheckedChanged);
            // 
            // g2sAckTabPage
            // 
            this.g2sAckTabPage.Controls.Add(this.checkBoxValidateCommandIds);
            this.g2sAckTabPage.Controls.Add(this.checkBoxSendG2SAck);
            this.g2sAckTabPage.Controls.Add(this.g2sAckGroupBox);
            this.g2sAckTabPage.Location = new System.Drawing.Point(4, 29);
            this.g2sAckTabPage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.g2sAckTabPage.Name = "g2sAckTabPage";
            this.g2sAckTabPage.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.g2sAckTabPage.Size = new System.Drawing.Size(478, 230);
            this.g2sAckTabPage.TabIndex = 2;
            this.g2sAckTabPage.Text = "g2sAck";
            this.g2sAckTabPage.ToolTipText = "g2sAck";
            this.g2sAckTabPage.UseVisualStyleBackColor = true;
            // 
            // checkBoxValidateCommandIds
            // 
            this.checkBoxValidateCommandIds.AutoSize = true;
            this.checkBoxValidateCommandIds.Checked = true;
            this.checkBoxValidateCommandIds.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxValidateCommandIds.Location = new System.Drawing.Point(176, 4);
            this.checkBoxValidateCommandIds.Name = "checkBoxValidateCommandIds";
            this.checkBoxValidateCommandIds.Size = new System.Drawing.Size(196, 24);
            this.checkBoxValidateCommandIds.TabIndex = 11;
            this.checkBoxValidateCommandIds.Text = "Validate Command Ids";
            this.checkBoxValidateCommandIds.UseVisualStyleBackColor = true;
            // 
            // checkBoxSendG2SAck
            // 
            this.checkBoxSendG2SAck.AutoSize = true;
            this.checkBoxSendG2SAck.Checked = global::G2S_Host_Simulator.Properties.Settings.Default.checkBoxSendG2SAck;
            this.checkBoxSendG2SAck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxSendG2SAck.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::G2S_Host_Simulator.Properties.Settings.Default, "checkBoxSendG2SAck", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.checkBoxSendG2SAck.Location = new System.Drawing.Point(18, 5);
            this.checkBoxSendG2SAck.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.checkBoxSendG2SAck.Name = "checkBoxSendG2SAck";
            this.checkBoxSendG2SAck.Size = new System.Drawing.Size(130, 24);
            this.checkBoxSendG2SAck.TabIndex = 10;
            this.checkBoxSendG2SAck.Text = "Send g2sAck";
            this.checkBoxSendG2SAck.UseVisualStyleBackColor = true;
            this.checkBoxSendG2SAck.CheckedChanged += new System.EventHandler(this.checkBoxSendG2SAck_CheckedChanged);
            // 
            // g2sAckGroupBox
            // 
            this.g2sAckGroupBox.Controls.Add(this.g2sAckLabel0);
            this.g2sAckGroupBox.Controls.Add(this.g2sAckLabel3);
            this.g2sAckGroupBox.Controls.Add(this.g2sAckLabel4);
            this.g2sAckGroupBox.Controls.Add(this.g2sAckComboBox0);
            this.g2sAckGroupBox.Controls.Add(this.g2sAckListBox);
            this.g2sAckGroupBox.Controls.Add(this.g2sAckLabel1);
            this.g2sAckGroupBox.Controls.Add(this.g2sAckLabel2);
            this.g2sAckGroupBox.Controls.Add(this.g2sAckComboBox1);
            this.g2sAckGroupBox.Location = new System.Drawing.Point(4, 31);
            this.g2sAckGroupBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.g2sAckGroupBox.Name = "g2sAckGroupBox";
            this.g2sAckGroupBox.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.g2sAckGroupBox.Size = new System.Drawing.Size(464, 169);
            this.g2sAckGroupBox.TabIndex = 9;
            this.g2sAckGroupBox.TabStop = false;
            this.g2sAckGroupBox.Text = "Send the next ... g2sAck with the selected error code";
            // 
            // g2sAckLabel0
            // 
            this.g2sAckLabel0.AutoSize = true;
            this.g2sAckLabel0.Location = new System.Drawing.Point(9, 32);
            this.g2sAckLabel0.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.g2sAckLabel0.Name = "g2sAckLabel0";
            this.g2sAckLabel0.Size = new System.Drawing.Size(67, 20);
            this.g2sAckLabel0.TabIndex = 3;
            this.g2sAckLabel0.Text = "EGM ID";
            // 
            // g2sAckLabel3
            // 
            this.g2sAckLabel3.AutoSize = true;
            this.g2sAckLabel3.Location = new System.Drawing.Point(102, 134);
            this.g2sAckLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.g2sAckLabel3.Name = "g2sAckLabel3";
            this.g2sAckLabel3.Size = new System.Drawing.Size(42, 20);
            this.g2sAckLabel3.TabIndex = 6;
            this.g2sAckLabel3.Text = "label";
            // 
            // g2sAckLabel4
            // 
            this.g2sAckLabel4.AutoSize = true;
            this.g2sAckLabel4.Location = new System.Drawing.Point(291, 32);
            this.g2sAckLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.g2sAckLabel4.Name = "g2sAckLabel4";
            this.g2sAckLabel4.Size = new System.Drawing.Size(70, 20);
            this.g2sAckLabel4.TabIndex = 7;
            this.g2sAckLabel4.Text = "g2sAcks";
            // 
            // g2sAckComboBox0
            // 
            this.g2sAckComboBox0.FormattingEnabled = true;
            this.g2sAckComboBox0.Location = new System.Drawing.Point(102, 28);
            this.g2sAckComboBox0.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.g2sAckComboBox0.Name = "g2sAckComboBox0";
            this.g2sAckComboBox0.Size = new System.Drawing.Size(162, 28);
            this.g2sAckComboBox0.TabIndex = 0;
            this.g2sAckComboBox0.Enter += new System.EventHandler(this.g2sAckComboBox0_Enter);
            // 
            // g2sAckListBox
            // 
            this.g2sAckListBox.FormattingEnabled = true;
            this.g2sAckListBox.ItemHeight = 20;
            this.g2sAckListBox.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20"});
            this.g2sAckListBox.Location = new System.Drawing.Point(372, 31);
            this.g2sAckListBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.g2sAckListBox.Name = "g2sAckListBox";
            this.g2sAckListBox.Size = new System.Drawing.Size(64, 64);
            this.g2sAckListBox.TabIndex = 2;
            this.g2sAckListBox.SelectedIndexChanged += new System.EventHandler(this.g2sAckListBox_SelectedIndexChanged);
            // 
            // g2sAckLabel1
            // 
            this.g2sAckLabel1.AutoSize = true;
            this.g2sAckLabel1.Location = new System.Drawing.Point(9, 83);
            this.g2sAckLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.g2sAckLabel1.Name = "g2sAckLabel1";
            this.g2sAckLabel1.Size = new System.Drawing.Size(86, 20);
            this.g2sAckLabel1.TabIndex = 4;
            this.g2sAckLabel1.Text = "Error Code";
            // 
            // g2sAckLabel2
            // 
            this.g2sAckLabel2.AutoSize = true;
            this.g2sAckLabel2.Location = new System.Drawing.Point(9, 134);
            this.g2sAckLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.g2sAckLabel2.Name = "g2sAckLabel2";
            this.g2sAckLabel2.Size = new System.Drawing.Size(78, 20);
            this.g2sAckLabel2.TabIndex = 5;
            this.g2sAckLabel2.Text = "Error Text";
            // 
            // g2sAckComboBox1
            // 
            this.g2sAckComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.g2sAckComboBox1.FormattingEnabled = true;
            this.g2sAckComboBox1.Items.AddRange(new object[] {
            "G2S_MSX001",
            "G2S_MSX002",
            "G2S_MSX003",
            "G2S_MSX004",
            "G2S_MSX005",
            "G2S_MSX006",
            "G2S_MSX007",
            "HTTP_403"});
            this.g2sAckComboBox1.Location = new System.Drawing.Point(102, 78);
            this.g2sAckComboBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.g2sAckComboBox1.Name = "g2sAckComboBox1";
            this.g2sAckComboBox1.Size = new System.Drawing.Size(162, 28);
            this.g2sAckComboBox1.TabIndex = 1;
            this.g2sAckComboBox1.SelectedIndexChanged += new System.EventHandler(this.g2sAckComboBox1_SelectedIndexChanged);
            // 
            // tabPageResponses
            // 
            this.tabPageResponses.Controls.Add(this.tableLayoutPanel1);
            this.tabPageResponses.Location = new System.Drawing.Point(4, 29);
            this.tabPageResponses.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPageResponses.Name = "tabPageResponses";
            this.tabPageResponses.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPageResponses.Size = new System.Drawing.Size(478, 230);
            this.tabPageResponses.TabIndex = 6;
            this.tabPageResponses.Text = "responses";
            this.tabPageResponses.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Size = new System.Drawing.Size(300, 154);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tabPageRequests
            // 
            this.tabPageRequests.Controls.Add(this.labelTimeToLiveMeasurement);
            this.tabPageRequests.Controls.Add(this.textBoxTimeToLive);
            this.tabPageRequests.Controls.Add(this.labelTimeToLive);
            this.tabPageRequests.Controls.Add(this.label1);
            this.tabPageRequests.Controls.Add(this.overrideDevIdCheckBox);
            this.tabPageRequests.Controls.Add(this.comboBoxSessionMore);
            this.tabPageRequests.Controls.Add(this.comboBoxSessionRetry);
            this.tabPageRequests.Controls.Add(this.comboBoxSessionType);
            this.tabPageRequests.Controls.Add(this.labelSessionMore);
            this.tabPageRequests.Controls.Add(this.labelSessionRetry);
            this.tabPageRequests.Controls.Add(this.labelSessionType);
            this.tabPageRequests.Location = new System.Drawing.Point(4, 29);
            this.tabPageRequests.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPageRequests.Name = "tabPageRequests";
            this.tabPageRequests.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPageRequests.Size = new System.Drawing.Size(478, 230);
            this.tabPageRequests.TabIndex = 7;
            this.tabPageRequests.Text = "requests\' attributes";
            this.tabPageRequests.UseVisualStyleBackColor = true;
            // 
            // labelTimeToLiveMeasurement
            // 
            this.labelTimeToLiveMeasurement.AutoSize = true;
            this.labelTimeToLiveMeasurement.Location = new System.Drawing.Point(206, 129);
            this.labelTimeToLiveMeasurement.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTimeToLiveMeasurement.Name = "labelTimeToLiveMeasurement";
            this.labelTimeToLiveMeasurement.Size = new System.Drawing.Size(257, 20);
            this.labelTimeToLiveMeasurement.TabIndex = 10;
            this.labelTimeToLiveMeasurement.Text = "milliseconds; leave blank to exclude";
            // 
            // textBoxTimeToLive
            // 
            this.textBoxTimeToLive.Location = new System.Drawing.Point(117, 122);
            this.textBoxTimeToLive.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxTimeToLive.Name = "textBoxTimeToLive";
            this.textBoxTimeToLive.Size = new System.Drawing.Size(85, 26);
            this.textBoxTimeToLive.TabIndex = 9;
            this.textBoxTimeToLive.Leave += new System.EventHandler(this.textBoxTimeToLive_Leave);
            // 
            // labelTimeToLive
            // 
            this.labelTimeToLive.AutoSize = true;
            this.labelTimeToLive.Location = new System.Drawing.Point(9, 129);
            this.labelTimeToLive.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTimeToLive.Name = "labelTimeToLive";
            this.labelTimeToLive.Size = new System.Drawing.Size(85, 20);
            this.labelTimeToLive.TabIndex = 8;
            this.labelTimeToLive.Text = "timeToLive";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 166);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(266, 20);
            this.label1.TabIndex = 7;
            this.label1.Text = "Override Device ID (Host Response)";
            // 
            // overrideDevIdCheckBox
            // 
            this.overrideDevIdCheckBox.AutoSize = true;
            this.overrideDevIdCheckBox.Checked = global::G2S_Host_Simulator.Properties.Settings.Default.overrideDevIdCheckBox;
            this.overrideDevIdCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::G2S_Host_Simulator.Properties.Settings.Default, "overrideDevIdCheckBox", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.overrideDevIdCheckBox.Location = new System.Drawing.Point(288, 165);
            this.overrideDevIdCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.overrideDevIdCheckBox.Name = "overrideDevIdCheckBox";
            this.overrideDevIdCheckBox.Size = new System.Drawing.Size(22, 21);
            this.overrideDevIdCheckBox.TabIndex = 6;
            this.overrideDevIdCheckBox.UseVisualStyleBackColor = true;
            // 
            // comboBoxSessionMore
            // 
            this.comboBoxSessionMore.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::G2S_Host_Simulator.Properties.Settings.Default, "comboBoxSessionMore", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.comboBoxSessionMore.FormattingEnabled = true;
            this.comboBoxSessionMore.Items.AddRange(new object[] {
            "[don\'t include]",
            "true",
            "false"});
            this.comboBoxSessionMore.Location = new System.Drawing.Point(117, 83);
            this.comboBoxSessionMore.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBoxSessionMore.Name = "comboBoxSessionMore";
            this.comboBoxSessionMore.Size = new System.Drawing.Size(180, 28);
            this.comboBoxSessionMore.TabIndex = 5;
            this.comboBoxSessionMore.Text = global::G2S_Host_Simulator.Properties.Settings.Default.comboBoxSessionMore;
            this.comboBoxSessionMore.Leave += new System.EventHandler(this.comboBoxSessionMore_Leave);
            // 
            // comboBoxSessionRetry
            // 
            this.comboBoxSessionRetry.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::G2S_Host_Simulator.Properties.Settings.Default, "comboBoxSessionRetry", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.comboBoxSessionRetry.FormattingEnabled = true;
            this.comboBoxSessionRetry.Items.AddRange(new object[] {
            "[don\'t include]",
            "true",
            "false"});
            this.comboBoxSessionRetry.Location = new System.Drawing.Point(117, 46);
            this.comboBoxSessionRetry.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBoxSessionRetry.Name = "comboBoxSessionRetry";
            this.comboBoxSessionRetry.Size = new System.Drawing.Size(180, 28);
            this.comboBoxSessionRetry.TabIndex = 4;
            this.comboBoxSessionRetry.Text = global::G2S_Host_Simulator.Properties.Settings.Default.comboBoxSessionRetry;
            this.comboBoxSessionRetry.Leave += new System.EventHandler(this.comboBoxSessionRetry_Leave);
            // 
            // comboBoxSessionType
            // 
            this.comboBoxSessionType.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::G2S_Host_Simulator.Properties.Settings.Default, "comboBoxSessionType", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.comboBoxSessionType.FormattingEnabled = true;
            this.comboBoxSessionType.Items.AddRange(new object[] {
            "[don\'t include]",
            "G2S_request",
            "G2S_response",
            "G2S_notification"});
            this.comboBoxSessionType.Location = new System.Drawing.Point(117, 9);
            this.comboBoxSessionType.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBoxSessionType.Name = "comboBoxSessionType";
            this.comboBoxSessionType.Size = new System.Drawing.Size(180, 28);
            this.comboBoxSessionType.TabIndex = 3;
            this.comboBoxSessionType.Text = global::G2S_Host_Simulator.Properties.Settings.Default.comboBoxSessionType;
            this.comboBoxSessionType.Leave += new System.EventHandler(this.comboBoxSessionType_Leave);
            // 
            // labelSessionMore
            // 
            this.labelSessionMore.AutoSize = true;
            this.labelSessionMore.Location = new System.Drawing.Point(9, 91);
            this.labelSessionMore.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSessionMore.Name = "labelSessionMore";
            this.labelSessionMore.Size = new System.Drawing.Size(99, 20);
            this.labelSessionMore.TabIndex = 2;
            this.labelSessionMore.Text = "sessionMore";
            // 
            // labelSessionRetry
            // 
            this.labelSessionRetry.AutoSize = true;
            this.labelSessionRetry.Location = new System.Drawing.Point(9, 52);
            this.labelSessionRetry.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSessionRetry.Name = "labelSessionRetry";
            this.labelSessionRetry.Size = new System.Drawing.Size(101, 20);
            this.labelSessionRetry.TabIndex = 1;
            this.labelSessionRetry.Text = "sessionRetry";
            // 
            // labelSessionType
            // 
            this.labelSessionType.AutoSize = true;
            this.labelSessionType.Location = new System.Drawing.Point(9, 14);
            this.labelSessionType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSessionType.Name = "labelSessionType";
            this.labelSessionType.Size = new System.Drawing.Size(97, 20);
            this.labelSessionType.TabIndex = 0;
            this.labelSessionType.Text = "sessionType";
            // 
            // tabProgAndPC
            // 
            this.tabProgAndPC.Controls.Add(this.txbMPInterval);
            this.tabProgAndPC.Controls.Add(this.ckbMPHeartbeat);
            this.tabProgAndPC.Controls.Add(this.txbPCInterval);
            this.tabProgAndPC.Controls.Add(this.txbIPInterval);
            this.tabProgAndPC.Controls.Add(this.txbSetProgValue);
            this.tabProgAndPC.Controls.Add(this.btnEditIpStateValue);
            this.tabProgAndPC.Controls.Add(this.ckbIPHeartbeat);
            this.tabProgAndPC.Controls.Add(this.lblHeartbeat);
            this.tabProgAndPC.Controls.Add(this.ckbPCHeartbeat);
            this.tabProgAndPC.Controls.Add(this.btnEditProgValue);
            this.tabProgAndPC.Controls.Add(this.ckbSetProgValue);
            this.tabProgAndPC.Location = new System.Drawing.Point(4, 29);
            this.tabProgAndPC.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabProgAndPC.Name = "tabProgAndPC";
            this.tabProgAndPC.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabProgAndPC.Size = new System.Drawing.Size(478, 230);
            this.tabProgAndPC.TabIndex = 8;
            this.tabProgAndPC.Text = "heartbeats";
            this.tabProgAndPC.UseVisualStyleBackColor = true;
            // 
            // txbMPInterval
            // 
            this.txbMPInterval.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::G2S_Host_Simulator.Properties.Settings.Default, "txbMPInterval", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.txbMPInterval.Location = new System.Drawing.Point(312, 151);
            this.txbMPInterval.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txbMPInterval.Name = "txbMPInterval";
            this.txbMPInterval.Size = new System.Drawing.Size(73, 26);
            this.txbMPInterval.TabIndex = 25;
            this.txbMPInterval.Text = "20000";
            this.txbMPInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txbMPInterval.Leave += new System.EventHandler(this.HostHeartbeat_Changed);
            // 
            // ckbMPHeartbeat
            // 
            this.ckbMPHeartbeat.AutoSize = true;
            this.ckbMPHeartbeat.Checked = global::G2S_Host_Simulator.Properties.Settings.Default.ckbMPHeartbeat;
            this.ckbMPHeartbeat.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::G2S_Host_Simulator.Properties.Settings.Default, "ckbMPHeartbeat", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ckbMPHeartbeat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ckbMPHeartbeat.Location = new System.Drawing.Point(9, 157);
            this.ckbMPHeartbeat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ckbMPHeartbeat.Name = "ckbMPHeartbeat";
            this.ckbMPHeartbeat.Size = new System.Drawing.Size(217, 24);
            this.ckbMPHeartbeat.TabIndex = 24;
            this.ckbMPHeartbeat.Text = "mystery.getMysteryStatus";
            this.ckbMPHeartbeat.UseVisualStyleBackColor = true;
            this.ckbMPHeartbeat.CheckedChanged += new System.EventHandler(this.HostHeartbeat_Changed);
            // 
            // txbPCInterval
            // 
            this.txbPCInterval.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::G2S_Host_Simulator.Properties.Settings.Default, "txbPCInterval", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.txbPCInterval.Location = new System.Drawing.Point(312, 77);
            this.txbPCInterval.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txbPCInterval.Name = "txbPCInterval";
            this.txbPCInterval.Size = new System.Drawing.Size(73, 26);
            this.txbPCInterval.TabIndex = 3;
            this.txbPCInterval.Text = "30000";
            this.txbPCInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txbPCInterval.Leave += new System.EventHandler(this.HostHeartbeat_Changed);
            // 
            // txbIPInterval
            // 
            this.txbIPInterval.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::G2S_Host_Simulator.Properties.Settings.Default, "txbIPInterval", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.txbIPInterval.Location = new System.Drawing.Point(312, 114);
            this.txbIPInterval.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txbIPInterval.Name = "txbIPInterval";
            this.txbIPInterval.Size = new System.Drawing.Size(73, 26);
            this.txbIPInterval.TabIndex = 22;
            this.txbIPInterval.Text = "30000";
            this.txbIPInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txbIPInterval.Leave += new System.EventHandler(this.HostHeartbeat_Changed);
            // 
            // txbSetProgValue
            // 
            this.txbSetProgValue.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::G2S_Host_Simulator.Properties.Settings.Default, "txbSetProgValue", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.txbSetProgValue.Location = new System.Drawing.Point(312, 40);
            this.txbSetProgValue.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txbSetProgValue.Name = "txbSetProgValue";
            this.txbSetProgValue.Size = new System.Drawing.Size(73, 26);
            this.txbSetProgValue.TabIndex = 17;
            this.txbSetProgValue.Text = "30000";
            this.txbSetProgValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txbSetProgValue.Leave += new System.EventHandler(this.HostHeartbeat_Changed);
            // 
            // btnEditIpStateValue
            // 
            this.btnEditIpStateValue.AutoSize = true;
            this.btnEditIpStateValue.Location = new System.Drawing.Point(406, 114);
            this.btnEditIpStateValue.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnEditIpStateValue.Name = "btnEditIpStateValue";
            this.btnEditIpStateValue.Size = new System.Drawing.Size(70, 46);
            this.btnEditIpStateValue.TabIndex = 23;
            this.btnEditIpStateValue.Text = "Edit";
            this.btnEditIpStateValue.UseVisualStyleBackColor = true;
            this.btnEditIpStateValue.Click += new System.EventHandler(this.btnEditIpStateValue_Click);
            // 
            // ckbIPHeartbeat
            // 
            this.ckbIPHeartbeat.AutoSize = true;
            this.ckbIPHeartbeat.Checked = global::G2S_Host_Simulator.Properties.Settings.Default.ckbIPHeartbeat;
            this.ckbIPHeartbeat.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::G2S_Host_Simulator.Properties.Settings.Default, "ckbIPHeartbeat", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ckbIPHeartbeat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ckbIPHeartbeat.Location = new System.Drawing.Point(9, 120);
            this.ckbIPHeartbeat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ckbIPHeartbeat.Name = "ckbIPHeartbeat";
            this.ckbIPHeartbeat.Size = new System.Drawing.Size(219, 24);
            this.ckbIPHeartbeat.TabIndex = 21;
            this.ckbIPHeartbeat.Text = "informedPlayer.setIpState";
            this.ckbIPHeartbeat.UseVisualStyleBackColor = true;
            this.ckbIPHeartbeat.CheckedChanged += new System.EventHandler(this.HostHeartbeat_Changed);
            // 
            // lblHeartbeat
            // 
            this.lblHeartbeat.AutoSize = true;
            this.lblHeartbeat.Location = new System.Drawing.Point(4, 11);
            this.lblHeartbeat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeartbeat.Name = "lblHeartbeat";
            this.lblHeartbeat.Size = new System.Drawing.Size(442, 20);
            this.lblHeartbeat.TabIndex = 20;
            this.lblHeartbeat.Text = "Command                                                  Interval (ms)  Edit XML";
            // 
            // ckbPCHeartbeat
            // 
            this.ckbPCHeartbeat.AutoSize = true;
            this.ckbPCHeartbeat.Checked = global::G2S_Host_Simulator.Properties.Settings.Default.ckbPCHeartbeat;
            this.ckbPCHeartbeat.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::G2S_Host_Simulator.Properties.Settings.Default, "ckbPCHeartbeat", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ckbPCHeartbeat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ckbPCHeartbeat.Location = new System.Drawing.Point(9, 83);
            this.ckbPCHeartbeat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ckbPCHeartbeat.Name = "ckbPCHeartbeat";
            this.ckbPCHeartbeat.Size = new System.Drawing.Size(305, 24);
            this.ckbPCHeartbeat.TabIndex = 1;
            this.ckbPCHeartbeat.Text = "playerContext.playerContextHeartbeat";
            this.ckbPCHeartbeat.UseVisualStyleBackColor = true;
            this.ckbPCHeartbeat.CheckedChanged += new System.EventHandler(this.HostHeartbeat_Changed);
            // 
            // btnEditProgValue
            // 
            this.btnEditProgValue.AutoSize = true;
            this.btnEditProgValue.Location = new System.Drawing.Point(406, 37);
            this.btnEditProgValue.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnEditProgValue.Name = "btnEditProgValue";
            this.btnEditProgValue.Size = new System.Drawing.Size(70, 46);
            this.btnEditProgValue.TabIndex = 19;
            this.btnEditProgValue.Text = "Edit";
            this.btnEditProgValue.UseVisualStyleBackColor = true;
            this.btnEditProgValue.Click += new System.EventHandler(this.btnEditProgValue_Click);
            // 
            // ckbSetProgValue
            // 
            this.ckbSetProgValue.AutoSize = true;
            this.ckbSetProgValue.Checked = global::G2S_Host_Simulator.Properties.Settings.Default.ckbSetProgValue;
            this.ckbSetProgValue.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::G2S_Host_Simulator.Properties.Settings.Default, "ckbSetProgValue", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ckbSetProgValue.Location = new System.Drawing.Point(9, 46);
            this.ckbSetProgValue.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ckbSetProgValue.Name = "ckbSetProgValue";
            this.ckbSetProgValue.Size = new System.Drawing.Size(265, 24);
            this.ckbSetProgValue.TabIndex = 15;
            this.ckbSetProgValue.Text = "progressive.setProgressiveValue";
            this.ckbSetProgValue.UseVisualStyleBackColor = true;
            this.ckbSetProgValue.CheckedChanged += new System.EventHandler(this.HostHeartbeat_Changed);
            // 
            // buttonEditResponse
            // 
            this.buttonEditResponse.AutoSize = true;
            this.buttonEditResponse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonEditResponse.Enabled = false;
            this.buttonEditResponse.Location = new System.Drawing.Point(3, 101);
            this.buttonEditResponse.Name = "buttonEditResponse";
            this.buttonEditResponse.Size = new System.Drawing.Size(303, 23);
            this.buttonEditResponse.TabIndex = 0;
            this.buttonEditResponse.Text = "Edit Response";
            this.buttonEditResponse.UseVisualStyleBackColor = true;
            this.buttonEditResponse.Click += new System.EventHandler(this.buttonEditResponse_Click);
            // 
            // StateImageList
            // 
            this.StateImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("StateImageList.ImageStream")));
            this.StateImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.StateImageList.Images.SetKeyName(0, "None.bmp");
            this.StateImageList.Images.SetKeyName(1, "Unchecked.bmp");
            this.StateImageList.Images.SetKeyName(2, "Checked.bmp");
            this.StateImageList.Images.SetKeyName(3, "Indeterminate.bmp");
            // 
            // ConnectedEGMsGgroupBox
            // 
            this.ConnectedEGMsGgroupBox.Controls.Add(this.ConnectedEGMsListView);
            this.ConnectedEGMsGgroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ConnectedEGMsGgroupBox.Location = new System.Drawing.Point(4, 307);
            this.ConnectedEGMsGgroupBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ConnectedEGMsGgroupBox.Name = "ConnectedEGMsGgroupBox";
            this.ConnectedEGMsGgroupBox.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ConnectedEGMsGgroupBox.Size = new System.Drawing.Size(494, 293);
            this.ConnectedEGMsGgroupBox.TabIndex = 19;
            this.ConnectedEGMsGgroupBox.TabStop = false;
            this.ConnectedEGMsGgroupBox.Text = "Connected EGMs";
            // 
            // ConnectedEGMsListView
            // 
            this.ConnectedEGMsListView.BackColor = System.Drawing.Color.LightCyan;
            this.ConnectedEGMsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.EGMHostIndexColumnHeader,
            this.EGMIDColumnHeader,
            this.EGMIPAddressColumnHeader,
            this.HostIDColumnHeader,
            this.ConnectedOnColumnHeader});
            this.ConnectedEGMsListView.ContextMenuStrip = this.mnu_DeleteEGM;
            this.ConnectedEGMsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ConnectedEGMsListView.ForeColor = System.Drawing.Color.Black;
            this.ConnectedEGMsListView.FullRowSelect = true;
            this.ConnectedEGMsListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.ConnectedEGMsListView.HideSelection = false;
            this.ConnectedEGMsListView.Location = new System.Drawing.Point(4, 24);
            this.ConnectedEGMsListView.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ConnectedEGMsListView.MultiSelect = false;
            this.ConnectedEGMsListView.Name = "ConnectedEGMsListView";
            this.ConnectedEGMsListView.Size = new System.Drawing.Size(486, 264);
            this.ConnectedEGMsListView.TabIndex = 10;
            this.ConnectedEGMsListView.UseCompatibleStateImageBehavior = false;
            this.ConnectedEGMsListView.View = System.Windows.Forms.View.Details;
            this.ConnectedEGMsListView.SelectedIndexChanged += new System.EventHandler(this.ConnectedEGMsListView_SelectedIndexChanged);
            // 
            // EGMHostIndexColumnHeader
            // 
            this.EGMHostIndexColumnHeader.Text = "Index";
            this.EGMHostIndexColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthConnectedEGMs0;
            // 
            // EGMIDColumnHeader
            // 
            this.EGMIDColumnHeader.Text = "EGM ID";
            this.EGMIDColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthConnectedEGMs1;
            // 
            // EGMIPAddressColumnHeader
            // 
            this.EGMIPAddressColumnHeader.Text = "EGM IP Address";
            this.EGMIPAddressColumnHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.EGMIPAddressColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthConnectedEGMs2;
            // 
            // HostIDColumnHeader
            // 
            this.HostIDColumnHeader.Text = "Host ID";
            this.HostIDColumnHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.HostIDColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthConnectedEGMs3;
            // 
            // ConnectedOnColumnHeader
            // 
            this.ConnectedOnColumnHeader.Text = "Connected On";
            this.ConnectedOnColumnHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ConnectedOnColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthConnectedEGMs4;
            // 
            // mnu_DeleteEGM
            // 
            this.mnu_DeleteEGM.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mnu_DeleteEGM.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuItem_DeleteEGM});
            this.mnu_DeleteEGM.Name = "mnu_DeleteEGM";
            this.mnu_DeleteEGM.Size = new System.Drawing.Size(177, 36);
            this.mnu_DeleteEGM.Text = "Delete EGM";
            this.mnu_DeleteEGM.Opening += new System.ComponentModel.CancelEventHandler(this.mnu_DeleteEGM_Opening);
            // 
            // mnuItem_DeleteEGM
            // 
            this.mnuItem_DeleteEGM.Name = "mnuItem_DeleteEGM";
            this.mnuItem_DeleteEGM.Size = new System.Drawing.Size(176, 32);
            this.mnuItem_DeleteEGM.Text = "Delete EGM";
            this.mnuItem_DeleteEGM.Click += new System.EventHandler(this.mnuItem_DeleteEGM_Click);
            // 
            // ClassesGroupBox
            // 
            this.ClassesGroupBox.Controls.Add(this.cmbBox);
            this.ClassesGroupBox.Controls.Add(this.ClassesListView);
            this.ClassesGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ClassesGroupBox.Location = new System.Drawing.Point(4, 5);
            this.ClassesGroupBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ClassesGroupBox.Name = "ClassesGroupBox";
            this.ClassesGroupBox.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ClassesGroupBox.Size = new System.Drawing.Size(494, 345);
            this.ClassesGroupBox.TabIndex = 20;
            this.ClassesGroupBox.TabStop = false;
            this.ClassesGroupBox.Text = "Classes";
            // 
            // cmbBox
            // 
            this.cmbBox.BackColor = System.Drawing.Color.PaleTurquoise;
            this.cmbBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBox.FormattingEnabled = true;
            this.cmbBox.Location = new System.Drawing.Point(4, 208);
            this.cmbBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbBox.Name = "cmbBox";
            this.cmbBox.Size = new System.Drawing.Size(238, 28);
            this.cmbBox.TabIndex = 1;
            this.cmbBox.Visible = false;
            this.cmbBox.DropDownClosed += new System.EventHandler(this.cmbBox_Leave);
            this.cmbBox.SelectedValueChanged += new System.EventHandler(this.cmbBox_SelectedValueChanged);
            this.cmbBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbBox_KeyPress);
            this.cmbBox.Leave += new System.EventHandler(this.cmbBox_Leave);
            // 
            // ClassesListView
            // 
            this.ClassesListView.BackColor = System.Drawing.Color.LightCyan;
            this.ClassesListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ClassColumnHeader,
            this.IDColumnHeader});
            this.ClassesListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ClassesListView.FullRowSelect = true;
            this.ClassesListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.ClassesListView.HideSelection = false;
            this.ClassesListView.Location = new System.Drawing.Point(4, 24);
            this.ClassesListView.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ClassesListView.MultiSelect = false;
            this.ClassesListView.Name = "ClassesListView";
            this.ClassesListView.ShowItemToolTips = true;
            this.ClassesListView.Size = new System.Drawing.Size(486, 316);
            this.ClassesListView.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.ClassesListView.TabIndex = 0;
            this.ClassesListView.UseCompatibleStateImageBehavior = false;
            this.ClassesListView.View = System.Windows.Forms.View.Details;
            this.ClassesListView.SelectedIndexChanged += new System.EventHandler(this.ClassesListView_SelectedIndexChanged);
            this.ClassesListView.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ClassesListView_MouseUp);
            // 
            // ClassColumnHeader
            // 
            this.ClassColumnHeader.Text = "Class";
            this.ClassColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthClasses0;
            // 
            // IDColumnHeader
            // 
            this.IDColumnHeader.Text = "ID";
            this.IDColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthClasses1;
            // 
            // CommandsGroupBox
            // 
            this.CommandsGroupBox.Controls.Add(this.TLPCommands);
            this.CommandsGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CommandsGroupBox.Location = new System.Drawing.Point(4, 360);
            this.CommandsGroupBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.CommandsGroupBox.Name = "CommandsGroupBox";
            this.CommandsGroupBox.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.CommandsGroupBox.Size = new System.Drawing.Size(494, 346);
            this.CommandsGroupBox.TabIndex = 21;
            this.CommandsGroupBox.TabStop = false;
            this.CommandsGroupBox.Text = "Commands";
            // 
            // TLPCommands
            // 
            this.TLPCommands.AutoSize = true;
            this.TLPCommands.ColumnCount = 1;
            this.TLPCommands.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TLPCommands.Controls.Add(this.CommandsListView, 0, 0);
            this.TLPCommands.Controls.Add(this.TLPCommandsButtons, 0, 1);
            this.TLPCommands.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TLPCommands.Location = new System.Drawing.Point(4, 24);
            this.TLPCommands.Margin = new System.Windows.Forms.Padding(0);
            this.TLPCommands.Name = "TLPCommands";
            this.TLPCommands.RowCount = 2;
            this.TLPCommands.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TLPCommands.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.TLPCommands.Size = new System.Drawing.Size(486, 317);
            this.TLPCommands.TabIndex = 3;
            // 
            // CommandsListView
            // 
            this.CommandsListView.BackColor = System.Drawing.Color.LightCyan;
            this.CommandsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.CommandColumnHeader});
            this.CommandsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CommandsListView.FullRowSelect = true;
            this.CommandsListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.CommandsListView.HideSelection = false;
            this.CommandsListView.Location = new System.Drawing.Point(4, 5);
            this.CommandsListView.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.CommandsListView.MultiSelect = false;
            this.CommandsListView.Name = "CommandsListView";
            this.CommandsListView.ShowItemToolTips = true;
            this.CommandsListView.Size = new System.Drawing.Size(478, 262);
            this.CommandsListView.TabIndex = 0;
            this.CommandsListView.UseCompatibleStateImageBehavior = false;
            this.CommandsListView.View = System.Windows.Forms.View.Details;
            this.CommandsListView.SelectedIndexChanged += new System.EventHandler(this.CommandsListView_SelectedIndexChanged);
            this.CommandsListView.DoubleClick += new System.EventHandler(this.CommandsListView_DoubleClick);
            // 
            // CommandColumnHeader
            // 
            this.CommandColumnHeader.Width = 310;
            // 
            // TLPCommandsButtons
            // 
            this.TLPCommandsButtons.ColumnCount = 2;
            this.TLPCommandsButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLPCommandsButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLPCommandsButtons.Controls.Add(this.SendCommandButton, 0, 0);
            this.TLPCommandsButtons.Controls.Add(this.SendRawXMLButton, 1, 0);
            this.TLPCommandsButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TLPCommandsButtons.Location = new System.Drawing.Point(0, 272);
            this.TLPCommandsButtons.Margin = new System.Windows.Forms.Padding(0);
            this.TLPCommandsButtons.Name = "TLPCommandsButtons";
            this.TLPCommandsButtons.RowCount = 1;
            this.TLPCommandsButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLPCommandsButtons.Size = new System.Drawing.Size(486, 45);
            this.TLPCommandsButtons.TabIndex = 1;
            // 
            // SendCommandButton
            // 
            this.SendCommandButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.SendCommandButton.Enabled = false;
            this.SendCommandButton.Location = new System.Drawing.Point(101, 5);
            this.SendCommandButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.SendCommandButton.Name = "SendCommandButton";
            this.SendCommandButton.Size = new System.Drawing.Size(138, 35);
            this.SendCommandButton.TabIndex = 1;
            this.SendCommandButton.Text = "Send Command";
            this.SendCommandButton.UseVisualStyleBackColor = true;
            this.SendCommandButton.Click += new System.EventHandler(this.SendCommandButton_Click);
            // 
            // SendRawXMLButton
            // 
            this.SendRawXMLButton.Enabled = false;
            this.SendRawXMLButton.Location = new System.Drawing.Point(247, 5);
            this.SendRawXMLButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.SendRawXMLButton.Name = "SendRawXMLButton";
            this.SendRawXMLButton.Size = new System.Drawing.Size(138, 35);
            this.SendRawXMLButton.TabIndex = 2;
            this.SendRawXMLButton.Text = "Send Raw XML";
            this.SendRawXMLButton.UseVisualStyleBackColor = true;
            this.SendRawXMLButton.Click += new System.EventHandler(this.SendRawXMLButton_Click);
            // 
            // TransactionsGroupBox
            // 
            this.TransactionsGroupBox.Controls.Add(this.G2SMessagesListView);
            this.TransactionsGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TransactionsGroupBox.Location = new System.Drawing.Point(506, 5);
            this.TransactionsGroupBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TransactionsGroupBox.Name = "TransactionsGroupBox";
            this.TransactionsGroupBox.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TransactionsGroupBox.Size = new System.Drawing.Size(1054, 595);
            this.TransactionsGroupBox.TabIndex = 22;
            this.TransactionsGroupBox.TabStop = false;
            this.TransactionsGroupBox.Text = "Transactions";
            // 
            // G2SMessagesListView
            // 
            this.G2SMessagesListView.BackColor = System.Drawing.Color.PapayaWhip;
            this.G2SMessagesListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.EGMIDColumnHeader2,
            this.MessageColumnHeader,
            this.DevIdColumnHeader,
            this.CmdIDColumnHeader,
            this.SessionIDColumnHeader,
            this.CommDirectionColumnHeader,
            this.DateColumnHeader});
            this.G2SMessagesListView.ContextMenuStrip = this.contextMenuStrip;
            this.G2SMessagesListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.G2SMessagesListView.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.G2SMessagesListView.ForeColor = System.Drawing.Color.GreenYellow;
            this.G2SMessagesListView.FullRowSelect = true;
            this.G2SMessagesListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.G2SMessagesListView.HideSelection = false;
            this.G2SMessagesListView.Location = new System.Drawing.Point(4, 24);
            this.G2SMessagesListView.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.G2SMessagesListView.Name = "G2SMessagesListView";
            this.G2SMessagesListView.Size = new System.Drawing.Size(1046, 566);
            this.G2SMessagesListView.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.G2SMessagesListView.TabIndex = 12;
            this.G2SMessagesListView.UseCompatibleStateImageBehavior = false;
            this.G2SMessagesListView.View = System.Windows.Forms.View.Details;
            this.G2SMessagesListView.SelectedIndexChanged += new System.EventHandler(this.G2SMessagesListView_SelectedIndexChanged);
            this.G2SMessagesListView.DoubleClick += new System.EventHandler(this.G2SMessagesListView_DoubleClick);
            // 
            // EGMIDColumnHeader2
            // 
            this.EGMIDColumnHeader2.Text = "EGM ID";
            this.EGMIDColumnHeader2.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthListView0;
            // 
            // MessageColumnHeader
            // 
            this.MessageColumnHeader.Text = "Message";
            this.MessageColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthListView1;
            // 
            // DevIdColumnHeader
            // 
            this.DevIdColumnHeader.Text = "Device ID";
            this.DevIdColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthListView2;
            // 
            // CmdIDColumnHeader
            // 
            this.CmdIDColumnHeader.Text = "Cmd ID";
            this.CmdIDColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthListView3;
            // 
            // SessionIDColumnHeader
            // 
            this.SessionIDColumnHeader.Text = "Session ID";
            this.SessionIDColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthListView4;
            // 
            // CommDirectionColumnHeader
            // 
            this.CommDirectionColumnHeader.Text = "Direction";
            this.CommDirectionColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthListView5;
            // 
            // DateColumnHeader
            // 
            this.DateColumnHeader.Text = "Transaction Date";
            this.DateColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthListView6;
            // 
            // contextMenuStrip
            // 
            this.contextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewSelectedMessagesToolStripMenuItem,
            this.deleteAllMessagesToolStripMenuItem,
            this.deleteSelectedMessagesToolStripMenuItem,
            this.resendSelectedMessagesToolStripMenuItem,
            this.editAndResendSelectedMessageToolStripMenuItem,
            this.findToolStripMenuItem,
            this.saveEventsToolStripMenuItem});
            this.contextMenuStrip.Name = "contextMenuStrip";
            this.contextMenuStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.contextMenuStrip.ShowImageMargin = false;
            this.contextMenuStrip.Size = new System.Drawing.Size(345, 228);
            this.contextMenuStrip.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip_Opening);
            // 
            // viewSelectedMessagesToolStripMenuItem
            // 
            this.viewSelectedMessagesToolStripMenuItem.Name = "viewSelectedMessagesToolStripMenuItem";
            this.viewSelectedMessagesToolStripMenuItem.Size = new System.Drawing.Size(344, 32);
            this.viewSelectedMessagesToolStripMenuItem.Text = "View selected message(s)";
            this.viewSelectedMessagesToolStripMenuItem.Click += new System.EventHandler(this.viewSelectedMessagesToolStripMenuItem_Click);
            // 
            // deleteAllMessagesToolStripMenuItem
            // 
            this.deleteAllMessagesToolStripMenuItem.Name = "deleteAllMessagesToolStripMenuItem";
            this.deleteAllMessagesToolStripMenuItem.Size = new System.Drawing.Size(344, 32);
            this.deleteAllMessagesToolStripMenuItem.Text = "Delete all messages";
            this.deleteAllMessagesToolStripMenuItem.Click += new System.EventHandler(this.deleteAllMessagesToolStripMenuItem_Click);
            // 
            // deleteSelectedMessagesToolStripMenuItem
            // 
            this.deleteSelectedMessagesToolStripMenuItem.Name = "deleteSelectedMessagesToolStripMenuItem";
            this.deleteSelectedMessagesToolStripMenuItem.Size = new System.Drawing.Size(344, 32);
            this.deleteSelectedMessagesToolStripMenuItem.Text = "Delete selected message(s)";
            this.deleteSelectedMessagesToolStripMenuItem.Click += new System.EventHandler(this.deleteSelectedItemsToolStripMenuItem_Click);
            // 
            // resendSelectedMessagesToolStripMenuItem
            // 
            this.resendSelectedMessagesToolStripMenuItem.Name = "resendSelectedMessagesToolStripMenuItem";
            this.resendSelectedMessagesToolStripMenuItem.Size = new System.Drawing.Size(344, 32);
            this.resendSelectedMessagesToolStripMenuItem.Text = "Resend selected message(s)";
            this.resendSelectedMessagesToolStripMenuItem.Click += new System.EventHandler(this.resendSelectedMessagesToolStripMenuItem_Click);
            // 
            // editAndResendSelectedMessageToolStripMenuItem
            // 
            this.editAndResendSelectedMessageToolStripMenuItem.Name = "editAndResendSelectedMessageToolStripMenuItem";
            this.editAndResendSelectedMessageToolStripMenuItem.Size = new System.Drawing.Size(344, 32);
            this.editAndResendSelectedMessageToolStripMenuItem.Text = "Edit and resend selected message(s)";
            this.editAndResendSelectedMessageToolStripMenuItem.Click += new System.EventHandler(this.editAndResendSelectedMessageToolStripMenuItem_Click);
            // 
            // findToolStripMenuItem
            // 
            this.findToolStripMenuItem.Name = "findToolStripMenuItem";
            this.findToolStripMenuItem.Size = new System.Drawing.Size(344, 32);
            this.findToolStripMenuItem.Text = "Find";
            this.findToolStripMenuItem.Click += new System.EventHandler(this.findToolStripMenuItem_Click);
            // 
            // saveEventsToolStripMenuItem
            // 
            this.saveEventsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saveSelectedEventsToolStripMenuItem,
            this.saveAllEventsToolStripMenuItem});
            this.saveEventsToolStripMenuItem.Name = "saveEventsToolStripMenuItem";
            this.saveEventsToolStripMenuItem.Size = new System.Drawing.Size(344, 32);
            this.saveEventsToolStripMenuItem.Text = "Save";
            // 
            // saveSelectedEventsToolStripMenuItem
            // 
            this.saveSelectedEventsToolStripMenuItem.Name = "saveSelectedEventsToolStripMenuItem";
            this.saveSelectedEventsToolStripMenuItem.Size = new System.Drawing.Size(236, 34);
            this.saveSelectedEventsToolStripMenuItem.Text = "Selected Events";
            this.saveSelectedEventsToolStripMenuItem.Click += new System.EventHandler(this.saveSelectedEventsToolStripMenuItem_Click);
            // 
            // saveAllEventsToolStripMenuItem
            // 
            this.saveAllEventsToolStripMenuItem.Name = "saveAllEventsToolStripMenuItem";
            this.saveAllEventsToolStripMenuItem.Size = new System.Drawing.Size(236, 34);
            this.saveAllEventsToolStripMenuItem.Text = "All Events";
            this.saveAllEventsToolStripMenuItem.Click += new System.EventHandler(this.saveAllEventsToolStripMenuItem_Click);
            // 
            // EventsGroupBox
            // 
            this.EventsGroupBox.Controls.Add(this.EventsListView);
            this.EventsGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EventsGroupBox.Location = new System.Drawing.Point(4, 5);
            this.EventsGroupBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.EventsGroupBox.Name = "EventsGroupBox";
            this.EventsGroupBox.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.EventsGroupBox.Size = new System.Drawing.Size(1054, 345);
            this.EventsGroupBox.TabIndex = 23;
            this.EventsGroupBox.TabStop = false;
            this.EventsGroupBox.Text = "Events";
            // 
            // EventsListView
            // 
            this.EventsListView.BackColor = System.Drawing.Color.PapayaWhip;
            this.EventsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.EGMId_ColumnHeader,
            this.DeviceClassColumnHeader,
            this.DeviceIdColumnHeader,
            this.EventIdColumnHeader,
            this.EventCodeColumnHeader,
            this.EventTitleColumnHeader,
            this.EventTimeColumnHeader});
            this.EventsListView.ContextMenuStrip = this.contextMenuStrip;
            this.EventsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EventsListView.ForeColor = System.Drawing.Color.OrangeRed;
            this.EventsListView.FullRowSelect = true;
            this.EventsListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.EventsListView.HideSelection = false;
            this.EventsListView.Location = new System.Drawing.Point(4, 24);
            this.EventsListView.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.EventsListView.Name = "EventsListView";
            this.EventsListView.Size = new System.Drawing.Size(1046, 316);
            this.EventsListView.TabIndex = 1;
            this.EventsListView.UseCompatibleStateImageBehavior = false;
            this.EventsListView.View = System.Windows.Forms.View.Details;
            this.EventsListView.DoubleClick += new System.EventHandler(this.EventsListView_DoubleClick);
            // 
            // EGMId_ColumnHeader
            // 
            this.EGMId_ColumnHeader.Text = "EGM ID";
            this.EGMId_ColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthEventsListView0;
            // 
            // DeviceClassColumnHeader
            // 
            this.DeviceClassColumnHeader.Text = "Device Class";
            this.DeviceClassColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthEventsListView1;
            // 
            // DeviceIdColumnHeader
            // 
            this.DeviceIdColumnHeader.Text = "Device ID";
            this.DeviceIdColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthEventsListView2;
            // 
            // EventIdColumnHeader
            // 
            this.EventIdColumnHeader.Text = "Event ID";
            this.EventIdColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthEventsListView3;
            // 
            // EventCodeColumnHeader
            // 
            this.EventCodeColumnHeader.Text = "Event Code";
            this.EventCodeColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthEventsListView4;
            // 
            // EventTitleColumnHeader
            // 
            this.EventTitleColumnHeader.Text = "Event Title";
            this.EventTitleColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthEventsListView5;
            // 
            // EventTimeColumnHeader
            // 
            this.EventTimeColumnHeader.Text = "Transaction Date";
            this.EventTimeColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthEventsListView6;
            // 
            // ErrorsGroupBox
            // 
            this.ErrorsGroupBox.Controls.Add(this.ErrorsListView);
            this.ErrorsGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ErrorsGroupBox.Location = new System.Drawing.Point(4, 360);
            this.ErrorsGroupBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ErrorsGroupBox.Name = "ErrorsGroupBox";
            this.ErrorsGroupBox.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ErrorsGroupBox.Size = new System.Drawing.Size(1054, 346);
            this.ErrorsGroupBox.TabIndex = 24;
            this.ErrorsGroupBox.TabStop = false;
            this.ErrorsGroupBox.Text = "Errors";
            // 
            // ErrorsListView
            // 
            this.ErrorsListView.BackColor = System.Drawing.Color.PapayaWhip;
            this.ErrorsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.EGM_IDColumnHeader,
            this.ErrorCodeColumnHeader,
            this.ErrorTitleColumnHeader,
            this.ErrorDateColumnHeader});
            this.ErrorsListView.ContextMenuStrip = this.contextMenuStrip;
            this.ErrorsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ErrorsListView.ForeColor = System.Drawing.Color.Red;
            this.ErrorsListView.FullRowSelect = true;
            this.ErrorsListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.ErrorsListView.HideSelection = false;
            this.ErrorsListView.Location = new System.Drawing.Point(4, 24);
            this.ErrorsListView.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ErrorsListView.Name = "ErrorsListView";
            this.ErrorsListView.Size = new System.Drawing.Size(1046, 317);
            this.ErrorsListView.TabIndex = 1;
            this.ErrorsListView.UseCompatibleStateImageBehavior = false;
            this.ErrorsListView.View = System.Windows.Forms.View.Details;
            this.ErrorsListView.DoubleClick += new System.EventHandler(this.ErrorsListView_DoubleClick);
            // 
            // EGM_IDColumnHeader
            // 
            this.EGM_IDColumnHeader.Text = "EGM ID";
            this.EGM_IDColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthErrorsListView0;
            // 
            // ErrorCodeColumnHeader
            // 
            this.ErrorCodeColumnHeader.Text = "Error Code";
            this.ErrorCodeColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthErrorsListView1;
            // 
            // ErrorTitleColumnHeader
            // 
            this.ErrorTitleColumnHeader.Text = "Error Title";
            this.ErrorTitleColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthErrorsListView2;
            // 
            // ErrorDateColumnHeader
            // 
            this.ErrorDateColumnHeader.Text = "Transaction Date";
            this.ErrorDateColumnHeader.Width = global::G2S_Host_Simulator.Properties.Settings.Default.colWidthErrorsListView3;
            // 
            // CleanUpTimer
            // 
            this.CleanUpTimer.Enabled = true;
            this.CleanUpTimer.Interval = 60000;
            this.CleanUpTimer.Tick += new System.EventHandler(this.CleanUpTimer_Tick);
            // 
            // MainMenu
            // 
            this.MainMenu.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.MainMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.MainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.scriptToolStripMenuItem,
            this.configToolStripMenuItem,
            this.importTranscriptsToolStripMenuItem,
            this.helpToolStripMenuItem,
            this.lastMessageSizeToolStripMenuItem});
            this.MainMenu.Location = new System.Drawing.Point(0, 0);
            this.MainMenu.Name = "MainMenu";
            this.MainMenu.Padding = new System.Windows.Forms.Padding(6, 3, 0, 3);
            this.MainMenu.Size = new System.Drawing.Size(1564, 36);
            this.MainMenu.TabIndex = 25;
            this.MainMenu.Text = "menuStrip1";
            // 
            // scriptToolStripMenuItem
            // 
            this.scriptToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.scriptToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.openToolStripMenuItem,
            this.runToolStripMenuItem,
            this.startupToolStripMenuItem});
            this.scriptToolStripMenuItem.Name = "scriptToolStripMenuItem";
            this.scriptToolStripMenuItem.Size = new System.Drawing.Size(73, 30);
            this.scriptToolStripMenuItem.Text = "Script";
            this.scriptToolStripMenuItem.DropDownOpening += new System.EventHandler(this.scriptToolStripMenuItem_DropDownOpening);
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.Size = new System.Drawing.Size(221, 34);
            this.newToolStripMenuItem.Text = "New ...";
            this.newToolStripMenuItem.Click += new System.EventHandler(this.newToolStripMenuItem_Click);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(221, 34);
            this.openToolStripMenuItem.Text = "Open ...";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // runToolStripMenuItem
            // 
            this.runToolStripMenuItem.Name = "runToolStripMenuItem";
            this.runToolStripMenuItem.Size = new System.Drawing.Size(221, 34);
            this.runToolStripMenuItem.Text = "Run ...";
            this.runToolStripMenuItem.Click += new System.EventHandler(this.runToolStripMenuItem_Click);
            // 
            // startupToolStripMenuItem
            // 
            this.startupToolStripMenuItem.Name = "startupToolStripMenuItem";
            this.startupToolStripMenuItem.Size = new System.Drawing.Size(221, 34);
            this.startupToolStripMenuItem.Text = "Startup Script";
            this.startupToolStripMenuItem.Click += new System.EventHandler(this.startupToolStripMenuItem_Click);
            // 
            // configToolStripMenuItem
            // 
            this.configToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.promptForUpdatesToolStripMenuItem,
            this.toolStripSeparator4,
            this.getGamePlayThemesToolStripMenuItem,
            this.getGamePlayDenomsToolStripMenuItem,
            this.toolStripSeparator1,
            this.filterTransactionsToolStripMenuItem,
            this.supportedClassesToolStripMenuItem1,
            this.hideClassesMenuItem,
            this.SaveUserXMLMenuItem,
            this.UseOutcomeGeneratorMenuItem,
            this.sendGsaTransportOptionsToolStripMenuItem,
            this.schemaModeToolStripMenuItem,
            this.toolStripSeparator2,
            this.licensePayloadsToolStripMenuItem1,
            this.messageSettingsToolStripMenuItem,
            this.hostInboundQueueSizeToolStripMenuItem,
            this.securityToolStripMenuItem});
            this.configToolStripMenuItem.Name = "configToolStripMenuItem";
            this.configToolStripMenuItem.Size = new System.Drawing.Size(187, 30);
            this.configToolStripMenuItem.Text = "Configure Simulator";
            // 
            // promptForUpdatesToolStripMenuItem
            // 
            this.promptForUpdatesToolStripMenuItem.Checked = true;
            this.promptForUpdatesToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.promptForUpdatesToolStripMenuItem.Name = "promptForUpdatesToolStripMenuItem";
            this.promptForUpdatesToolStripMenuItem.Size = new System.Drawing.Size(443, 34);
            this.promptForUpdatesToolStripMenuItem.Text = "Notify me when a new version is available";
            this.promptForUpdatesToolStripMenuItem.Click += new System.EventHandler(this.promptForUpdatesToolStripMenuItem_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(440, 6);
            // 
            // getGamePlayThemesToolStripMenuItem
            // 
            this.getGamePlayThemesToolStripMenuItem.Name = "getGamePlayThemesToolStripMenuItem";
            this.getGamePlayThemesToolStripMenuItem.Size = new System.Drawing.Size(443, 34);
            this.getGamePlayThemesToolStripMenuItem.Text = "Get gamePlay Themes";
            this.getGamePlayThemesToolStripMenuItem.Click += new System.EventHandler(this.getGamePlayThemesToolStripMenuItem_Click);
            // 
            // getGamePlayDenomsToolStripMenuItem
            // 
            this.getGamePlayDenomsToolStripMenuItem.Name = "getGamePlayDenomsToolStripMenuItem";
            this.getGamePlayDenomsToolStripMenuItem.Size = new System.Drawing.Size(443, 34);
            this.getGamePlayDenomsToolStripMenuItem.Text = "Get gamePlay Denoms";
            this.getGamePlayDenomsToolStripMenuItem.Click += new System.EventHandler(this.getGamePlayDenomsToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(440, 6);
            // 
            // filterTransactionsToolStripMenuItem
            // 
            this.filterTransactionsToolStripMenuItem.Name = "filterTransactionsToolStripMenuItem";
            this.filterTransactionsToolStripMenuItem.Size = new System.Drawing.Size(443, 34);
            this.filterTransactionsToolStripMenuItem.Text = "Filter Transactions";
            this.filterTransactionsToolStripMenuItem.Click += new System.EventHandler(this.filterTransactionsToolStripMenuItem_Click);
            // 
            // supportedClassesToolStripMenuItem1
            // 
            this.supportedClassesToolStripMenuItem1.Name = "supportedClassesToolStripMenuItem1";
            this.supportedClassesToolStripMenuItem1.Size = new System.Drawing.Size(443, 34);
            this.supportedClassesToolStripMenuItem1.Text = "Supported Classes";
            this.supportedClassesToolStripMenuItem1.Click += new System.EventHandler(this.supportedClassesToolStripMenuItem_Click);
            // 
            // hideClassesMenuItem
            // 
            this.hideClassesMenuItem.Name = "hideClassesMenuItem";
            this.hideClassesMenuItem.Size = new System.Drawing.Size(443, 34);
            this.hideClassesMenuItem.Text = "Hide Classes Not Supported by EGM";
            this.hideClassesMenuItem.Click += new System.EventHandler(this.hideClassesMenuItem_Click);
            // 
            // SaveUserXMLMenuItem
            // 
            this.SaveUserXMLMenuItem.Name = "SaveUserXMLMenuItem";
            this.SaveUserXMLMenuItem.Size = new System.Drawing.Size(443, 34);
            this.SaveUserXMLMenuItem.Text = "Enable User Default Scripts";
            this.SaveUserXMLMenuItem.Click += new System.EventHandler(this.SaveUserXMLMenuItem_Click);
            // 
            // UseOutcomeGeneratorMenuItem
            // 
            this.UseOutcomeGeneratorMenuItem.Name = "UseOutcomeGeneratorMenuItem";
            this.UseOutcomeGeneratorMenuItem.Size = new System.Drawing.Size(443, 34);
            this.UseOutcomeGeneratorMenuItem.Text = "Enable Outcome Generation";
            this.UseOutcomeGeneratorMenuItem.Click += new System.EventHandler(this.UseOutcomeGeneratorMenuItem_Click);
            // 
            // sendGsaTransportOptionsToolStripMenuItem
            // 
            this.sendGsaTransportOptionsToolStripMenuItem.Name = "sendGsaTransportOptionsToolStripMenuItem";
            this.sendGsaTransportOptionsToolStripMenuItem.Size = new System.Drawing.Size(443, 34);
            this.sendGsaTransportOptionsToolStripMenuItem.Text = "Enable Sending gsaTransportOptions";
            this.sendGsaTransportOptionsToolStripMenuItem.Click += new System.EventHandler(this.sendGsaTransportOptionsToolStripMenuItem_Click);
            // 
            // schemaModeToolStripMenuItem
            // 
            this.schemaModeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.defaultToolStripMenuItem,
            this.italyToolStripMenuItem});
            this.schemaModeToolStripMenuItem.Name = "schemaModeToolStripMenuItem";
            this.schemaModeToolStripMenuItem.Size = new System.Drawing.Size(443, 34);
            this.schemaModeToolStripMenuItem.Text = "Schema Mode";
            // 
            // defaultToolStripMenuItem
            // 
            this.defaultToolStripMenuItem.Checked = true;
            this.defaultToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.defaultToolStripMenuItem.Name = "defaultToolStripMenuItem";
            this.defaultToolStripMenuItem.Size = new System.Drawing.Size(171, 34);
            this.defaultToolStripMenuItem.Text = "Default";
            this.defaultToolStripMenuItem.Click += new System.EventHandler(this.SchemaModeMenuItemClick);
            // 
            // italyToolStripMenuItem
            // 
            this.italyToolStripMenuItem.Name = "italyToolStripMenuItem";
            this.italyToolStripMenuItem.Size = new System.Drawing.Size(171, 34);
            this.italyToolStripMenuItem.Text = "Italy";
            this.italyToolStripMenuItem.Click += new System.EventHandler(this.SchemaModeMenuItemClick);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(440, 6);
            // 
            // licensePayloadsToolStripMenuItem1
            // 
            this.licensePayloadsToolStripMenuItem1.Name = "licensePayloadsToolStripMenuItem1";
            this.licensePayloadsToolStripMenuItem1.Size = new System.Drawing.Size(443, 34);
            this.licensePayloadsToolStripMenuItem1.Text = "License Payloads";
            this.licensePayloadsToolStripMenuItem1.Click += new System.EventHandler(this.licensePayloadsToolStripMenuItem_Click);
            // 
            // messageSettingsToolStripMenuItem
            // 
            this.messageSettingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.uTF8ToolStripMenuItem,
            this.uTF16leToolStripMenuItem,
            this.uTF16beToolStripMenuItem,
            this.showByteArrayMenuItem});
            this.messageSettingsToolStripMenuItem.Name = "messageSettingsToolStripMenuItem";
            this.messageSettingsToolStripMenuItem.Size = new System.Drawing.Size(443, 34);
            this.messageSettingsToolStripMenuItem.Text = "Message Settings";
            // 
            // uTF8ToolStripMenuItem
            // 
            this.uTF8ToolStripMenuItem.Checked = true;
            this.uTF8ToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.uTF8ToolStripMenuItem.Name = "uTF8ToolStripMenuItem";
            this.uTF8ToolStripMenuItem.Size = new System.Drawing.Size(441, 34);
            this.uTF8ToolStripMenuItem.Text = "UTF-8 Encoded";
            this.uTF8ToolStripMenuItem.Click += new System.EventHandler(this.UTF_ToolStripMenu_Click);
            // 
            // uTF16leToolStripMenuItem
            // 
            this.uTF16leToolStripMenuItem.Name = "uTF16leToolStripMenuItem";
            this.uTF16leToolStripMenuItem.Size = new System.Drawing.Size(441, 34);
            this.uTF16leToolStripMenuItem.Text = "UTF-16 Encoded (little endian)";
            this.uTF16leToolStripMenuItem.Click += new System.EventHandler(this.UTF_ToolStripMenu_Click);
            // 
            // uTF16beToolStripMenuItem
            // 
            this.uTF16beToolStripMenuItem.Name = "uTF16beToolStripMenuItem";
            this.uTF16beToolStripMenuItem.Size = new System.Drawing.Size(441, 34);
            this.uTF16beToolStripMenuItem.Text = "UTF-16 Encoded (big endian)";
            this.uTF16beToolStripMenuItem.Click += new System.EventHandler(this.UTF_ToolStripMenu_Click);
            // 
            // showByteArrayMenuItem
            // 
            this.showByteArrayMenuItem.Name = "showByteArrayMenuItem";
            this.showByteArrayMenuItem.Size = new System.Drawing.Size(441, 34);
            this.showByteArrayMenuItem.Text = "Display UTF-16 host messages byte array";
            this.showByteArrayMenuItem.Click += new System.EventHandler(this.showByteArrayMenuItem_Click);
            // 
            // hostInboundQueueSizeToolStripMenuItem
            // 
            this.hostInboundQueueSizeToolStripMenuItem.Name = "hostInboundQueueSizeToolStripMenuItem";
            this.hostInboundQueueSizeToolStripMenuItem.Size = new System.Drawing.Size(443, 34);
            this.hostInboundQueueSizeToolStripMenuItem.Text = "Host Inbound Queue Size";
            this.hostInboundQueueSizeToolStripMenuItem.Click += new System.EventHandler(this.hostInboundQueueSizeToolStripMenuItem_Click);
            // 
            // securityToolStripMenuItem
            // 
            this.securityToolStripMenuItem.Name = "securityToolStripMenuItem";
            this.securityToolStripMenuItem.Size = new System.Drawing.Size(443, 34);
            this.securityToolStripMenuItem.Text = "Security";
            this.securityToolStripMenuItem.Click += new System.EventHandler(this.securityToolStripMenuItem_Click);
            // 
            // importTranscriptsToolStripMenuItem
            // 
            this.importTranscriptsToolStripMenuItem.Name = "importTranscriptsToolStripMenuItem";
            this.importTranscriptsToolStripMenuItem.Size = new System.Drawing.Size(171, 30);
            this.importTranscriptsToolStripMenuItem.Text = "Import Transcripts";
            this.importTranscriptsToolStripMenuItem.Click += new System.EventHandler(this.importTranscriptsToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem,
            this.viewHelpToolStripMenuItem,
            this.LicensingToolStripMenuItem,
            this.editToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(65, 30);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(312, 34);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // viewHelpToolStripMenuItem
            // 
            this.viewHelpToolStripMenuItem.Name = "viewHelpToolStripMenuItem";
            this.viewHelpToolStripMenuItem.Size = new System.Drawing.Size(312, 34);
            this.viewHelpToolStripMenuItem.Text = "G2S Host Simulator Help";
            this.viewHelpToolStripMenuItem.Click += new System.EventHandler(this.viewHelpToolStripMenuItem_Click);
            // 
            // LicensingToolStripMenuItem
            // 
            this.LicensingToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.helpFileToolStripMenuItem,
            this.installCertificateToolStripMenuItem,
            this.toolStripSeparator3,
            this.WarnLicenseExpiredToolStripMenuItem});
            this.LicensingToolStripMenuItem.Name = "LicensingToolStripMenuItem";
            this.LicensingToolStripMenuItem.Size = new System.Drawing.Size(312, 34);
            this.LicensingToolStripMenuItem.Text = "Licensing Updates";
            // 
            // helpFileToolStripMenuItem
            // 
            this.helpFileToolStripMenuItem.Name = "helpFileToolStripMenuItem";
            this.helpFileToolStripMenuItem.Size = new System.Drawing.Size(349, 34);
            this.helpFileToolStripMenuItem.Text = "Instructions";
            this.helpFileToolStripMenuItem.Click += new System.EventHandler(this.helpFileToolStripMenuItem_Click);
            // 
            // installCertificateToolStripMenuItem
            // 
            this.installCertificateToolStripMenuItem.Name = "installCertificateToolStripMenuItem";
            this.installCertificateToolStripMenuItem.Size = new System.Drawing.Size(349, 34);
            this.installCertificateToolStripMenuItem.Text = "Install Certificate";
            this.installCertificateToolStripMenuItem.Click += new System.EventHandler(this.installCertificateToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(346, 6);
            // 
            // WarnLicenseExpiredToolStripMenuItem
            // 
            this.WarnLicenseExpiredToolStripMenuItem.Checked = true;
            this.WarnLicenseExpiredToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.WarnLicenseExpiredToolStripMenuItem.Name = "WarnLicenseExpiredToolStripMenuItem";
            this.WarnLicenseExpiredToolStripMenuItem.Size = new System.Drawing.Size(349, 34);
            this.WarnLicenseExpiredToolStripMenuItem.Text = "Warn me when license expires";
            this.WarnLicenseExpiredToolStripMenuItem.Click += new System.EventHandler(this.WarnLicenseExpiredToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addOrEditG2SClassesToolStripMenuItem});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(312, 34);
            this.editToolStripMenuItem.Text = "Edit";
            // 
            // addOrEditG2SClassesToolStripMenuItem
            // 
            this.addOrEditG2SClassesToolStripMenuItem.Name = "addOrEditG2SClassesToolStripMenuItem";
            this.addOrEditG2SClassesToolStripMenuItem.Size = new System.Drawing.Size(301, 34);
            this.addOrEditG2SClassesToolStripMenuItem.Text = "Add or edit G2S classes";
            this.addOrEditG2SClassesToolStripMenuItem.Click += new System.EventHandler(this.addOrEditG2SClassesToolStripMenuItem_Click);
            // 
            // lastMessageSizeToolStripMenuItem
            // 
            this.lastMessageSizeToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.lastMessageSizeToolStripMenuItem.Enabled = false;
            this.lastMessageSizeToolStripMenuItem.Name = "lastMessageSizeToolStripMenuItem";
            this.lastMessageSizeToolStripMenuItem.Size = new System.Drawing.Size(174, 29);
            this.lastMessageSizeToolStripMenuItem.Text = "Last Message Size:";
            this.lastMessageSizeToolStripMenuItem.Visible = false;
            // 
            // LoopTimer
            // 
            this.LoopTimer.Interval = 1000;
            this.LoopTimer.Tick += new System.EventHandler(this.LoopTimer_Tick);
            // 
            // g2sAckTimer
            // 
            this.g2sAckTimer.Interval = 2000;
            this.g2sAckTimer.Tick += new System.EventHandler(this.g2sAckTimer_Tick);
            // 
            // TLPMain
            // 
            this.TLPMain.AutoSize = true;
            this.TLPMain.ColumnCount = 2;
            this.TLPMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 502F));
            this.TLPMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TLPMain.Controls.Add(this.TransactionsGroupBox, 1, 0);
            this.TLPMain.Controls.Add(this.TLPTopLeft, 0, 0);
            this.TLPMain.Controls.Add(this.TLPBottomLeft, 0, 1);
            this.TLPMain.Controls.Add(this.TLPBottomRight, 1, 1);
            this.TLPMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TLPMain.Location = new System.Drawing.Point(0, 36);
            this.TLPMain.Margin = new System.Windows.Forms.Padding(0);
            this.TLPMain.Name = "TLPMain";
            this.TLPMain.RowCount = 2;
            this.TLPMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45.97855F));
            this.TLPMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 54.02145F));
            this.TLPMain.Size = new System.Drawing.Size(1564, 1316);
            this.TLPMain.TabIndex = 26;
            // 
            // TLPTopLeft
            // 
            this.TLPTopLeft.AutoSize = true;
            this.TLPTopLeft.ColumnCount = 1;
            this.TLPTopLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLPTopLeft.Controls.Add(this.ConnectedEGMsGgroupBox, 0, 1);
            this.TLPTopLeft.Controls.Add(this.OptionsGroupBox, 0, 0);
            this.TLPTopLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TLPTopLeft.Location = new System.Drawing.Point(0, 0);
            this.TLPTopLeft.Margin = new System.Windows.Forms.Padding(0);
            this.TLPTopLeft.Name = "TLPTopLeft";
            this.TLPTopLeft.RowCount = 2;
            this.TLPTopLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLPTopLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLPTopLeft.Size = new System.Drawing.Size(502, 605);
            this.TLPTopLeft.TabIndex = 23;
            // 
            // TLPBottomLeft
            // 
            this.TLPBottomLeft.AutoSize = true;
            this.TLPBottomLeft.ColumnCount = 1;
            this.TLPBottomLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLPBottomLeft.Controls.Add(this.ClassesGroupBox, 0, 0);
            this.TLPBottomLeft.Controls.Add(this.CommandsGroupBox, 0, 1);
            this.TLPBottomLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TLPBottomLeft.Location = new System.Drawing.Point(0, 605);
            this.TLPBottomLeft.Margin = new System.Windows.Forms.Padding(0);
            this.TLPBottomLeft.Name = "TLPBottomLeft";
            this.TLPBottomLeft.RowCount = 2;
            this.TLPBottomLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLPBottomLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLPBottomLeft.Size = new System.Drawing.Size(502, 711);
            this.TLPBottomLeft.TabIndex = 24;
            // 
            // TLPBottomRight
            // 
            this.TLPBottomRight.AutoSize = true;
            this.TLPBottomRight.ColumnCount = 1;
            this.TLPBottomRight.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLPBottomRight.Controls.Add(this.EventsGroupBox, 0, 0);
            this.TLPBottomRight.Controls.Add(this.ErrorsGroupBox, 0, 1);
            this.TLPBottomRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TLPBottomRight.Location = new System.Drawing.Point(502, 605);
            this.TLPBottomRight.Margin = new System.Windows.Forms.Padding(0);
            this.TLPBottomRight.Name = "TLPBottomRight";
            this.TLPBottomRight.RowCount = 2;
            this.TLPBottomRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLPBottomRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLPBottomRight.Size = new System.Drawing.Size(1062, 711);
            this.TLPBottomRight.TabIndex = 25;
            // 
            // playerContextTimer
            // 
            this.playerContextTimer.Interval = 30000;
            this.playerContextTimer.Tick += new System.EventHandler(this.playerContextTimer_Tick);
            // 
            // ProgressiveTimer
            // 
            this.ProgressiveTimer.Interval = 30000;
            this.ProgressiveTimer.Tick += new System.EventHandler(this.ProgressiveTimer_Tick);
            // 
            // InformedPlayerTimer
            // 
            this.InformedPlayerTimer.Interval = 30000;
            this.InformedPlayerTimer.Tick += new System.EventHandler(this.InformedPlayerTimer_Tick);
            // 
            // MysteryProgTimer
            // 
            this.MysteryProgTimer.Interval = 20000;
            this.MysteryProgTimer.Tick += new System.EventHandler(this.MysteryProgTimer_Tick);
            // 
            // G2SHostSimMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1564, 1352);
            this.Controls.Add(this.TLPMain);
            this.Controls.Add(this.MainMenu);
            this.DataBindings.Add(new System.Windows.Forms.Binding("Location", global::G2S_Host_Simulator.Properties.Settings.Default, "locationG2SHostSimMainForm", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = global::G2S_Host_Simulator.Properties.Settings.Default.locationG2SHostSimMainForm;
            this.MainMenuStrip = this.MainMenu;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "G2SHostSimMainForm";
            this.Text = "G2S Host Simulator";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.G2SHostSimMainForm_FormClosing);
            this.Load += new System.EventHandler(this.G2SHostSimMainForm_Load);
            this.OptionsGroupBox.ResumeLayout(false);
            this.OptionsTabControl.ResumeLayout(false);
            this.MainTabPage.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.groupBoxCommunications.ResumeLayout(false);
            this.groupBoxCommunications.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SecurityIcon)).EndInit();
            this.g2sAckTabPage.ResumeLayout(false);
            this.g2sAckTabPage.PerformLayout();
            this.g2sAckGroupBox.ResumeLayout(false);
            this.g2sAckGroupBox.PerformLayout();
            this.tabPageResponses.ResumeLayout(false);
            this.tabPageRequests.ResumeLayout(false);
            this.tabPageRequests.PerformLayout();
            this.tabProgAndPC.ResumeLayout(false);
            this.tabProgAndPC.PerformLayout();
            this.ConnectedEGMsGgroupBox.ResumeLayout(false);
            this.mnu_DeleteEGM.ResumeLayout(false);
            this.ClassesGroupBox.ResumeLayout(false);
            this.CommandsGroupBox.ResumeLayout(false);
            this.CommandsGroupBox.PerformLayout();
            this.TLPCommands.ResumeLayout(false);
            this.TLPCommandsButtons.ResumeLayout(false);
            this.TransactionsGroupBox.ResumeLayout(false);
            this.contextMenuStrip.ResumeLayout(false);
            this.EventsGroupBox.ResumeLayout(false);
            this.ErrorsGroupBox.ResumeLayout(false);
            this.MainMenu.ResumeLayout(false);
            this.MainMenu.PerformLayout();
            this.TLPMain.ResumeLayout(false);
            this.TLPMain.PerformLayout();
            this.TLPTopLeft.ResumeLayout(false);
            this.TLPBottomLeft.ResumeLayout(false);
            this.TLPBottomRight.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox OptionsGroupBox;
        private System.Windows.Forms.TabControl OptionsTabControl;
        private System.Windows.Forms.TabPage MainTabPage;
        private System.Windows.Forms.GroupBox ConnectedEGMsGgroupBox;
        private System.Windows.Forms.GroupBox ClassesGroupBox;
        private System.Windows.Forms.GroupBox CommandsGroupBox;
        private System.Windows.Forms.ColumnHeader EGMIDColumnHeader;
        private System.Windows.Forms.ColumnHeader EGMIPAddressColumnHeader;
        private System.Windows.Forms.ColumnHeader HostIDColumnHeader;
        private System.Windows.Forms.ListView ClassesListView;
        private System.Windows.Forms.ListView CommandsListView;
        private System.Windows.Forms.GroupBox TransactionsGroupBox;
        private System.Windows.Forms.GroupBox EventsGroupBox;
        private System.Windows.Forms.ListView EventsListView;
        private System.Windows.Forms.GroupBox ErrorsGroupBox;
        private System.Windows.Forms.ListView ErrorsListView;
        private System.Windows.Forms.Button SendRawXMLButton;
        private System.Windows.Forms.Button SendCommandButton;
        private System.Windows.Forms.ColumnHeader ClassColumnHeader;
        private System.Windows.Forms.ColumnHeader IDColumnHeader;
        private System.Windows.Forms.ColumnHeader CommandColumnHeader;
        private System.Windows.Forms.ColumnHeader EGMId_ColumnHeader;
        private System.Windows.Forms.ColumnHeader EventCodeColumnHeader;
        private System.Windows.Forms.ColumnHeader EventTitleColumnHeader;
        private System.Windows.Forms.ColumnHeader EGM_IDColumnHeader;
        private System.Windows.Forms.ColumnHeader ErrorCodeColumnHeader;
        private System.Windows.Forms.ColumnHeader ErrorTitleColumnHeader;
        private System.Windows.Forms.ColumnHeader EventTimeColumnHeader;
        private System.Windows.Forms.ColumnHeader ErrorDateColumnHeader;
        private System.Windows.Forms.ListView G2SMessagesListView;
        private System.Windows.Forms.ColumnHeader EGMIDColumnHeader2;
        private System.Windows.Forms.ColumnHeader MessageColumnHeader;
        private System.Windows.Forms.ColumnHeader CmdIDColumnHeader;
        private System.Windows.Forms.ColumnHeader SessionIDColumnHeader;
        private System.Windows.Forms.ColumnHeader CommDirectionColumnHeader;
        private System.Windows.Forms.ColumnHeader DateColumnHeader;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem viewSelectedMessagesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteAllMessagesToolStripMenuItem;
        private System.Windows.Forms.ComboBox cmbBox;
        private System.Windows.Forms.Timer CleanUpTimer;
        private System.Windows.Forms.TextBox ServerPortTextBox;
        private System.Windows.Forms.CheckBox CleanUpCheckBox;
        private System.Windows.Forms.Label ServerPortLabel;
        private System.Windows.Forms.MenuStrip MainMenu;
        private System.Windows.Forms.ToolStripMenuItem scriptToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem runToolStripMenuItem;
        private System.Windows.Forms.Timer LoopTimer;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.TabPage g2sAckTabPage;
        private System.Windows.Forms.Label g2sAckLabel4;
        private System.Windows.Forms.Label g2sAckLabel1;
        private System.Windows.Forms.ComboBox g2sAckComboBox1;
        public System.Windows.Forms.Label g2sAckLabel2;
        private System.Windows.Forms.ComboBox g2sAckComboBox0;
        private System.Windows.Forms.Label g2sAckLabel0;
        private System.Windows.Forms.Label g2sAckLabel3;
        private System.Windows.Forms.GroupBox g2sAckGroupBox;
        private System.Windows.Forms.Timer g2sAckTimer;
        private System.Windows.Forms.TableLayoutPanel TLPMain;
        private System.Windows.Forms.TableLayoutPanel TLPTopLeft;
        private System.Windows.Forms.TableLayoutPanel TLPBottomLeft;
        private System.Windows.Forms.TableLayoutPanel TLPBottomRight;
        private System.Windows.Forms.TableLayoutPanel TLPCommands;
        private System.Windows.Forms.TableLayoutPanel TLPCommandsButtons;
        private System.Windows.Forms.ListView ConnectedEGMsListView;
        private System.Windows.Forms.ColumnHeader ConnectedOnColumnHeader;
        public System.Windows.Forms.CheckBox SendCmd2ClientCheckBox;
        private System.Windows.Forms.Button buttonEditResponse;
        private TriStateTreeView treeViewResponses;
        private System.Windows.Forms.ImageList StateImageList;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.GroupBox groupBoxCommunications;
        private System.Windows.Forms.CheckBox DescriptorCheckBox;
        private System.Windows.Forms.CheckBox SyncCheckBox;
        private System.Windows.Forms.ToolStripMenuItem deleteSelectedMessagesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resendSelectedMessagesToolStripMenuItem;
        private System.Windows.Forms.ColumnHeader DeviceClassColumnHeader;
        private System.Windows.Forms.ColumnHeader DeviceIdColumnHeader;
        private System.Windows.Forms.ColumnHeader EventIdColumnHeader;
        private System.Windows.Forms.TabPage tabPageRequests;
        private System.Windows.Forms.Label labelSessionMore;
        private System.Windows.Forms.Label labelSessionRetry;
        private System.Windows.Forms.Label labelSessionType;
        public System.Windows.Forms.ComboBox comboBoxSessionMore;
        public System.Windows.Forms.ComboBox comboBoxSessionRetry;
        private System.Windows.Forms.CheckBox checkBoxSendG2SAck;
        private System.Windows.Forms.ComboBox comboBoxSessionType;
        private System.Windows.Forms.ToolStripMenuItem editAndResendSelectedMessageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem configToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findToolStripMenuItem;
        private System.Windows.Forms.Timer playerContextTimer;
        private System.Windows.Forms.TabPage tabProgAndPC;
        private System.Windows.Forms.CheckBox ckbPCHeartbeat;
        private System.Windows.Forms.TextBox txbPCInterval;
        private System.Windows.Forms.Timer ProgressiveTimer;
        private System.Windows.Forms.TabPage tabPageResponses;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox overrideDevIdCheckBox;
        private System.Windows.Forms.ToolStripMenuItem viewHelpToolStripMenuItem;
        public System.Windows.Forms.ListBox g2sAckListBox;
        private System.Windows.Forms.ToolStripMenuItem filterTransactionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem supportedClassesToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem licensePayloadsToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem getGamePlayThemesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem messageSettingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem uTF8ToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip mnu_DeleteEGM;
        private System.Windows.Forms.ToolStripMenuItem mnuItem_DeleteEGM;
        private System.Windows.Forms.ToolStripMenuItem hostInboundQueueSizeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importTranscriptsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hideClassesMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem getGamePlayDenomsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SaveUserXMLMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveEventsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveSelectedEventsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAllEventsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem securityToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem LicensingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem installCertificateToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem WarnLicenseExpiredToolStripMenuItem;
        private System.Windows.Forms.ColumnHeader EGMHostIndexColumnHeader;
        private System.Windows.Forms.ColumnHeader DevIdColumnHeader;
        private System.Windows.Forms.ToolStripMenuItem uTF16leToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem uTF16beToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showByteArrayMenuItem;
        private System.Windows.Forms.Label labelTimeToLiveMeasurement;
        private System.Windows.Forms.TextBox textBoxTimeToLive;
        private System.Windows.Forms.Label labelTimeToLive;
        private System.Windows.Forms.CheckBox ckbIPHeartbeat;
        private System.Windows.Forms.Label lblHeartbeat;
        private System.Windows.Forms.Button btnEditProgValue;
        private System.Windows.Forms.TextBox txbSetProgValue;
        private System.Windows.Forms.CheckBox ckbSetProgValue;
        private System.Windows.Forms.Button btnEditIpStateValue;
        private System.Windows.Forms.TextBox txbIPInterval;
        private System.Windows.Forms.Timer InformedPlayerTimer;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addOrEditG2SClassesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lastMessageSizeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem schemaModeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem defaultToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem italyToolStripMenuItem;
        private System.Windows.Forms.TextBox txbMPInterval;
        private System.Windows.Forms.CheckBox ckbMPHeartbeat;
        private System.Windows.Forms.Timer MysteryProgTimer;
        private System.Windows.Forms.ToolStripMenuItem promptForUpdatesToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.PictureBox SecurityIcon;
        private System.Windows.Forms.ToolStripMenuItem startupToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem UseOutcomeGeneratorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sendGsaTransportOptionsToolStripMenuItem;
        private System.Windows.Forms.CheckBox checkBoxValidateCommandIds;
    }
}

