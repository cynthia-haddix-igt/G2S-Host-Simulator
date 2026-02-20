namespace G2S_Host_Simulator {
    partial class DisplayMessageForm {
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
            this.PrevButton = new System.Windows.Forms.Button();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.xmlRadioButton = new System.Windows.Forms.RadioButton();
            this.xmlSoapRadioButton = new System.Windows.Forms.RadioButton();
            this.TLPMain = new System.Windows.Forms.TableLayoutPanel();
            this.TLPBottom = new System.Windows.Forms.TableLayoutPanel();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblFind = new System.Windows.Forms.Label();
            this.txbFind = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.NextButton = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.FileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.alphabetizeMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1.SuspendLayout();
            this.TLPMain.SuspendLayout();
            this.TLPBottom.SuspendLayout();
            this.grpSearch.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // PrevButton
            // 
            this.PrevButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.PrevButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.PrevButton.Location = new System.Drawing.Point(36, 84);
            this.PrevButton.Margin = new System.Windows.Forms.Padding(4);
            this.PrevButton.Name = "PrevButton";
            this.PrevButton.Size = new System.Drawing.Size(167, 27);
            this.PrevButton.TabIndex = 7;
            this.PrevButton.Text = "&Previous Message";
            this.PrevButton.UseVisualStyleBackColor = true;
            this.PrevButton.Click += new System.EventHandler(this.PrevButton_Click);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBox1.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox1.Location = new System.Drawing.Point(4, 4);
            this.richTextBox1.Margin = new System.Windows.Forms.Padding(4);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(722, 455);
            this.richTextBox1.TabIndex = 0;
            this.richTextBox1.Text = "";
            this.richTextBox1.WordWrap = false;
            // 
            // groupBox1
            // 
            this.TLPBottom.SetColumnSpan(this.groupBox1, 2);
            this.groupBox1.Controls.Add(this.xmlRadioButton);
            this.groupBox1.Controls.Add(this.xmlSoapRadioButton);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(4, 4);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(472, 72);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "View";
            // 
            // xmlRadioButton
            // 
            this.xmlRadioButton.AutoSize = true;
            this.xmlRadioButton.Checked = global::G2S_Host_Simulator.Properties.Settings.Default.radioViewMessageXML;
            this.xmlRadioButton.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::G2S_Host_Simulator.Properties.Settings.Default, "radioViewMessageXML", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.xmlRadioButton.Location = new System.Drawing.Point(8, 46);
            this.xmlRadioButton.Margin = new System.Windows.Forms.Padding(4);
            this.xmlRadioButton.Name = "xmlRadioButton";
            this.xmlRadioButton.Size = new System.Drawing.Size(118, 21);
            this.xmlRadioButton.TabIndex = 5;
            this.xmlRadioButton.TabStop = true;
            this.xmlRadioButton.Text = "XML message";
            this.xmlRadioButton.UseVisualStyleBackColor = true;
            this.xmlRadioButton.Enter += new System.EventHandler(this.radioButton_Enter);
            // 
            // xmlSoapRadioButton
            // 
            this.xmlSoapRadioButton.AutoSize = true;
            this.xmlSoapRadioButton.Checked = global::G2S_Host_Simulator.Properties.Settings.Default.radioViewMessageSOAP_XML;
            this.xmlSoapRadioButton.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::G2S_Host_Simulator.Properties.Settings.Default, "radioViewMessageSOAP_XML", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.xmlSoapRadioButton.Location = new System.Drawing.Point(8, 17);
            this.xmlSoapRadioButton.Margin = new System.Windows.Forms.Padding(4);
            this.xmlSoapRadioButton.Name = "xmlSoapRadioButton";
            this.xmlSoapRadioButton.Size = new System.Drawing.Size(234, 21);
            this.xmlSoapRadioButton.TabIndex = 4;
            this.xmlSoapRadioButton.Text = "XML message + SOAP envelope";
            this.xmlSoapRadioButton.UseVisualStyleBackColor = true;
            this.xmlSoapRadioButton.Enter += new System.EventHandler(this.radioButton_Enter);
            // 
            // TLPMain
            // 
            this.TLPMain.AutoSize = true;
            this.TLPMain.ColumnCount = 1;
            this.TLPMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TLPMain.Controls.Add(this.richTextBox1, 0, 0);
            this.TLPMain.Controls.Add(this.TLPBottom, 1, 1);
            this.TLPMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TLPMain.Location = new System.Drawing.Point(0, 48);
            this.TLPMain.Margin = new System.Windows.Forms.Padding(4);
            this.TLPMain.Name = "TLPMain";
            this.TLPMain.RowCount = 2;
            this.TLPMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TLPMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 123F));
            this.TLPMain.Size = new System.Drawing.Size(730, 586);
            this.TLPMain.TabIndex = 7;
            // 
            // TLPBottom
            // 
            this.TLPBottom.ColumnCount = 3;
            this.TLPBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.TLPBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.TLPBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.TLPBottom.Controls.Add(this.groupBox1, 0, 0);
            this.TLPBottom.Controls.Add(this.grpSearch, 2, 0);
            this.TLPBottom.Controls.Add(this.PrevButton, 0, 1);
            this.TLPBottom.Controls.Add(this.NextButton, 2, 1);
            this.TLPBottom.Controls.Add(this.button2, 1, 1);
            this.TLPBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TLPBottom.Location = new System.Drawing.Point(4, 467);
            this.TLPBottom.Margin = new System.Windows.Forms.Padding(4);
            this.TLPBottom.Name = "TLPBottom";
            this.TLPBottom.RowCount = 2;
            this.TLPBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.TLPBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.TLPBottom.Size = new System.Drawing.Size(722, 115);
            this.TLPBottom.TabIndex = 3;
            // 
            // grpSearch
            // 
            this.grpSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSearch.Controls.Add(this.lblFind);
            this.grpSearch.Controls.Add(this.txbFind);
            this.grpSearch.Controls.Add(this.btnFind);
            this.grpSearch.Location = new System.Drawing.Point(484, 4);
            this.grpSearch.Margin = new System.Windows.Forms.Padding(4);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Padding = new System.Windows.Forms.Padding(4);
            this.grpSearch.Size = new System.Drawing.Size(234, 72);
            this.grpSearch.TabIndex = 9;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Text Search";
            // 
            // lblFind
            // 
            this.lblFind.AutoSize = true;
            this.lblFind.ForeColor = System.Drawing.Color.MediumBlue;
            this.lblFind.Location = new System.Drawing.Point(9, 50);
            this.lblFind.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFind.Name = "lblFind";
            this.lblFind.Size = new System.Drawing.Size(204, 17);
            this.lblFind.TabIndex = 2;
            this.lblFind.Text = "Click \"Find\" for next occurrence";
            this.lblFind.Visible = false;
            // 
            // txbFind
            // 
            this.txbFind.Location = new System.Drawing.Point(8, 20);
            this.txbFind.Margin = new System.Windows.Forms.Padding(4);
            this.txbFind.Name = "txbFind";
            this.txbFind.Size = new System.Drawing.Size(167, 22);
            this.txbFind.TabIndex = 1;
            this.txbFind.TextChanged += new System.EventHandler(this.txbFind_TextChanged);
            this.txbFind.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txbFind_KeyDown);
            // 
            // btnFind
            // 
            this.btnFind.Location = new System.Drawing.Point(184, 17);
            this.btnFind.Margin = new System.Windows.Forms.Padding(4);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(49, 28);
            this.btnFind.TabIndex = 0;
            this.btnFind.Text = "Find";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // NextButton
            // 
            this.NextButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.NextButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.NextButton.Location = new System.Drawing.Point(517, 84);
            this.NextButton.Margin = new System.Windows.Forms.Padding(4);
            this.NextButton.Name = "NextButton";
            this.NextButton.Size = new System.Drawing.Size(167, 27);
            this.NextButton.TabIndex = 8;
            this.NextButton.Text = "&Next Message";
            this.NextButton.UseVisualStyleBackColor = true;
            this.NextButton.Click += new System.EventHandler(this.NextButton_Click);
            // 
            // button2
            // 
            this.button2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button2.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.button2.Location = new System.Drawing.Point(310, 84);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(100, 27);
            this.button2.TabIndex = 1;
            this.button2.Text = "OK";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(730, 38);
            this.menuStrip1.TabIndex = 8;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // FileMenuItem
            // 
            this.FileMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saveToolStripMenuItem,
            this.alphabetizeMenuItem});
            this.FileMenuItem.Name = "FileMenuItem";
            this.FileMenuItem.Size = new System.Drawing.Size(46, 34);
            this.FileMenuItem.Text = "File";
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(323, 26);
            this.saveToolStripMenuItem.Text = "Save Displayed Messages";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // alphabetizeMenuItem
            // 
            this.alphabetizeMenuItem.Name = "alphabetizeMenuItem";
            this.alphabetizeMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.L)));
            this.alphabetizeMenuItem.Size = new System.Drawing.Size(323, 26);
            this.alphabetizeMenuItem.Text = "Alphabetize XML Attributes";
            this.alphabetizeMenuItem.Click += new System.EventHandler(this.alphabetizeMenuItem_Click);
            // 
            // DisplayMessageForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = global::G2S_Host_Simulator.Properties.Settings.Default.clientSizeDisplayMessageForm;
            this.Controls.Add(this.TLPMain);
            this.Controls.Add(this.menuStrip1);
            this.DataBindings.Add(new System.Windows.Forms.Binding("ClientSize", global::G2S_Host_Simulator.Properties.Settings.Default, "clientSizeDisplayMessageForm", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimizeBox = false;
            this.Name = "DisplayMessageForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "G2S Host Simulator";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DisplayMessageForm_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DisplayMessageForm_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.TLPMain.ResumeLayout(false);
            this.TLPBottom.ResumeLayout(false);
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button PrevButton;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.RadioButton xmlSoapRadioButton;
        private System.Windows.Forms.RadioButton xmlRadioButton;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel TLPMain;
        private System.Windows.Forms.TableLayoutPanel TLPBottom;
        private System.Windows.Forms.Button NextButton;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.TextBox txbFind;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem FileMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem alphabetizeMenuItem;
    }
}