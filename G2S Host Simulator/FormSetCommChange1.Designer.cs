namespace G2S_Host_Simulator {
    partial class FormSetCommChange1 {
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
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridViewSetHostItem = new System.Windows.Forms.DataGridView();
            this.ColumnHostIndex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnHostId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnHostLocation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnHostRegistered = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColumnUseDefaultConfig = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColumnRequiredForPlay = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColumnTimeToLive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnNoResponseTimer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnAllowMulticast = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColumnCanModLocal = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColumnDisplayCommFault = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColumnCanModRemote = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.buttonSendCommand = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonEditDevices = new System.Windows.Forms.Button();
            this.buttonAddHost = new System.Windows.Forms.Button();
            this.groupBoxSetHostItem = new System.Windows.Forms.GroupBox();
            this.btnResetHost = new System.Windows.Forms.Button();
            this.buttonDeleteHost = new System.Windows.Forms.Button();
            this.groupBoxAuthorizeItem = new System.Windows.Forms.GroupBox();
            this.buttonDeleteAuthorizeHost = new System.Windows.Forms.Button();
            this.buttonAddAuthorizeHost = new System.Windows.Forms.Button();
            this.dataGridViewAuthorizeItem = new System.Windows.Forms.DataGridView();
            this.ColumnAuthorizeHostId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnAuthorizeTimeoutDate = new G2S_Host_Simulator.CalendarColumn();
            this.ColumnAuthorizeTimeoutAction = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.calendarColumn1 = new G2S_Host_Simulator.CalendarColumn();
            this.groupBoxSetCommChange = new System.Windows.Forms.GroupBox();
            this.dataGridViewSetCommChange = new System.Windows.Forms.DataGridView();
            this.ColumnConfigurationId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnApplyCondition = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ColumnDisableCondition = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ColumnStartDateTime = new G2S_Host_Simulator.CalendarColumn();
            this.ColumnEndDateTime = new G2S_Host_Simulator.CalendarColumn();
            this.ColumnRestartAfter = new System.Windows.Forms.DataGridViewComboBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSetHostItem)).BeginInit();
            this.groupBoxSetHostItem.SuspendLayout();
            this.groupBoxAuthorizeItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAuthorizeItem)).BeginInit();
            this.groupBoxSetCommChange.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSetCommChange)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewSetHostItem
            // 
            this.dataGridViewSetHostItem.AllowUserToAddRows = false;
            this.dataGridViewSetHostItem.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridViewSetHostItem.BackgroundColor = System.Drawing.Color.LightCyan;
            this.dataGridViewSetHostItem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSetHostItem.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnHostIndex,
            this.ColumnHostId,
            this.ColumnHostLocation,
            this.ColumnHostRegistered,
            this.ColumnUseDefaultConfig,
            this.ColumnRequiredForPlay,
            this.ColumnTimeToLive,
            this.ColumnNoResponseTimer,
            this.ColumnAllowMulticast,
            this.ColumnCanModLocal,
            this.ColumnDisplayCommFault,
            this.ColumnCanModRemote});
            this.dataGridViewSetHostItem.Location = new System.Drawing.Point(8, 17);
            this.dataGridViewSetHostItem.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewSetHostItem.Name = "dataGridViewSetHostItem";
            this.dataGridViewSetHostItem.RowHeadersVisible = false;
            this.dataGridViewSetHostItem.RowHeadersWidth = 51;
            this.dataGridViewSetHostItem.RowTemplate.Height = 24;
            this.dataGridViewSetHostItem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewSetHostItem.Size = new System.Drawing.Size(717, 208);
            this.dataGridViewSetHostItem.TabIndex = 0;
            this.dataGridViewSetHostItem.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewSetHostItem_CellValueChanged);
            // 
            // ColumnHostIndex
            // 
            this.ColumnHostIndex.HeaderText = "hostIndex";
            this.ColumnHostIndex.MinimumWidth = 6;
            this.ColumnHostIndex.Name = "ColumnHostIndex";
            this.ColumnHostIndex.Width = 75;
            // 
            // ColumnHostId
            // 
            this.ColumnHostId.HeaderText = "hostId";
            this.ColumnHostId.MinimumWidth = 6;
            this.ColumnHostId.Name = "ColumnHostId";
            this.ColumnHostId.Width = 50;
            // 
            // ColumnHostLocation
            // 
            this.ColumnHostLocation.HeaderText = "hostLocation";
            this.ColumnHostLocation.MinimumWidth = 6;
            this.ColumnHostLocation.Name = "ColumnHostLocation";
            this.ColumnHostLocation.Width = 75;
            // 
            // ColumnHostRegistered
            // 
            this.ColumnHostRegistered.FalseValue = "false";
            this.ColumnHostRegistered.HeaderText = "hostRegistered";
            this.ColumnHostRegistered.IndeterminateValue = "Indeterminate";
            this.ColumnHostRegistered.MinimumWidth = 6;
            this.ColumnHostRegistered.Name = "ColumnHostRegistered";
            this.ColumnHostRegistered.ThreeState = true;
            this.ColumnHostRegistered.TrueValue = "true";
            this.ColumnHostRegistered.Width = 75;
            // 
            // ColumnUseDefaultConfig
            // 
            this.ColumnUseDefaultConfig.FalseValue = "false";
            this.ColumnUseDefaultConfig.HeaderText = "useDefaultConfig";
            this.ColumnUseDefaultConfig.IndeterminateValue = "Indeterminate";
            this.ColumnUseDefaultConfig.MinimumWidth = 6;
            this.ColumnUseDefaultConfig.Name = "ColumnUseDefaultConfig";
            this.ColumnUseDefaultConfig.ThreeState = true;
            this.ColumnUseDefaultConfig.TrueValue = "true";
            this.ColumnUseDefaultConfig.Width = 94;
            // 
            // ColumnRequiredForPlay
            // 
            this.ColumnRequiredForPlay.FalseValue = "false";
            this.ColumnRequiredForPlay.HeaderText = "requiredForPlay";
            this.ColumnRequiredForPlay.IndeterminateValue = "Indeterminate";
            this.ColumnRequiredForPlay.MinimumWidth = 6;
            this.ColumnRequiredForPlay.Name = "ColumnRequiredForPlay";
            this.ColumnRequiredForPlay.ThreeState = true;
            this.ColumnRequiredForPlay.TrueValue = "true";
            this.ColumnRequiredForPlay.Width = 75;
            // 
            // ColumnTimeToLive
            // 
            this.ColumnTimeToLive.HeaderText = "timeToLive";
            this.ColumnTimeToLive.MinimumWidth = 6;
            this.ColumnTimeToLive.Name = "ColumnTimeToLive";
            this.ColumnTimeToLive.Width = 75;
            // 
            // ColumnNoResponseTimer
            // 
            this.ColumnNoResponseTimer.HeaderText = "noResponseTimer";
            this.ColumnNoResponseTimer.MinimumWidth = 6;
            this.ColumnNoResponseTimer.Name = "ColumnNoResponseTimer";
            this.ColumnNoResponseTimer.Width = 75;
            // 
            // ColumnAllowMulticast
            // 
            this.ColumnAllowMulticast.FalseValue = "false";
            this.ColumnAllowMulticast.HeaderText = "allowMulticast";
            this.ColumnAllowMulticast.IndeterminateValue = "Indeterminate";
            this.ColumnAllowMulticast.MinimumWidth = 6;
            this.ColumnAllowMulticast.Name = "ColumnAllowMulticast";
            this.ColumnAllowMulticast.ThreeState = true;
            this.ColumnAllowMulticast.TrueValue = "true";
            this.ColumnAllowMulticast.Width = 75;
            // 
            // ColumnCanModLocal
            // 
            this.ColumnCanModLocal.FalseValue = "false";
            this.ColumnCanModLocal.HeaderText = "canModLocal";
            this.ColumnCanModLocal.IndeterminateValue = "Indeterminate";
            this.ColumnCanModLocal.MinimumWidth = 6;
            this.ColumnCanModLocal.Name = "ColumnCanModLocal";
            this.ColumnCanModLocal.ThreeState = true;
            this.ColumnCanModLocal.TrueValue = "true";
            this.ColumnCanModLocal.Width = 75;
            // 
            // ColumnDisplayCommFault
            // 
            this.ColumnDisplayCommFault.FalseValue = "false";
            this.ColumnDisplayCommFault.HeaderText = "displayCommFault";
            this.ColumnDisplayCommFault.IndeterminateValue = "Indeterminate";
            this.ColumnDisplayCommFault.MinimumWidth = 6;
            this.ColumnDisplayCommFault.Name = "ColumnDisplayCommFault";
            this.ColumnDisplayCommFault.ThreeState = true;
            this.ColumnDisplayCommFault.TrueValue = "true";
            this.ColumnDisplayCommFault.Width = 75;
            // 
            // ColumnCanModRemote
            // 
            this.ColumnCanModRemote.FalseValue = "false";
            this.ColumnCanModRemote.HeaderText = "canModRemote";
            this.ColumnCanModRemote.IndeterminateValue = "Indeterminate";
            this.ColumnCanModRemote.MinimumWidth = 6;
            this.ColumnCanModRemote.Name = "ColumnCanModRemote";
            this.ColumnCanModRemote.ThreeState = true;
            this.ColumnCanModRemote.TrueValue = "true";
            this.ColumnCanModRemote.Width = 75;
            // 
            // buttonSendCommand
            // 
            this.buttonSendCommand.AutoSize = true;
            this.buttonSendCommand.Location = new System.Drawing.Point(269, 469);
            this.buttonSendCommand.Margin = new System.Windows.Forms.Padding(4);
            this.buttonSendCommand.Name = "buttonSendCommand";
            this.buttonSendCommand.Size = new System.Drawing.Size(123, 28);
            this.buttonSendCommand.TabIndex = 0;
            this.buttonSendCommand.Text = "Send Command";
            this.buttonSendCommand.UseVisualStyleBackColor = true;
            this.buttonSendCommand.Click += new System.EventHandler(this.buttonSendCommand_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(445, 469);
            this.buttonCancel.Margin = new System.Windows.Forms.Padding(4);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(123, 28);
            this.buttonCancel.TabIndex = 1;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonEditDevices
            // 
            this.buttonEditDevices.Location = new System.Drawing.Point(733, 17);
            this.buttonEditDevices.Margin = new System.Windows.Forms.Padding(4);
            this.buttonEditDevices.Name = "buttonEditDevices";
            this.buttonEditDevices.Size = new System.Drawing.Size(100, 28);
            this.buttonEditDevices.TabIndex = 0;
            this.buttonEditDevices.Text = "Edit Devices";
            this.buttonEditDevices.UseVisualStyleBackColor = true;
            this.buttonEditDevices.Click += new System.EventHandler(this.buttonEditDevices_Click);
            // 
            // buttonAddHost
            // 
            this.buttonAddHost.Location = new System.Drawing.Point(733, 53);
            this.buttonAddHost.Margin = new System.Windows.Forms.Padding(4);
            this.buttonAddHost.Name = "buttonAddHost";
            this.buttonAddHost.Size = new System.Drawing.Size(100, 28);
            this.buttonAddHost.TabIndex = 1;
            this.buttonAddHost.Text = "Add Host";
            this.buttonAddHost.UseVisualStyleBackColor = true;
            this.buttonAddHost.Click += new System.EventHandler(this.buttonAddHost_Click);
            // 
            // groupBoxSetHostItem
            // 
            this.groupBoxSetHostItem.Controls.Add(this.btnResetHost);
            this.groupBoxSetHostItem.Controls.Add(this.buttonDeleteHost);
            this.groupBoxSetHostItem.Controls.Add(this.buttonEditDevices);
            this.groupBoxSetHostItem.Controls.Add(this.buttonAddHost);
            this.groupBoxSetHostItem.Controls.Add(this.dataGridViewSetHostItem);
            this.groupBoxSetHostItem.Location = new System.Drawing.Point(0, 82);
            this.groupBoxSetHostItem.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxSetHostItem.Name = "groupBoxSetHostItem";
            this.groupBoxSetHostItem.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxSetHostItem.Size = new System.Drawing.Size(839, 233);
            this.groupBoxSetHostItem.TabIndex = 3;
            this.groupBoxSetHostItem.TabStop = false;
            this.groupBoxSetHostItem.Text = "setHostItem";
            // 
            // btnResetHost
            // 
            this.btnResetHost.Location = new System.Drawing.Point(733, 89);
            this.btnResetHost.Margin = new System.Windows.Forms.Padding(4);
            this.btnResetHost.Name = "btnResetHost";
            this.btnResetHost.Size = new System.Drawing.Size(100, 28);
            this.btnResetHost.TabIndex = 3;
            this.btnResetHost.Text = "Reset Host";
            this.btnResetHost.UseVisualStyleBackColor = true;
            this.btnResetHost.Click += new System.EventHandler(this.btnResetHost_Click);
            // 
            // buttonDeleteHost
            // 
            this.buttonDeleteHost.Location = new System.Drawing.Point(733, 124);
            this.buttonDeleteHost.Margin = new System.Windows.Forms.Padding(4);
            this.buttonDeleteHost.Name = "buttonDeleteHost";
            this.buttonDeleteHost.Size = new System.Drawing.Size(100, 28);
            this.buttonDeleteHost.TabIndex = 2;
            this.buttonDeleteHost.Text = "Delete Host";
            this.buttonDeleteHost.UseVisualStyleBackColor = true;
            this.buttonDeleteHost.Click += new System.EventHandler(this.buttonDeleteHost_Click);
            // 
            // groupBoxAuthorizeItem
            // 
            this.groupBoxAuthorizeItem.Controls.Add(this.buttonDeleteAuthorizeHost);
            this.groupBoxAuthorizeItem.Controls.Add(this.buttonAddAuthorizeHost);
            this.groupBoxAuthorizeItem.Controls.Add(this.dataGridViewAuthorizeItem);
            this.groupBoxAuthorizeItem.Location = new System.Drawing.Point(0, 322);
            this.groupBoxAuthorizeItem.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxAuthorizeItem.Name = "groupBoxAuthorizeItem";
            this.groupBoxAuthorizeItem.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxAuthorizeItem.Size = new System.Drawing.Size(839, 139);
            this.groupBoxAuthorizeItem.TabIndex = 4;
            this.groupBoxAuthorizeItem.TabStop = false;
            this.groupBoxAuthorizeItem.Text = "authorizeItem";
            // 
            // buttonDeleteAuthorizeHost
            // 
            this.buttonDeleteAuthorizeHost.Location = new System.Drawing.Point(733, 53);
            this.buttonDeleteAuthorizeHost.Margin = new System.Windows.Forms.Padding(4);
            this.buttonDeleteAuthorizeHost.Name = "buttonDeleteAuthorizeHost";
            this.buttonDeleteAuthorizeHost.Size = new System.Drawing.Size(100, 28);
            this.buttonDeleteAuthorizeHost.TabIndex = 1;
            this.buttonDeleteAuthorizeHost.Text = "Delete Host";
            this.buttonDeleteAuthorizeHost.UseVisualStyleBackColor = true;
            this.buttonDeleteAuthorizeHost.Click += new System.EventHandler(this.buttonDeleteAuthorizeHost_Click);
            // 
            // buttonAddAuthorizeHost
            // 
            this.buttonAddAuthorizeHost.Location = new System.Drawing.Point(733, 17);
            this.buttonAddAuthorizeHost.Margin = new System.Windows.Forms.Padding(4);
            this.buttonAddAuthorizeHost.Name = "buttonAddAuthorizeHost";
            this.buttonAddAuthorizeHost.Size = new System.Drawing.Size(100, 28);
            this.buttonAddAuthorizeHost.TabIndex = 0;
            this.buttonAddAuthorizeHost.Text = "Add Host";
            this.buttonAddAuthorizeHost.UseVisualStyleBackColor = true;
            this.buttonAddAuthorizeHost.Click += new System.EventHandler(this.buttonAddAuthorizeHost_Click);
            // 
            // dataGridViewAuthorizeItem
            // 
            this.dataGridViewAuthorizeItem.AllowUserToAddRows = false;
            this.dataGridViewAuthorizeItem.AllowUserToDeleteRows = false;
            this.dataGridViewAuthorizeItem.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridViewAuthorizeItem.BackgroundColor = System.Drawing.Color.LightCyan;
            this.dataGridViewAuthorizeItem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAuthorizeItem.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnAuthorizeHostId,
            this.ColumnAuthorizeTimeoutDate,
            this.ColumnAuthorizeTimeoutAction});
            this.dataGridViewAuthorizeItem.Location = new System.Drawing.Point(8, 17);
            this.dataGridViewAuthorizeItem.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewAuthorizeItem.Name = "dataGridViewAuthorizeItem";
            this.dataGridViewAuthorizeItem.RowHeadersVisible = false;
            this.dataGridViewAuthorizeItem.RowHeadersWidth = 51;
            this.dataGridViewAuthorizeItem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridViewAuthorizeItem.Size = new System.Drawing.Size(717, 114);
            this.dataGridViewAuthorizeItem.TabIndex = 2;
            // 
            // ColumnAuthorizeHostId
            // 
            this.ColumnAuthorizeHostId.HeaderText = "hostId";
            this.ColumnAuthorizeHostId.MinimumWidth = 6;
            this.ColumnAuthorizeHostId.Name = "ColumnAuthorizeHostId";
            this.ColumnAuthorizeHostId.Width = 55;
            // 
            // ColumnAuthorizeTimeoutDate
            // 
            this.ColumnAuthorizeTimeoutDate.HeaderText = "timeoutDate";
            this.ColumnAuthorizeTimeoutDate.MinimumWidth = 6;
            this.ColumnAuthorizeTimeoutDate.Name = "ColumnAuthorizeTimeoutDate";
            this.ColumnAuthorizeTimeoutDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColumnAuthorizeTimeoutDate.Width = 230;
            // 
            // ColumnAuthorizeTimeoutAction
            // 
            this.ColumnAuthorizeTimeoutAction.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.ColumnAuthorizeTimeoutAction.HeaderText = "timeoutAction";
            this.ColumnAuthorizeTimeoutAction.Items.AddRange(new object[] {
            "",
            "G2S_abort",
            "G2S_ignore"});
            this.ColumnAuthorizeTimeoutAction.MinimumWidth = 6;
            this.ColumnAuthorizeTimeoutAction.Name = "ColumnAuthorizeTimeoutAction";
            this.ColumnAuthorizeTimeoutAction.Width = 230;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "hostIndex";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Width = 75;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "hostId";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 50;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "hostLocation";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 75;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "timeToLive";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 75;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "noResponseTimer";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 75;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.HeaderText = "hostId";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Width = 55;
            // 
            // calendarColumn1
            // 
            this.calendarColumn1.HeaderText = "timeoutDate";
            this.calendarColumn1.MinimumWidth = 6;
            this.calendarColumn1.Name = "calendarColumn1";
            this.calendarColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.calendarColumn1.Width = 230;
            // 
            // groupBoxSetCommChange
            // 
            this.groupBoxSetCommChange.Controls.Add(this.dataGridViewSetCommChange);
            this.groupBoxSetCommChange.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxSetCommChange.Location = new System.Drawing.Point(0, 0);
            this.groupBoxSetCommChange.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxSetCommChange.Name = "groupBoxSetCommChange";
            this.groupBoxSetCommChange.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxSetCommChange.Size = new System.Drawing.Size(839, 75);
            this.groupBoxSetCommChange.TabIndex = 2;
            this.groupBoxSetCommChange.TabStop = false;
            this.groupBoxSetCommChange.Text = "setCommChange";
            // 
            // dataGridViewSetCommChange
            // 
            this.dataGridViewSetCommChange.AllowUserToAddRows = false;
            this.dataGridViewSetCommChange.AllowUserToDeleteRows = false;
            this.dataGridViewSetCommChange.AllowUserToResizeRows = false;
            this.dataGridViewSetCommChange.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridViewSetCommChange.BackgroundColor = System.Drawing.Color.LightCyan;
            this.dataGridViewSetCommChange.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSetCommChange.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnConfigurationId,
            this.ColumnApplyCondition,
            this.ColumnDisableCondition,
            this.ColumnStartDateTime,
            this.ColumnEndDateTime,
            this.ColumnRestartAfter});
            this.dataGridViewSetCommChange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewSetCommChange.Location = new System.Drawing.Point(4, 19);
            this.dataGridViewSetCommChange.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewSetCommChange.Name = "dataGridViewSetCommChange";
            this.dataGridViewSetCommChange.RowHeadersVisible = false;
            this.dataGridViewSetCommChange.RowHeadersWidth = 51;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.LightCyan;
            this.dataGridViewSetCommChange.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridViewSetCommChange.Size = new System.Drawing.Size(831, 52);
            this.dataGridViewSetCommChange.TabIndex = 0;
            // 
            // ColumnConfigurationId
            // 
            this.ColumnConfigurationId.HeaderText = "configurationId";
            this.ColumnConfigurationId.MinimumWidth = 6;
            this.ColumnConfigurationId.Name = "ColumnConfigurationId";
            this.ColumnConfigurationId.ToolTipText = "The attribute will not be included in the command when its value is left blank.";
            this.ColumnConfigurationId.Width = 85;
            // 
            // ColumnApplyCondition
            // 
            dataGridViewCellStyle1.NullValue = "G2S_immediate";
            this.ColumnApplyCondition.DefaultCellStyle = dataGridViewCellStyle1;
            this.ColumnApplyCondition.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.ColumnApplyCondition.HeaderText = "applyCondition";
            this.ColumnApplyCondition.Items.AddRange(new object[] {
            "",
            "G2S_cancel",
            "G2S_disable",
            "G2S_egmAction",
            "G2S_immediate"});
            this.ColumnApplyCondition.MinimumWidth = 6;
            this.ColumnApplyCondition.Name = "ColumnApplyCondition";
            this.ColumnApplyCondition.Sorted = true;
            this.ColumnApplyCondition.Width = 90;
            // 
            // ColumnDisableCondition
            // 
            dataGridViewCellStyle2.NullValue = "G2S_none";
            this.ColumnDisableCondition.DefaultCellStyle = dataGridViewCellStyle2;
            this.ColumnDisableCondition.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.ColumnDisableCondition.HeaderText = "disableCondition";
            this.ColumnDisableCondition.Items.AddRange(new object[] {
            "",
            "G2S_none",
            "G2S_immediate",
            "G2S_zeroCredits",
            "G2S_idle"});
            this.ColumnDisableCondition.MinimumWidth = 6;
            this.ColumnDisableCondition.Name = "ColumnDisableCondition";
            this.ColumnDisableCondition.Width = 90;
            // 
            // ColumnStartDateTime
            // 
            this.ColumnStartDateTime.HeaderText = "startDateTime";
            this.ColumnStartDateTime.MinimumWidth = 6;
            this.ColumnStartDateTime.Name = "ColumnStartDateTime";
            this.ColumnStartDateTime.Width = 140;
            // 
            // ColumnEndDateTime
            // 
            this.ColumnEndDateTime.HeaderText = "endDateTime";
            this.ColumnEndDateTime.MinimumWidth = 6;
            this.ColumnEndDateTime.Name = "ColumnEndDateTime";
            this.ColumnEndDateTime.Width = 140;
            // 
            // ColumnRestartAfter
            // 
            this.ColumnRestartAfter.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.ColumnRestartAfter.HeaderText = "restartAfter";
            this.ColumnRestartAfter.Items.AddRange(new object[] {
            "",
            "false",
            "true"});
            this.ColumnRestartAfter.MinimumWidth = 6;
            this.ColumnRestartAfter.Name = "ColumnRestartAfter";
            this.ColumnRestartAfter.Width = 75;
            // 
            // FormSetCommChange1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(839, 505);
            this.Controls.Add(this.groupBoxSetCommChange);
            this.Controls.Add(this.groupBoxSetHostItem);
            this.Controls.Add(this.groupBoxAuthorizeItem);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonSendCommand);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormSetCommChange1";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "commConfig.setCommChange";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSetHostItem)).EndInit();
            this.groupBoxSetHostItem.ResumeLayout(false);
            this.groupBoxAuthorizeItem.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAuthorizeItem)).EndInit();
            this.groupBoxSetCommChange.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSetCommChange)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewSetHostItem;
        private System.Windows.Forms.Button buttonSendCommand;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonEditDevices;
        private System.Windows.Forms.Button buttonAddHost;
        private System.Windows.Forms.GroupBox groupBoxSetHostItem;
        private System.Windows.Forms.Button buttonDeleteHost;
        private System.Windows.Forms.GroupBox groupBoxAuthorizeItem;
        private System.Windows.Forms.DataGridView dataGridViewAuthorizeItem;
        private System.Windows.Forms.Button buttonDeleteAuthorizeHost;
        private System.Windows.Forms.Button buttonAddAuthorizeHost;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private CalendarColumn calendarColumn1;
        private System.Windows.Forms.GroupBox groupBoxSetCommChange;
        private System.Windows.Forms.DataGridView dataGridViewSetCommChange;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnAuthorizeHostId;
        private CalendarColumn ColumnAuthorizeTimeoutDate;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColumnAuthorizeTimeoutAction;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnHostIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnHostId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnHostLocation;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColumnHostRegistered;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColumnUseDefaultConfig;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColumnRequiredForPlay;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnTimeToLive;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnNoResponseTimer;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColumnAllowMulticast;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColumnCanModLocal;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColumnDisplayCommFault;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColumnCanModRemote;
        private System.Windows.Forms.Button btnResetHost;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnConfigurationId;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColumnApplyCondition;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColumnDisableCondition;
        private CalendarColumn ColumnStartDateTime;
        private CalendarColumn ColumnEndDateTime;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColumnRestartAfter;
    }
}