namespace G2S_Host_Simulator.ProtocolObjects
{
    using System.Windows.Forms;

    partial class CreateClassXml
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if(disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblClassName = new System.Windows.Forms.Label();
            this.txbClassName = new System.Windows.Forms.TextBox();
            this.txbClassNamespace = new System.Windows.Forms.TextBox();
            this.lblClassNamespace = new System.Windows.Forms.Label();
            this.lblClassSchema = new System.Windows.Forms.Label();
            this.txbClassSchemaFile = new System.Windows.Forms.TextBox();
            this.grpClass = new System.Windows.Forms.GroupBox();
            this.chbHostOwned = new System.Windows.Forms.CheckBox();
            this.lblNamespaceList = new System.Windows.Forms.Label();
            this.dgvNamespaces = new System.Windows.Forms.DataGridView();
            this.NsPrefix = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NsDeclaration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblClassMode = new System.Windows.Forms.Label();
            this.cmbClassMode = new System.Windows.Forms.ComboBox();
            this.chbClassSendResponses = new System.Windows.Forms.CheckBox();
            this.chbClassFilter = new System.Windows.Forms.CheckBox();
            this.chbClassSupported = new System.Windows.Forms.CheckBox();
            this.grpRequests = new System.Windows.Forms.GroupBox();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            this.grpResponses = new System.Windows.Forms.GroupBox();
            this.dgvResponses = new System.Windows.Forms.DataGridView();
            this.EgmRequest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HostResponse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ResponseNamespace = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ResponseSchemaFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EgmRequestFilter = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ResponseFilter = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ResponseSend = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ResponseXml = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ResponseSchemaMode = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.grpErrors = new System.Windows.Forms.GroupBox();
            this.dgvErrors = new System.Windows.Forms.DataGridView();
            this.ErrorCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ErrorFilter = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.grpEvents = new System.Windows.Forms.GroupBox();
            this.dgvEvents = new System.Windows.Forms.DataGridView();
            this.EventCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EventText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpHeartbeat = new System.Windows.Forms.GroupBox();
            this.txbHeartbeat = new System.Windows.Forms.TextBox();
            this.lblHeartbeat = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.lblWarning = new System.Windows.Forms.Label();
            this.cmbEditClass = new System.Windows.Forms.ComboBox();
            this.lblLoad = new System.Windows.Forms.Label();
            this.lblBottomSpacer = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnClear = new System.Windows.Forms.Button();
            this.HostRequest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EgmResponse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RequestNamespace = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RequestSchemaFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RequestFilter = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.EgmResponseFilter = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.RequestSchemaMode = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.grpClass.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNamespaces)).BeginInit();
            this.grpRequests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.grpResponses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResponses)).BeginInit();
            this.grpErrors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvErrors)).BeginInit();
            this.grpEvents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).BeginInit();
            this.grpHeartbeat.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblClassName
            // 
            this.lblClassName.AutoSize = true;
            this.lblClassName.Location = new System.Drawing.Point(11, 30);
            this.lblClassName.Name = "lblClassName";
            this.lblClassName.Size = new System.Drawing.Size(63, 13);
            this.lblClassName.TabIndex = 0;
            this.lblClassName.Text = "Class Name";
            // 
            // txbClassName
            // 
            this.txbClassName.Location = new System.Drawing.Point(107, 26);
            this.txbClassName.Name = "txbClassName";
            this.txbClassName.Size = new System.Drawing.Size(150, 20);
            this.txbClassName.TabIndex = 1;
            // 
            // txbClassNamespace
            // 
            this.txbClassNamespace.Location = new System.Drawing.Point(107, 59);
            this.txbClassNamespace.Name = "txbClassNamespace";
            this.txbClassNamespace.Size = new System.Drawing.Size(150, 20);
            this.txbClassNamespace.TabIndex = 3;
            this.txbClassNamespace.TextChanged += new System.EventHandler(this.TxbClassNamespaceTextChanged);
            // 
            // lblClassNamespace
            // 
            this.lblClassNamespace.AutoSize = true;
            this.lblClassNamespace.Location = new System.Drawing.Point(11, 63);
            this.lblClassNamespace.Name = "lblClassNamespace";
            this.lblClassNamespace.Size = new System.Drawing.Size(93, 13);
            this.lblClassNamespace.TabIndex = 2;
            this.lblClassNamespace.Text = "Namespace Prefix";
            // 
            // lblClassSchema
            // 
            this.lblClassSchema.AutoSize = true;
            this.lblClassSchema.Location = new System.Drawing.Point(14, 96);
            this.lblClassSchema.Name = "lblClassSchema";
            this.lblClassSchema.Size = new System.Drawing.Size(65, 13);
            this.lblClassSchema.TabIndex = 4;
            this.lblClassSchema.Text = "Schema File";
            // 
            // txbClassSchemaFile
            // 
            this.txbClassSchemaFile.Location = new System.Drawing.Point(107, 92);
            this.txbClassSchemaFile.Name = "txbClassSchemaFile";
            this.txbClassSchemaFile.Size = new System.Drawing.Size(150, 20);
            this.txbClassSchemaFile.TabIndex = 5;
            // 
            // grpClass
            // 
            this.grpClass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(232)))), ((int)(((byte)(187)))));
            this.grpClass.Controls.Add(this.chbHostOwned);
            this.grpClass.Controls.Add(this.lblNamespaceList);
            this.grpClass.Controls.Add(this.dgvNamespaces);
            this.grpClass.Controls.Add(this.lblClassMode);
            this.grpClass.Controls.Add(this.lblClassName);
            this.grpClass.Controls.Add(this.lblClassNamespace);
            this.grpClass.Controls.Add(this.lblClassSchema);
            this.grpClass.Controls.Add(this.cmbClassMode);
            this.grpClass.Controls.Add(this.chbClassSendResponses);
            this.grpClass.Controls.Add(this.chbClassFilter);
            this.grpClass.Controls.Add(this.chbClassSupported);
            this.grpClass.Controls.Add(this.txbClassName);
            this.grpClass.Controls.Add(this.txbClassSchemaFile);
            this.grpClass.Controls.Add(this.txbClassNamespace);
            this.grpClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpClass.Location = new System.Drawing.Point(13, 64);
            this.grpClass.Name = "grpClass";
            this.grpClass.Size = new System.Drawing.Size(945, 165);
            this.grpClass.TabIndex = 8;
            this.grpClass.TabStop = false;
            this.grpClass.Text = "Basic Class Info";
            // 
            // chbHostOwned
            // 
            this.chbHostOwned.AutoSize = true;
            this.chbHostOwned.Location = new System.Drawing.Point(298, 126);
            this.chbHostOwned.Name = "chbHostOwned";
            this.chbHostOwned.Size = new System.Drawing.Size(122, 17);
            this.chbHostOwned.TabIndex = 17;
            this.chbHostOwned.Text = "Host Owned Device";
            this.chbHostOwned.UseVisualStyleBackColor = true;
            // 
            // lblNamespaceList
            // 
            this.lblNamespaceList.AutoSize = true;
            this.lblNamespaceList.Location = new System.Drawing.Point(500, 21);
            this.lblNamespaceList.Name = "lblNamespaceList";
            this.lblNamespaceList.Size = new System.Drawing.Size(412, 26);
            this.lblNamespaceList.TabIndex = 16;
            this.lblNamespaceList.Text = "Namespace declarations for class and all commands.\r\nThis section is autopopulated" +
    " with namespace declarations from the class schema file.";
            // 
            // dgvNamespaces
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvNamespaces.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvNamespaces.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNamespaces.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.NsPrefix,
            this.NsDeclaration});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvNamespaces.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvNamespaces.Location = new System.Drawing.Point(500, 50);
            this.dgvNamespaces.Name = "dgvNamespaces";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvNamespaces.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvNamespaces.Size = new System.Drawing.Size(437, 109);
            this.dgvNamespaces.TabIndex = 15;
            this.dgvNamespaces.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.DataGridViewEditingControlShowing);
            this.dgvNamespaces.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DataGridViewMouseUp);
            // 
            // NsPrefix
            // 
            this.NsPrefix.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.NsPrefix.HeaderText = "Prefix";
            this.NsPrefix.Name = "NsPrefix";
            // 
            // NsDeclaration
            // 
            this.NsDeclaration.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NsDeclaration.HeaderText = "Declaration";
            this.NsDeclaration.Name = "NsDeclaration";
            // 
            // lblClassMode
            // 
            this.lblClassMode.AutoSize = true;
            this.lblClassMode.Location = new System.Drawing.Point(14, 130);
            this.lblClassMode.Name = "lblClassMode";
            this.lblClassMode.Size = new System.Drawing.Size(76, 13);
            this.lblClassMode.TabIndex = 14;
            this.lblClassMode.Text = "Schema Mode";
            // 
            // cmbClassMode
            // 
            this.cmbClassMode.CausesValidation = false;
            this.cmbClassMode.FormattingEnabled = true;
            this.cmbClassMode.Items.AddRange(new object[] {
            "Default",
            "Domestic",
            "Italy"});
            this.cmbClassMode.Location = new System.Drawing.Point(107, 125);
            this.cmbClassMode.Name = "cmbClassMode";
            this.cmbClassMode.Size = new System.Drawing.Size(150, 21);
            this.cmbClassMode.TabIndex = 13;
            // 
            // chbClassSendResponses
            // 
            this.chbClassSendResponses.AutoSize = true;
            this.chbClassSendResponses.Checked = true;
            this.chbClassSendResponses.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chbClassSendResponses.Location = new System.Drawing.Point(298, 92);
            this.chbClassSendResponses.Name = "chbClassSendResponses";
            this.chbClassSendResponses.Size = new System.Drawing.Size(121, 17);
            this.chbClassSendResponses.TabIndex = 12;
            this.chbClassSendResponses.Text = "Send All Responses";
            this.chbClassSendResponses.UseVisualStyleBackColor = true;
            // 
            // chbClassFilter
            // 
            this.chbClassFilter.AutoSize = true;
            this.chbClassFilter.Checked = true;
            this.chbClassFilter.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chbClassFilter.Location = new System.Drawing.Point(298, 62);
            this.chbClassFilter.Name = "chbClassFilter";
            this.chbClassFilter.Size = new System.Drawing.Size(165, 17);
            this.chbClassFilter.TabIndex = 11;
            this.chbClassFilter.Text = "Show in Filtered Transactions";
            this.chbClassFilter.UseVisualStyleBackColor = true;
            // 
            // chbClassSupported
            // 
            this.chbClassSupported.AutoSize = true;
            this.chbClassSupported.Checked = true;
            this.chbClassSupported.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chbClassSupported.Location = new System.Drawing.Point(298, 30);
            this.chbClassSupported.Name = "chbClassSupported";
            this.chbClassSupported.Size = new System.Drawing.Size(160, 17);
            this.chbClassSupported.TabIndex = 10;
            this.chbClassSupported.Text = "Class Supported in Simulator";
            this.chbClassSupported.UseVisualStyleBackColor = true;
            // 
            // grpRequests
            // 
            this.grpRequests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(24)))), ((int)(((byte)(43)))));
            this.grpRequests.Controls.Add(this.dgvRequests);
            this.grpRequests.ForeColor = System.Drawing.Color.White;
            this.grpRequests.Location = new System.Drawing.Point(13, 235);
            this.grpRequests.Name = "grpRequests";
            this.grpRequests.Size = new System.Drawing.Size(697, 234);
            this.grpRequests.TabIndex = 9;
            this.grpRequests.TabStop = false;
            this.grpRequests.Text = "Request Commands";
            // 
            // dgvRequests
            // 
            this.dgvRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.dgvRequests.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(167)))), ((int)(((byte)(174)))));
            this.dgvRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRequests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.HostRequest,
            this.EgmResponse,
            this.RequestNamespace,
            this.RequestSchemaFile,
            this.RequestFilter,
            this.EgmResponseFilter,
            this.RequestSchemaMode});
            this.dgvRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRequests.Location = new System.Drawing.Point(3, 16);
            this.dgvRequests.Name = "dgvRequests";
            this.dgvRequests.Size = new System.Drawing.Size(691, 215);
            this.dgvRequests.TabIndex = 0;
            this.dgvRequests.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.DataGridViewEditingControlShowing);
            this.dgvRequests.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DataGridViewMouseUp);
            // 
            // grpResponses
            // 
            this.grpResponses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.grpResponses.Controls.Add(this.dgvResponses);
            this.grpResponses.ForeColor = System.Drawing.Color.White;
            this.grpResponses.Location = new System.Drawing.Point(13, 475);
            this.grpResponses.Name = "grpResponses";
            this.grpResponses.Size = new System.Drawing.Size(942, 176);
            this.grpResponses.TabIndex = 10;
            this.grpResponses.TabStop = false;
            this.grpResponses.Text = "Response Commands";
            // 
            // dgvResponses
            // 
            this.dgvResponses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.dgvResponses.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.dgvResponses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResponses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EgmRequest,
            this.HostResponse,
            this.ResponseNamespace,
            this.ResponseSchemaFile,
            this.EgmRequestFilter,
            this.ResponseFilter,
            this.ResponseSend,
            this.ResponseXml,
            this.ResponseSchemaMode});
            this.dgvResponses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvResponses.Location = new System.Drawing.Point(3, 16);
            this.dgvResponses.Name = "dgvResponses";
            this.dgvResponses.Size = new System.Drawing.Size(936, 157);
            this.dgvResponses.TabIndex = 0;
            this.dgvResponses.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.DataGridViewEditingControlShowing);
            this.dgvResponses.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DataGridViewMouseUp);
            // 
            // EgmRequest
            // 
            this.EgmRequest.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.Black;
            this.EgmRequest.DefaultCellStyle = dataGridViewCellStyle11;
            this.EgmRequest.HeaderText = "EGM Request";
            this.EgmRequest.Name = "EgmRequest";
            this.EgmRequest.Width = 125;
            // 
            // HostResponse
            // 
            this.HostResponse.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.Black;
            this.HostResponse.DefaultCellStyle = dataGridViewCellStyle12;
            this.HostResponse.HeaderText = "Host Response";
            this.HostResponse.Name = "HostResponse";
            this.HostResponse.Width = 125;
            // 
            // ResponseNamespace
            // 
            this.ResponseNamespace.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.Black;
            this.ResponseNamespace.DefaultCellStyle = dataGridViewCellStyle13;
            this.ResponseNamespace.HeaderText = "Namespace Prefix";
            this.ResponseNamespace.Name = "ResponseNamespace";
            this.ResponseNamespace.Width = 70;
            // 
            // ResponseSchemaFile
            // 
            this.ResponseSchemaFile.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.Black;
            this.ResponseSchemaFile.DefaultCellStyle = dataGridViewCellStyle14;
            this.ResponseSchemaFile.HeaderText = "Schema File (If Different)";
            this.ResponseSchemaFile.Name = "ResponseSchemaFile";
            this.ResponseSchemaFile.Width = 70;
            // 
            // EgmRequestFilter
            // 
            this.EgmRequestFilter.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle15.NullValue = true;
            this.EgmRequestFilter.DefaultCellStyle = dataGridViewCellStyle15;
            this.EgmRequestFilter.HeaderText = "Show EGM Requests";
            this.EgmRequestFilter.Name = "EgmRequestFilter";
            this.EgmRequestFilter.Width = 70;
            // 
            // ResponseFilter
            // 
            this.ResponseFilter.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle16.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle16.NullValue = true;
            this.ResponseFilter.DefaultCellStyle = dataGridViewCellStyle16;
            this.ResponseFilter.HeaderText = "Show Host Responses";
            this.ResponseFilter.Name = "ResponseFilter";
            this.ResponseFilter.Width = 70;
            // 
            // ResponseSend
            // 
            this.ResponseSend.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle17.NullValue = true;
            this.ResponseSend.DefaultCellStyle = dataGridViewCellStyle17;
            this.ResponseSend.FillWeight = 75F;
            this.ResponseSend.HeaderText = "Send Response";
            this.ResponseSend.Name = "ResponseSend";
            this.ResponseSend.Width = 65;
            // 
            // ResponseXml
            // 
            this.ResponseXml.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.Black;
            this.ResponseXml.DefaultCellStyle = dataGridViewCellStyle18;
            this.ResponseXml.HeaderText = "Response XML";
            this.ResponseXml.Name = "ResponseXml";
            // 
            // ResponseSchemaMode
            // 
            this.ResponseSchemaMode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle19.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle19.NullValue = "Default";
            this.ResponseSchemaMode.DefaultCellStyle = dataGridViewCellStyle19;
            this.ResponseSchemaMode.HeaderText = "Schema Mode";
            this.ResponseSchemaMode.Items.AddRange(new object[] {
            "Default",
            "Domestic",
            "Italy"});
            this.ResponseSchemaMode.Name = "ResponseSchemaMode";
            this.ResponseSchemaMode.Width = 75;
            // 
            // grpErrors
            // 
            this.grpErrors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(95)))), ((int)(((byte)(36)))));
            this.grpErrors.Controls.Add(this.dgvErrors);
            this.grpErrors.ForeColor = System.Drawing.Color.White;
            this.grpErrors.Location = new System.Drawing.Point(716, 235);
            this.grpErrors.Name = "grpErrors";
            this.grpErrors.Size = new System.Drawing.Size(242, 234);
            this.grpErrors.TabIndex = 11;
            this.grpErrors.TabStop = false;
            this.grpErrors.Text = "Error Codes";
            // 
            // dgvErrors
            // 
            this.dgvErrors.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(198)))), ((int)(((byte)(177)))));
            this.dgvErrors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvErrors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ErrorCode,
            this.ErrorFilter});
            this.dgvErrors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvErrors.Location = new System.Drawing.Point(3, 16);
            this.dgvErrors.Name = "dgvErrors";
            this.dgvErrors.Size = new System.Drawing.Size(236, 215);
            this.dgvErrors.TabIndex = 0;
            this.dgvErrors.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.DataGridViewEditingControlShowing);
            this.dgvErrors.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DataGridViewMouseUp);
            // 
            // ErrorCode
            // 
            this.ErrorCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle20.ForeColor = System.Drawing.Color.Black;
            this.ErrorCode.DefaultCellStyle = dataGridViewCellStyle20;
            this.ErrorCode.HeaderText = "Error Code";
            this.ErrorCode.Name = "ErrorCode";
            // 
            // ErrorFilter
            // 
            this.ErrorFilter.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle21.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle21.NullValue = true;
            this.ErrorFilter.DefaultCellStyle = dataGridViewCellStyle21;
            this.ErrorFilter.HeaderText = "Show Errors";
            this.ErrorFilter.Name = "ErrorFilter";
            // 
            // grpEvents
            // 
            this.grpEvents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(95)))), ((int)(((byte)(36)))));
            this.grpEvents.Controls.Add(this.dgvEvents);
            this.grpEvents.ForeColor = System.Drawing.Color.White;
            this.grpEvents.Location = new System.Drawing.Point(13, 657);
            this.grpEvents.Name = "grpEvents";
            this.grpEvents.Size = new System.Drawing.Size(531, 208);
            this.grpEvents.TabIndex = 12;
            this.grpEvents.TabStop = false;
            this.grpEvents.Text = "Event Codes";
            // 
            // dgvEvents
            // 
            this.dgvEvents.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(198)))), ((int)(((byte)(177)))));
            this.dgvEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEvents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EventCode,
            this.EventText});
            this.dgvEvents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEvents.Location = new System.Drawing.Point(3, 16);
            this.dgvEvents.Name = "dgvEvents";
            this.dgvEvents.Size = new System.Drawing.Size(525, 189);
            this.dgvEvents.TabIndex = 0;
            this.dgvEvents.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.DataGridViewEditingControlShowing);
            this.dgvEvents.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DataGridViewMouseUp);
            // 
            // EventCode
            // 
            this.EventCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle22.ForeColor = System.Drawing.Color.Black;
            this.EventCode.DefaultCellStyle = dataGridViewCellStyle22;
            this.EventCode.HeaderText = "Event Code";
            this.EventCode.Name = "EventCode";
            // 
            // EventText
            // 
            this.EventText.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle23.ForeColor = System.Drawing.Color.Black;
            this.EventText.DefaultCellStyle = dataGridViewCellStyle23;
            this.EventText.HeaderText = "Description";
            this.EventText.Name = "EventText";
            // 
            // grpHeartbeat
            // 
            this.grpHeartbeat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(24)))), ((int)(((byte)(43)))));
            this.grpHeartbeat.Controls.Add(this.txbHeartbeat);
            this.grpHeartbeat.Controls.Add(this.lblHeartbeat);
            this.grpHeartbeat.ForeColor = System.Drawing.Color.White;
            this.grpHeartbeat.Location = new System.Drawing.Point(550, 657);
            this.grpHeartbeat.Name = "grpHeartbeat";
            this.grpHeartbeat.Size = new System.Drawing.Size(408, 208);
            this.grpHeartbeat.TabIndex = 13;
            this.grpHeartbeat.TabStop = false;
            this.grpHeartbeat.Text = "Host Heartbeat";
            // 
            // txbHeartbeat
            // 
            this.txbHeartbeat.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txbHeartbeat.ForeColor = System.Drawing.Color.Black;
            this.txbHeartbeat.Location = new System.Drawing.Point(10, 45);
            this.txbHeartbeat.Multiline = true;
            this.txbHeartbeat.Name = "txbHeartbeat";
            this.txbHeartbeat.Size = new System.Drawing.Size(390, 152);
            this.txbHeartbeat.TabIndex = 1;
            // 
            // lblHeartbeat
            // 
            this.lblHeartbeat.AutoSize = true;
            this.lblHeartbeat.Location = new System.Drawing.Point(7, 20);
            this.lblHeartbeat.Name = "lblHeartbeat";
            this.lblHeartbeat.Size = new System.Drawing.Size(79, 13);
            this.lblHeartbeat.TabIndex = 0;
            this.lblHeartbeat.Text = "Command XML";
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(13, 904);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(65, 23);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancelClick);
            // 
            // btnSubmit
            // 
            this.btnSubmit.AutoSize = true;
            this.btnSubmit.Location = new System.Drawing.Point(868, 890);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(75, 23);
            this.btnSubmit.TabIndex = 15;
            this.btnSubmit.Text = "Save Class";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.BtnSubmitClick);
            // 
            // lblWarning
            // 
            this.lblWarning.AutoSize = true;
            this.lblWarning.Location = new System.Drawing.Point(665, 882);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new System.Drawing.Size(198, 26);
            this.lblWarning.TabIndex = 17;
            this.lblWarning.Text = "NOTE: Saving a class will overwrite any \r\nexisting class xml files of the same na" +
    "me.";
            // 
            // cmbEditClass
            // 
            this.cmbEditClass.CausesValidation = false;
            this.cmbEditClass.FormattingEnabled = true;
            this.cmbEditClass.Location = new System.Drawing.Point(174, 30);
            this.cmbEditClass.Name = "cmbEditClass";
            this.cmbEditClass.Size = new System.Drawing.Size(228, 21);
            this.cmbEditClass.TabIndex = 18;
            this.cmbEditClass.SelectedIndexChanged += new System.EventHandler(this.CmbEditClassSelectedIndexChanged);
            // 
            // lblLoad
            // 
            this.lblLoad.AutoSize = true;
            this.lblLoad.Location = new System.Drawing.Point(22, 33);
            this.lblLoad.Name = "lblLoad";
            this.lblLoad.Size = new System.Drawing.Size(146, 13);
            this.lblLoad.TabIndex = 19;
            this.lblLoad.Text = "Load an existing class to edit:";
            // 
            // lblBottomSpacer
            // 
            this.lblBottomSpacer.AutoSize = true;
            this.lblBottomSpacer.Location = new System.Drawing.Point(13, 926);
            this.lblBottomSpacer.Name = "lblBottomSpacer";
            this.lblBottomSpacer.Size = new System.Drawing.Size(10, 13);
            this.lblBottomSpacer.TabIndex = 20;
            this.lblBottomSpacer.Text = " ";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1026, 24);
            this.menuStrip1.TabIndex = 21;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.BtnCancelClick);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(13, 875);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 22;
            this.btnClear.Text = "Clear Form";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.BtnClearClick);
            // 
            // HostRequest
            // 
            this.HostRequest.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            this.HostRequest.DefaultCellStyle = dataGridViewCellStyle4;
            this.HostRequest.HeaderText = "Host Request";
            this.HostRequest.Name = "HostRequest";
            // 
            // EgmResponse
            // 
            this.EgmResponse.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            this.EgmResponse.DefaultCellStyle = dataGridViewCellStyle5;
            this.EgmResponse.HeaderText = "EGM Response";
            this.EgmResponse.Name = "EgmResponse";
            this.EgmResponse.ToolTipText = "Leave blank to signify a host notification";
            // 
            // RequestNamespace
            // 
            this.RequestNamespace.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            this.RequestNamespace.DefaultCellStyle = dataGridViewCellStyle6;
            this.RequestNamespace.FillWeight = 90F;
            this.RequestNamespace.HeaderText = "Namespace Prefix";
            this.RequestNamespace.Name = "RequestNamespace";
            // 
            // RequestSchemaFile
            // 
            this.RequestSchemaFile.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black;
            this.RequestSchemaFile.DefaultCellStyle = dataGridViewCellStyle7;
            this.RequestSchemaFile.FillWeight = 90F;
            this.RequestSchemaFile.HeaderText = "Schema File (If Different)";
            this.RequestSchemaFile.Name = "RequestSchemaFile";
            // 
            // RequestFilter
            // 
            this.RequestFilter.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.NullValue = true;
            this.RequestFilter.DefaultCellStyle = dataGridViewCellStyle8;
            this.RequestFilter.HeaderText = "Show Host Requests";
            this.RequestFilter.Name = "RequestFilter";
            this.RequestFilter.Width = 75;
            // 
            // EgmResponseFilter
            // 
            this.EgmResponseFilter.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.NullValue = true;
            this.EgmResponseFilter.DefaultCellStyle = dataGridViewCellStyle9;
            this.EgmResponseFilter.HeaderText = "Show EGM Responses";
            this.EgmResponseFilter.Name = "EgmResponseFilter";
            this.EgmResponseFilter.Width = 75;
            // 
            // RequestSchemaMode
            // 
            this.RequestSchemaMode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle10.NullValue = "Default";
            this.RequestSchemaMode.DefaultCellStyle = dataGridViewCellStyle10;
            this.RequestSchemaMode.HeaderText = "Schema Mode";
            this.RequestSchemaMode.Items.AddRange(new object[] {
            "Default",
            "Domestic",
            "Italy"});
            this.RequestSchemaMode.Name = "RequestSchemaMode";
            this.RequestSchemaMode.Width = 85;
            // 
            // CreateClassXml
            // 
            this.AcceptButton = this.btnSubmit;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(1043, 692);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblBottomSpacer);
            this.Controls.Add(this.lblLoad);
            this.Controls.Add(this.cmbEditClass);
            this.Controls.Add(this.lblWarning);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.grpHeartbeat);
            this.Controls.Add(this.grpEvents);
            this.Controls.Add(this.grpErrors);
            this.Controls.Add(this.grpResponses);
            this.Controls.Add(this.grpRequests);
            this.Controls.Add(this.grpClass);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "CreateClassXml";
            this.Padding = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Create A Class Document";
            this.grpClass.ResumeLayout(false);
            this.grpClass.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNamespaces)).EndInit();
            this.grpRequests.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.grpResponses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResponses)).EndInit();
            this.grpErrors.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvErrors)).EndInit();
            this.grpEvents.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).EndInit();
            this.grpHeartbeat.ResumeLayout(false);
            this.grpHeartbeat.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblClassName;
        private System.Windows.Forms.TextBox txbClassName;
        private System.Windows.Forms.TextBox txbClassNamespace;
        private System.Windows.Forms.Label lblClassNamespace;
        private System.Windows.Forms.Label lblClassSchema;
        private System.Windows.Forms.TextBox txbClassSchemaFile;
        private System.Windows.Forms.GroupBox grpClass;
        private System.Windows.Forms.Label lblClassMode;
        private System.Windows.Forms.ComboBox cmbClassMode;
        private System.Windows.Forms.CheckBox chbClassSendResponses;
        private System.Windows.Forms.CheckBox chbClassFilter;
        private System.Windows.Forms.CheckBox chbClassSupported;
        private System.Windows.Forms.GroupBox grpRequests;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.GroupBox grpResponses;
        private System.Windows.Forms.DataGridView dgvResponses;
        private System.Windows.Forms.GroupBox grpErrors;
        private System.Windows.Forms.DataGridView dgvErrors;
        private System.Windows.Forms.GroupBox grpEvents;
        private System.Windows.Forms.DataGridView dgvEvents;
        private System.Windows.Forms.GroupBox grpHeartbeat;
        private System.Windows.Forms.TextBox txbHeartbeat;
        private System.Windows.Forms.Label lblHeartbeat;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.ComboBox cmbEditClass;
        private System.Windows.Forms.Label lblLoad;
        private System.Windows.Forms.Label lblBottomSpacer;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn EventCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn EventText;
        private System.Windows.Forms.Button btnClear;
        private DataGridViewTextBoxColumn ErrorCode;
        private DataGridViewCheckBoxColumn ErrorFilter;
        private Label lblNamespaceList;
        private DataGridView dgvNamespaces;
        private DataGridViewTextBoxColumn NsPrefix;
        private DataGridViewTextBoxColumn NsDeclaration;
        private DataGridViewTextBoxColumn EgmRequest;
        private DataGridViewTextBoxColumn HostResponse;
        private DataGridViewTextBoxColumn ResponseNamespace;
        private DataGridViewTextBoxColumn ResponseSchemaFile;
        private DataGridViewCheckBoxColumn EgmRequestFilter;
        private DataGridViewCheckBoxColumn ResponseFilter;
        private DataGridViewCheckBoxColumn ResponseSend;
        private DataGridViewTextBoxColumn ResponseXml;
        private DataGridViewComboBoxColumn ResponseSchemaMode;
        private CheckBox chbHostOwned;
        private DataGridViewTextBoxColumn HostRequest;
        private DataGridViewTextBoxColumn EgmResponse;
        private DataGridViewTextBoxColumn RequestNamespace;
        private DataGridViewTextBoxColumn RequestSchemaFile;
        private DataGridViewCheckBoxColumn RequestFilter;
        private DataGridViewCheckBoxColumn EgmResponseFilter;
        private DataGridViewComboBoxColumn RequestSchemaMode;
    }
}