namespace optionConfig
{
    partial class MainFormOptionConfig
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
            if (disposing && (components != null))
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.listViewOptionConfig = new System.Windows.Forms.ListView();
            this.columnHeaderOption = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.treeViewClasses = new System.Windows.Forms.TreeView();
            this.dataGridViewParamIdToCurrentValues = new System.Windows.Forms.DataGridView();
            this.ColumnParamId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDataType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDefaultValues = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnCurrentValues = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonGenerateXML = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.labelConfigId = new System.Windows.Forms.Label();
            this.checkBoxRestartAfter = new System.Windows.Forms.CheckBox();
            this.checkBoxEndDateTime = new System.Windows.Forms.CheckBox();
            this.labelrestAft = new System.Windows.Forms.Label();
            this.comboBoxRestAft = new System.Windows.Forms.ComboBox();
            this.dateTimePickerEndDateTime = new System.Windows.Forms.DateTimePicker();
            this.textBoxConfId = new System.Windows.Forms.TextBox();
            this.dateTimePickerStartDateTime = new System.Windows.Forms.DateTimePicker();
            this.comboBoxApplyCond = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxDisCond = new System.Windows.Forms.ComboBox();
            this.checkBoxStartDateTime = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.labelApplyCond = new System.Windows.Forms.Label();
            this.checkBoxApplyCondition = new System.Windows.Forms.CheckBox();
            this.checkBoxDisableCondition = new System.Windows.Forms.CheckBox();
            this.labelDisCond = new System.Windows.Forms.Label();
            this.buttonAddOption = new System.Windows.Forms.Button();
            this.textBoxHostId = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dateTimePickerTimeOutDate = new System.Windows.Forms.DateTimePicker();
            this.groupBoxAuthorizeList = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.checkBoxTimeoutDate = new System.Windows.Forms.CheckBox();
            this.checkBoxTimeoutAction = new System.Windows.Forms.CheckBox();
            this.checkBoxHostId = new System.Windows.Forms.CheckBox();
            this.comboBoxTimeoutAction = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.treeMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.duplicateNodeMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.sendEmptyMenu = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewParamIdToCurrentValues)).BeginInit();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.groupBoxAuthorizeList.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.treeMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // listViewOptionConfig
            // 
            this.listViewOptionConfig.AccessibleRole = System.Windows.Forms.AccessibleRole.Table;
            this.listViewOptionConfig.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.listViewOptionConfig.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderOption,
            this.columnHeaderValue});
            this.listViewOptionConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewOptionConfig.FullRowSelect = true;
            this.listViewOptionConfig.GridLines = true;
            this.listViewOptionConfig.LabelEdit = true;
            this.listViewOptionConfig.Location = new System.Drawing.Point(405, 4);
            this.listViewOptionConfig.Margin = new System.Windows.Forms.Padding(4);
            this.listViewOptionConfig.Name = "listViewOptionConfig";
            this.listViewOptionConfig.Size = new System.Drawing.Size(607, 202);
            this.listViewOptionConfig.TabIndex = 1;
            this.listViewOptionConfig.UseCompatibleStateImageBehavior = false;
            this.listViewOptionConfig.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderOption
            // 
            this.columnHeaderOption.Text = "Option";
            this.columnHeaderOption.Width = 150;
            // 
            // columnHeaderValue
            // 
            this.columnHeaderValue.Text = "Value";
            this.columnHeaderValue.Width = 300;
            // 
            // treeViewClasses
            // 
            this.treeViewClasses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeViewClasses.Location = new System.Drawing.Point(4, 4);
            this.treeViewClasses.Margin = new System.Windows.Forms.Padding(4);
            this.treeViewClasses.Name = "treeViewClasses";
            this.treeViewClasses.Size = new System.Drawing.Size(385, 267);
            this.treeViewClasses.TabIndex = 3;
            this.treeViewClasses.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TreeView1_AfterSelect);
            this.treeViewClasses.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.TreeView1_NodeMouseClick);
            // 
            // dataGridViewParamIdToCurrentValues
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewParamIdToCurrentValues.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewParamIdToCurrentValues.ColumnHeadersHeight = 30;
            this.dataGridViewParamIdToCurrentValues.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewParamIdToCurrentValues.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnParamId,
            this.ColumnDataType,
            this.ColumnDefaultValues,
            this.ColumnCurrentValues});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewParamIdToCurrentValues.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewParamIdToCurrentValues.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewParamIdToCurrentValues.Location = new System.Drawing.Point(405, 214);
            this.dataGridViewParamIdToCurrentValues.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewParamIdToCurrentValues.Name = "dataGridViewParamIdToCurrentValues";
            this.dataGridViewParamIdToCurrentValues.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewParamIdToCurrentValues.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridViewParamIdToCurrentValues.RowHeadersVisible = false;
            this.dataGridViewParamIdToCurrentValues.RowHeadersWidth = 51;
            this.dataGridViewParamIdToCurrentValues.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dataGridViewParamIdToCurrentValues.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridViewParamIdToCurrentValues.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dataGridViewParamIdToCurrentValues.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.dataGridViewParamIdToCurrentValues.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.dataGridViewParamIdToCurrentValues.RowTemplate.Height = 10;
            this.dataGridViewParamIdToCurrentValues.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewParamIdToCurrentValues.Size = new System.Drawing.Size(607, 479);
            this.dataGridViewParamIdToCurrentValues.TabIndex = 6;
            this.dataGridViewParamIdToCurrentValues.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewParamIdToCurrentValues_CellEndEdit);
            // 
            // ColumnParamId
            // 
            this.ColumnParamId.HeaderText = "paramId";
            this.ColumnParamId.MinimumWidth = 6;
            this.ColumnParamId.Name = "ColumnParamId";
            this.ColumnParamId.Width = 120;
            // 
            // ColumnDataType
            // 
            this.ColumnDataType.HeaderText = "Data Type";
            this.ColumnDataType.MinimumWidth = 6;
            this.ColumnDataType.Name = "ColumnDataType";
            this.ColumnDataType.Width = 125;
            // 
            // ColumnDefaultValues
            // 
            this.ColumnDefaultValues.HeaderText = "Default Values";
            this.ColumnDefaultValues.MinimumWidth = 6;
            this.ColumnDefaultValues.Name = "ColumnDefaultValues";
            this.ColumnDefaultValues.Width = 110;
            // 
            // ColumnCurrentValues
            // 
            this.ColumnCurrentValues.HeaderText = "Current Values";
            this.ColumnCurrentValues.MinimumWidth = 6;
            this.ColumnCurrentValues.Name = "ColumnCurrentValues";
            this.ColumnCurrentValues.Width = 110;
            // 
            // buttonGenerateXML
            // 
            this.buttonGenerateXML.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonGenerateXML.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonGenerateXML.Enabled = false;
            this.buttonGenerateXML.Location = new System.Drawing.Point(4, 4);
            this.buttonGenerateXML.Margin = new System.Windows.Forms.Padding(4);
            this.buttonGenerateXML.Name = "buttonGenerateXML";
            this.buttonGenerateXML.Size = new System.Drawing.Size(184, 40);
            this.buttonGenerateXML.TabIndex = 7;
            this.buttonGenerateXML.Text = "Send setOptionChange";
            this.buttonGenerateXML.UseVisualStyleBackColor = true;
            this.buttonGenerateXML.Click += new System.EventHandler(this.ButtonGenerateXML_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.tableLayoutPanel5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(393, 202);
            this.panel1.TabIndex = 8;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 3;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44.85294F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.14706F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel5.Controls.Add(this.labelConfigId, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.checkBoxRestartAfter, 2, 5);
            this.tableLayoutPanel5.Controls.Add(this.checkBoxEndDateTime, 2, 4);
            this.tableLayoutPanel5.Controls.Add(this.labelrestAft, 0, 5);
            this.tableLayoutPanel5.Controls.Add(this.comboBoxRestAft, 1, 5);
            this.tableLayoutPanel5.Controls.Add(this.dateTimePickerEndDateTime, 1, 4);
            this.tableLayoutPanel5.Controls.Add(this.textBoxConfId, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.dateTimePickerStartDateTime, 1, 3);
            this.tableLayoutPanel5.Controls.Add(this.comboBoxApplyCond, 1, 1);
            this.tableLayoutPanel5.Controls.Add(this.label1, 0, 4);
            this.tableLayoutPanel5.Controls.Add(this.comboBoxDisCond, 1, 2);
            this.tableLayoutPanel5.Controls.Add(this.checkBoxStartDateTime, 2, 3);
            this.tableLayoutPanel5.Controls.Add(this.label5, 0, 3);
            this.tableLayoutPanel5.Controls.Add(this.labelApplyCond, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.checkBoxApplyCondition, 2, 1);
            this.tableLayoutPanel5.Controls.Add(this.checkBoxDisableCondition, 2, 2);
            this.tableLayoutPanel5.Controls.Add(this.labelDisCond, 0, 2);
            this.tableLayoutPanel5.Location = new System.Drawing.Point(11, 7);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 6;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(369, 186);
            this.tableLayoutPanel5.TabIndex = 21;
            // 
            // labelConfigId
            // 
            this.labelConfigId.AutoSize = true;
            this.labelConfigId.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelConfigId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelConfigId.Location = new System.Drawing.Point(23, 0);
            this.labelConfigId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelConfigId.Name = "labelConfigId";
            this.labelConfigId.Size = new System.Drawing.Size(104, 28);
            this.labelConfigId.TabIndex = 0;
            this.labelConfigId.Text = "configurationId";
            // 
            // checkBoxRestartAfter
            // 
            this.checkBoxRestartAfter.AutoSize = true;
            this.checkBoxRestartAfter.Location = new System.Drawing.Point(297, 158);
            this.checkBoxRestartAfter.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxRestartAfter.Name = "checkBoxRestartAfter";
            this.checkBoxRestartAfter.Size = new System.Drawing.Size(18, 17);
            this.checkBoxRestartAfter.TabIndex = 19;
            this.checkBoxRestartAfter.UseVisualStyleBackColor = true;
            this.checkBoxRestartAfter.CheckedChanged += new System.EventHandler(this.CheckBox_CheckedChanged);
            // 
            // checkBoxEndDateTime
            // 
            this.checkBoxEndDateTime.AutoSize = true;
            this.checkBoxEndDateTime.Location = new System.Drawing.Point(297, 127);
            this.checkBoxEndDateTime.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxEndDateTime.Name = "checkBoxEndDateTime";
            this.checkBoxEndDateTime.Size = new System.Drawing.Size(18, 17);
            this.checkBoxEndDateTime.TabIndex = 20;
            this.checkBoxEndDateTime.UseVisualStyleBackColor = true;
            this.checkBoxEndDateTime.CheckedChanged += new System.EventHandler(this.CheckBox_CheckedChanged);
            // 
            // labelrestAft
            // 
            this.labelrestAft.AutoSize = true;
            this.labelrestAft.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelrestAft.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelrestAft.Location = new System.Drawing.Point(47, 154);
            this.labelrestAft.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelrestAft.Name = "labelrestAft";
            this.labelrestAft.Size = new System.Drawing.Size(80, 32);
            this.labelrestAft.TabIndex = 3;
            this.labelrestAft.Text = "restartAfter";
            // 
            // comboBoxRestAft
            // 
            this.comboBoxRestAft.Dock = System.Windows.Forms.DockStyle.Top;
            this.comboBoxRestAft.Enabled = false;
            this.comboBoxRestAft.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxRestAft.FormattingEnabled = true;
            this.comboBoxRestAft.Items.AddRange(new object[] {
            "true",
            "false"});
            this.comboBoxRestAft.Location = new System.Drawing.Point(135, 158);
            this.comboBoxRestAft.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxRestAft.Name = "comboBoxRestAft";
            this.comboBoxRestAft.Size = new System.Drawing.Size(154, 26);
            this.comboBoxRestAft.TabIndex = 7;
            this.comboBoxRestAft.Text = "false";
            // 
            // dateTimePickerEndDateTime
            // 
            this.dateTimePickerEndDateTime.CustomFormat = "MM/dd/yyyy  hh:mm:ss";
            this.dateTimePickerEndDateTime.Dock = System.Windows.Forms.DockStyle.Top;
            this.dateTimePickerEndDateTime.Enabled = false;
            this.dateTimePickerEndDateTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerEndDateTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerEndDateTime.Location = new System.Drawing.Point(135, 127);
            this.dateTimePickerEndDateTime.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePickerEndDateTime.Name = "dateTimePickerEndDateTime";
            this.dateTimePickerEndDateTime.Size = new System.Drawing.Size(154, 24);
            this.dateTimePickerEndDateTime.TabIndex = 13;
            this.dateTimePickerEndDateTime.Value = new System.DateTime(2007, 12, 26, 14, 13, 16, 664);
            // 
            // textBoxConfId
            // 
            this.textBoxConfId.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBoxConfId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxConfId.Location = new System.Drawing.Point(135, 4);
            this.textBoxConfId.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxConfId.Name = "textBoxConfId";
            this.textBoxConfId.Size = new System.Drawing.Size(154, 24);
            this.textBoxConfId.TabIndex = 4;
            this.textBoxConfId.Text = "1";
            // 
            // dateTimePickerStartDateTime
            // 
            this.dateTimePickerStartDateTime.CustomFormat = "MM/dd/yyyy  hh:mm:ss";
            this.dateTimePickerStartDateTime.Dock = System.Windows.Forms.DockStyle.Top;
            this.dateTimePickerStartDateTime.Enabled = false;
            this.dateTimePickerStartDateTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerStartDateTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerStartDateTime.Location = new System.Drawing.Point(135, 93);
            this.dateTimePickerStartDateTime.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePickerStartDateTime.Name = "dateTimePickerStartDateTime";
            this.dateTimePickerStartDateTime.Size = new System.Drawing.Size(154, 24);
            this.dateTimePickerStartDateTime.TabIndex = 12;
            this.dateTimePickerStartDateTime.Value = new System.DateTime(2007, 12, 26, 14, 13, 16, 664);
            // 
            // comboBoxApplyCond
            // 
            this.comboBoxApplyCond.Dock = System.Windows.Forms.DockStyle.Top;
            this.comboBoxApplyCond.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxApplyCond.FormattingEnabled = true;
            this.comboBoxApplyCond.Items.AddRange(new object[] {
            "G2S_immediate",
            "G2S_disable",
            "G2S_egmAction",
            "G2S_cancel"});
            this.comboBoxApplyCond.Location = new System.Drawing.Point(135, 32);
            this.comboBoxApplyCond.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxApplyCond.Name = "comboBoxApplyCond";
            this.comboBoxApplyCond.Size = new System.Drawing.Size(154, 26);
            this.comboBoxApplyCond.TabIndex = 5;
            this.comboBoxApplyCond.Text = "G2S_immediate";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Right;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(31, 123);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 31);
            this.label1.TabIndex = 11;
            this.label1.Text = "endDateTime";
            // 
            // comboBoxDisCond
            // 
            this.comboBoxDisCond.Dock = System.Windows.Forms.DockStyle.Top;
            this.comboBoxDisCond.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxDisCond.FormattingEnabled = true;
            this.comboBoxDisCond.Items.AddRange(new object[] {
            "G2S_none",
            "G2S_immediate",
            "G2S_zeroCredits",
            "G2S_idle"});
            this.comboBoxDisCond.Location = new System.Drawing.Point(135, 60);
            this.comboBoxDisCond.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxDisCond.Name = "comboBoxDisCond";
            this.comboBoxDisCond.Size = new System.Drawing.Size(154, 26);
            this.comboBoxDisCond.TabIndex = 6;
            this.comboBoxDisCond.Text = "G2S_none";
            // 
            // checkBoxStartDateTime
            // 
            this.checkBoxStartDateTime.AutoSize = true;
            this.checkBoxStartDateTime.Location = new System.Drawing.Point(297, 93);
            this.checkBoxStartDateTime.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxStartDateTime.Name = "checkBoxStartDateTime";
            this.checkBoxStartDateTime.Size = new System.Drawing.Size(18, 17);
            this.checkBoxStartDateTime.TabIndex = 17;
            this.checkBoxStartDateTime.UseVisualStyleBackColor = true;
            this.checkBoxStartDateTime.CheckedChanged += new System.EventHandler(this.CheckBox_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Right;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(26, 89);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 34);
            this.label5.TabIndex = 10;
            this.label5.Text = "startDateTime";
            // 
            // labelApplyCond
            // 
            this.labelApplyCond.AutoSize = true;
            this.labelApplyCond.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelApplyCond.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelApplyCond.Location = new System.Drawing.Point(22, 28);
            this.labelApplyCond.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelApplyCond.Name = "labelApplyCond";
            this.labelApplyCond.Size = new System.Drawing.Size(105, 28);
            this.labelApplyCond.TabIndex = 1;
            this.labelApplyCond.Text = "applyCondition";
            // 
            // checkBoxApplyCondition
            // 
            this.checkBoxApplyCondition.AutoSize = true;
            this.checkBoxApplyCondition.Checked = true;
            this.checkBoxApplyCondition.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxApplyCondition.Location = new System.Drawing.Point(297, 32);
            this.checkBoxApplyCondition.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxApplyCondition.Name = "checkBoxApplyCondition";
            this.checkBoxApplyCondition.Size = new System.Drawing.Size(18, 17);
            this.checkBoxApplyCondition.TabIndex = 15;
            this.checkBoxApplyCondition.UseVisualStyleBackColor = true;
            this.checkBoxApplyCondition.CheckedChanged += new System.EventHandler(this.CheckBox_CheckedChanged);
            // 
            // checkBoxDisableCondition
            // 
            this.checkBoxDisableCondition.AutoSize = true;
            this.checkBoxDisableCondition.Checked = true;
            this.checkBoxDisableCondition.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxDisableCondition.Location = new System.Drawing.Point(297, 60);
            this.checkBoxDisableCondition.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxDisableCondition.Name = "checkBoxDisableCondition";
            this.checkBoxDisableCondition.Size = new System.Drawing.Size(18, 17);
            this.checkBoxDisableCondition.TabIndex = 16;
            this.checkBoxDisableCondition.UseVisualStyleBackColor = true;
            this.checkBoxDisableCondition.CheckedChanged += new System.EventHandler(this.CheckBox_CheckedChanged);
            // 
            // labelDisCond
            // 
            this.labelDisCond.AutoSize = true;
            this.labelDisCond.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelDisCond.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDisCond.Location = new System.Drawing.Point(10, 56);
            this.labelDisCond.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelDisCond.Name = "labelDisCond";
            this.labelDisCond.Size = new System.Drawing.Size(117, 33);
            this.labelDisCond.TabIndex = 2;
            this.labelDisCond.Text = "disableCondition";
            // 
            // buttonAddOption
            // 
            this.buttonAddOption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonAddOption.Enabled = false;
            this.buttonAddOption.Location = new System.Drawing.Point(196, 4);
            this.buttonAddOption.Margin = new System.Windows.Forms.Padding(4);
            this.buttonAddOption.Name = "buttonAddOption";
            this.buttonAddOption.Size = new System.Drawing.Size(185, 40);
            this.buttonAddOption.TabIndex = 9;
            this.buttonAddOption.Text = "Add optionGroupId";
            this.buttonAddOption.UseVisualStyleBackColor = true;
            this.buttonAddOption.Click += new System.EventHandler(this.ButtonAddOption_Click);
            // 
            // textBoxHostId
            // 
            this.textBoxHostId.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.textBoxHostId.Enabled = false;
            this.textBoxHostId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxHostId.Location = new System.Drawing.Point(121, 8);
            this.textBoxHostId.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxHostId.Name = "textBoxHostId";
            this.textBoxHostId.Size = new System.Drawing.Size(189, 24);
            this.textBoxHostId.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(15, 81);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "timeoutAction";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(22, 45);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 18);
            this.label3.TabIndex = 1;
            this.label3.Text = "timeOutDate";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(65, 9);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 18);
            this.label4.TabIndex = 0;
            this.label4.Text = "hostId";
            // 
            // dateTimePickerTimeOutDate
            // 
            this.dateTimePickerTimeOutDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerTimeOutDate.CustomFormat = "MM/dd/yyyy  hh:mm:ss";
            this.dateTimePickerTimeOutDate.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dateTimePickerTimeOutDate.Enabled = false;
            this.dateTimePickerTimeOutDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerTimeOutDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerTimeOutDate.Location = new System.Drawing.Point(121, 44);
            this.dateTimePickerTimeOutDate.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePickerTimeOutDate.Name = "dateTimePickerTimeOutDate";
            this.dateTimePickerTimeOutDate.Size = new System.Drawing.Size(189, 24);
            this.dateTimePickerTimeOutDate.TabIndex = 8;
            this.dateTimePickerTimeOutDate.Value = new System.DateTime(2007, 12, 26, 14, 13, 16, 664);
            // 
            // groupBoxAuthorizeList
            // 
            this.groupBoxAuthorizeList.Controls.Add(this.tableLayoutPanel4);
            this.groupBoxAuthorizeList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxAuthorizeList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxAuthorizeList.Location = new System.Drawing.Point(4, 279);
            this.groupBoxAuthorizeList.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxAuthorizeList.Name = "groupBoxAuthorizeList";
            this.groupBoxAuthorizeList.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxAuthorizeList.Size = new System.Drawing.Size(385, 140);
            this.groupBoxAuthorizeList.TabIndex = 12;
            this.groupBoxAuthorizeList.TabStop = false;
            this.groupBoxAuthorizeList.Text = "authorizeList";
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 3;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37.40458F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62.59542F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel4.Controls.Add(this.label4, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.textBoxHostId, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.checkBoxTimeoutDate, 2, 1);
            this.tableLayoutPanel4.Controls.Add(this.dateTimePickerTimeOutDate, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this.checkBoxTimeoutAction, 2, 2);
            this.tableLayoutPanel4.Controls.Add(this.label3, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.label2, 0, 2);
            this.tableLayoutPanel4.Controls.Add(this.checkBoxHostId, 2, 0);
            this.tableLayoutPanel4.Controls.Add(this.comboBoxTimeoutAction, 1, 2);
            this.tableLayoutPanel4.Location = new System.Drawing.Point(4, 26);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 3;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(377, 108);
            this.tableLayoutPanel4.TabIndex = 21;
            // 
            // checkBoxTimeoutDate
            // 
            this.checkBoxTimeoutDate.AutoSize = true;
            this.checkBoxTimeoutDate.Enabled = false;
            this.checkBoxTimeoutDate.Location = new System.Drawing.Point(318, 40);
            this.checkBoxTimeoutDate.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxTimeoutDate.Name = "checkBoxTimeoutDate";
            this.checkBoxTimeoutDate.Size = new System.Drawing.Size(18, 17);
            this.checkBoxTimeoutDate.TabIndex = 18;
            this.checkBoxTimeoutDate.UseVisualStyleBackColor = true;
            this.checkBoxTimeoutDate.CheckedChanged += new System.EventHandler(this.CheckBox_CheckedChanged);
            // 
            // checkBoxTimeoutAction
            // 
            this.checkBoxTimeoutAction.AutoSize = true;
            this.checkBoxTimeoutAction.Enabled = false;
            this.checkBoxTimeoutAction.Location = new System.Drawing.Point(318, 76);
            this.checkBoxTimeoutAction.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxTimeoutAction.Name = "checkBoxTimeoutAction";
            this.checkBoxTimeoutAction.Size = new System.Drawing.Size(18, 17);
            this.checkBoxTimeoutAction.TabIndex = 19;
            this.checkBoxTimeoutAction.UseVisualStyleBackColor = true;
            this.checkBoxTimeoutAction.CheckedChanged += new System.EventHandler(this.CheckBox_CheckedChanged);
            // 
            // checkBoxHostId
            // 
            this.checkBoxHostId.AutoSize = true;
            this.checkBoxHostId.Location = new System.Drawing.Point(318, 4);
            this.checkBoxHostId.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxHostId.Name = "checkBoxHostId";
            this.checkBoxHostId.Size = new System.Drawing.Size(18, 17);
            this.checkBoxHostId.TabIndex = 17;
            this.checkBoxHostId.UseVisualStyleBackColor = true;
            this.checkBoxHostId.CheckedChanged += new System.EventHandler(this.CheckBox_CheckedChanged);
            // 
            // comboBoxTimeoutAction
            // 
            this.comboBoxTimeoutAction.Enabled = false;
            this.comboBoxTimeoutAction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxTimeoutAction.FormattingEnabled = true;
            this.comboBoxTimeoutAction.Items.AddRange(new object[] {
            "G2S_abort",
            "G2S_ignore"});
            this.comboBoxTimeoutAction.Location = new System.Drawing.Point(121, 76);
            this.comboBoxTimeoutAction.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxTimeoutAction.Name = "comboBoxTimeoutAction";
            this.comboBoxTimeoutAction.Size = new System.Drawing.Size(189, 26);
            this.comboBoxTimeoutAction.TabIndex = 20;
            this.comboBoxTimeoutAction.Text = "G2S_ignore";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 39.55027F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.44973F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.listViewOptionConfig, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.dataGridViewParamIdToCurrentValues, 1, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30.21201F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 69.78799F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1016, 697);
            this.tableLayoutPanel1.TabIndex = 13;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.treeViewClasses, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.groupBoxAuthorizeList, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(4, 214);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(393, 479);
            this.tableLayoutPanel2.TabIndex = 14;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.buttonGenerateXML, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.buttonAddOption, 1, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(4, 427);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(385, 48);
            this.tableLayoutPanel3.TabIndex = 15;
            // 
            // treeMenu
            // 
            this.treeMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.treeMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.duplicateNodeMenu,
            this.sendEmptyMenu});
            this.treeMenu.Name = "treeMenu";
            this.treeMenu.Size = new System.Drawing.Size(301, 52);
            this.treeMenu.Opening += new System.ComponentModel.CancelEventHandler(this.TreeMenu_Opening);
            // 
            // duplicateNodeMenu
            // 
            this.duplicateNodeMenu.Name = "duplicateNodeMenu";
            this.duplicateNodeMenu.Size = new System.Drawing.Size(300, 24);
            this.duplicateNodeMenu.Text = "Duplicate Node";
            this.duplicateNodeMenu.Click += new System.EventHandler(this.DuplicateNodeMenu_Click);
            // 
            // sendEmptyMenu
            // 
            this.sendEmptyMenu.Name = "sendEmptyMenu";
            this.sendEmptyMenu.Size = new System.Drawing.Size(300, 24);
            this.sendEmptyMenu.Text = "Send Empty optionCurrentValues ";
            this.sendEmptyMenu.Click += new System.EventHandler(this.SendEmptyMenu_Click);
            // 
            // MainFormOptionConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1016, 697);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainFormOptionConfig";
            this.Text = "optionConfig.setOptionChange";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewParamIdToCurrentValues)).EndInit();
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.groupBoxAuthorizeList.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.treeMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listViewOptionConfig;
        private System.Windows.Forms.ColumnHeader columnHeaderOption;
        private System.Windows.Forms.ColumnHeader columnHeaderValue;
        private System.Windows.Forms.TreeView treeViewClasses;
        private System.Windows.Forms.DataGridView dataGridViewParamIdToCurrentValues;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnParamId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDataType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDefaultValues;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnCurrentValues;
        private System.Windows.Forms.Button buttonGenerateXML;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox comboBoxRestAft;
        private System.Windows.Forms.ComboBox comboBoxDisCond;
        private System.Windows.Forms.ComboBox comboBoxApplyCond;
        private System.Windows.Forms.TextBox textBoxConfId;
        private System.Windows.Forms.Label labelrestAft;
        private System.Windows.Forms.Label labelDisCond;
        private System.Windows.Forms.Label labelApplyCond;
        private System.Windows.Forms.Label labelConfigId;
        private System.Windows.Forms.Button buttonAddOption;
        private System.Windows.Forms.TextBox textBoxHostId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dateTimePickerTimeOutDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerEndDateTime;
        private System.Windows.Forms.DateTimePicker dateTimePickerStartDateTime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBoxAuthorizeList;
        private System.Windows.Forms.CheckBox checkBoxRestartAfter;
        private System.Windows.Forms.CheckBox checkBoxStartDateTime;
        private System.Windows.Forms.CheckBox checkBoxDisableCondition;
        private System.Windows.Forms.CheckBox checkBoxApplyCondition;
        private System.Windows.Forms.CheckBox checkBoxTimeoutAction;
        private System.Windows.Forms.CheckBox checkBoxTimeoutDate;
        private System.Windows.Forms.CheckBox checkBoxHostId;
        private System.Windows.Forms.ComboBox comboBoxTimeoutAction;
        private System.Windows.Forms.CheckBox checkBoxEndDateTime;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.ContextMenuStrip treeMenu;
        private System.Windows.Forms.ToolStripMenuItem duplicateNodeMenu;
        private System.Windows.Forms.ToolStripMenuItem sendEmptyMenu;
    }
}

