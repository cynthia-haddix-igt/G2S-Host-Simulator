namespace XMLEditor {
    partial class UserControlXMLEditor {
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserControlXMLEditor));
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("[Select Command]");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("[Select Class]", new System.Windows.Forms.TreeNode[] {
            treeNode1});
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.toolStripButtonSave = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonEdit = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonInclude = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonExclude = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonAdd = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonRemove = new System.Windows.Forms.ToolStripButton();
            this.comboBox = new System.Windows.Forms.ComboBox();
            this.G2SDateTime = new G2SDateTimePicker.UserControlG2SDateTimePicker();
            this.textBox = new XMLEditor.mytextbox();
            this.treeView = new XMLEditor.mytreeview();
            this.toolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip
            // 
            this.toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButtonSave,
            this.toolStripButtonEdit,
            this.toolStripButtonInclude,
            this.toolStripButtonExclude,
            this.toolStripButtonAdd,
            this.toolStripButtonRemove});
            this.toolStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(581, 27);
            this.toolStrip.TabIndex = 0;
            // 
            // toolStripButtonSave
            // 
            this.toolStripButtonSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonSave.Enabled = false;
            this.toolStripButtonSave.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonSave.Image")));
            this.toolStripButtonSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonSave.Name = "toolStripButtonSave";
            this.toolStripButtonSave.Size = new System.Drawing.Size(29, 24);
            this.toolStripButtonSave.Text = "Save as User Default Values";
            this.toolStripButtonSave.Click += new System.EventHandler(this.toolStripButtonSave_Click);
            // 
            // toolStripButtonEdit
            // 
            this.toolStripButtonEdit.CheckOnClick = true;
            this.toolStripButtonEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonEdit.Enabled = false;
            this.toolStripButtonEdit.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonEdit.Image")));
            this.toolStripButtonEdit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonEdit.Name = "toolStripButtonEdit";
            this.toolStripButtonEdit.Size = new System.Drawing.Size(29, 24);
            this.toolStripButtonEdit.Text = "Edit XML Node";
            this.toolStripButtonEdit.ToolTipText = "Edit XML Node (Alt + E)";
            this.toolStripButtonEdit.Click += new System.EventHandler(this.toolStripButtonEdit_Click);
            // 
            // toolStripButtonInclude
            // 
            this.toolStripButtonInclude.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonInclude.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonInclude.Image")));
            this.toolStripButtonInclude.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonInclude.Name = "toolStripButtonInclude";
            this.toolStripButtonInclude.Size = new System.Drawing.Size(29, 24);
            this.toolStripButtonInclude.Text = "Include XML Node";
            this.toolStripButtonInclude.ToolTipText = "Include XML Node (Insert)";
            this.toolStripButtonInclude.Click += new System.EventHandler(this.toolStripButtonInclude_Click);
            // 
            // toolStripButtonExclude
            // 
            this.toolStripButtonExclude.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonExclude.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonExclude.Image")));
            this.toolStripButtonExclude.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonExclude.Name = "toolStripButtonExclude";
            this.toolStripButtonExclude.Size = new System.Drawing.Size(29, 24);
            this.toolStripButtonExclude.Text = "Exclude XML Node";
            this.toolStripButtonExclude.ToolTipText = "Exclude XML Node (Delete)";
            this.toolStripButtonExclude.Click += new System.EventHandler(this.toolStripButtonExclude_Click);
            // 
            // toolStripButtonAdd
            // 
            this.toolStripButtonAdd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonAdd.Enabled = false;
            this.toolStripButtonAdd.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonAdd.Image")));
            this.toolStripButtonAdd.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonAdd.Name = "toolStripButtonAdd";
            this.toolStripButtonAdd.Size = new System.Drawing.Size(29, 24);
            this.toolStripButtonAdd.Text = "Clone XML Node";
            this.toolStripButtonAdd.ToolTipText = "Clone XML Node (Alt + +)";
            this.toolStripButtonAdd.Click += new System.EventHandler(this.toolStripButtonAdd_Click);
            // 
            // toolStripButtonRemove
            // 
            this.toolStripButtonRemove.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonRemove.Enabled = false;
            this.toolStripButtonRemove.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonRemove.Image")));
            this.toolStripButtonRemove.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonRemove.Name = "toolStripButtonRemove";
            this.toolStripButtonRemove.Size = new System.Drawing.Size(29, 24);
            this.toolStripButtonRemove.Text = "Delete XML Node";
            this.toolStripButtonRemove.ToolTipText = "Delete XML Node (Alt + -)";
            this.toolStripButtonRemove.Click += new System.EventHandler(this.toolStripButtonRemove_Click);
            // 
            // comboBox
            // 
            this.comboBox.Enabled = false;
            this.comboBox.FormattingEnabled = true;
            this.comboBox.Location = new System.Drawing.Point(341, 140);
            this.comboBox.Margin = new System.Windows.Forms.Padding(4);
            this.comboBox.Name = "comboBox";
            this.comboBox.Size = new System.Drawing.Size(160, 24);
            this.comboBox.Sorted = true;
            this.comboBox.TabIndex = 2;
            this.comboBox.Visible = false;
            this.comboBox.DropDownClosed += new System.EventHandler(this.comboBox_DropDownClosed);
            this.comboBox.VisibleChanged += new System.EventHandler(this.comboBox_VisibleChanged);
            // 
            // G2SDateTime
            // 
            this.G2SDateTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.G2SDateTime.Enabled = false;
            this.G2SDateTime.G2SDateTime = "2008-04-03T10:28:29.871-13:00";
            this.G2SDateTime.Location = new System.Drawing.Point(59, 140);
            this.G2SDateTime.Margin = new System.Windows.Forms.Padding(5);
            this.G2SDateTime.Name = "G2SDateTime";
            this.G2SDateTime.Size = new System.Drawing.Size(274, 131);
            this.G2SDateTime.TabIndex = 4;
            this.G2SDateTime.Visible = false;
            this.G2SDateTime.VisibleChanged += new System.EventHandler(this.G2SDateTime_VisibleChanged);
            // 
            // textBox
            // 
            this.textBox.Enabled = false;
            this.textBox.Location = new System.Drawing.Point(341, 224);
            this.textBox.Margin = new System.Windows.Forms.Padding(4);
            this.textBox.MaximumSize = new System.Drawing.Size(300, 22);
            this.textBox.Name = "textBox";
            this.textBox.Size = new System.Drawing.Size(160, 22);
            this.textBox.TabIndex = 3;
            this.textBox.Visible = false;
            this.textBox.VisibleChanged += new System.EventHandler(this.textBox_VisibleChanged);
            this.textBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.textBox_KeyUp);
            this.textBox.Leave += new System.EventHandler(this.textBox_Leave);
            // 
            // treeView
            // 
            this.treeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView.HideSelection = false;
            this.treeView.Location = new System.Drawing.Point(0, 27);
            this.treeView.Margin = new System.Windows.Forms.Padding(4, 4, 20, 4);
            this.treeView.Name = "treeView";
            treeNode1.Name = "NodeCommand";
            treeNode1.Text = "[Select Command]";
            treeNode2.Name = "NodeClass";
            treeNode2.Text = "[Select Class]";
            this.treeView.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode2});
            this.treeView.Size = new System.Drawing.Size(581, 355);
            this.treeView.TabIndex = 1;
            this.treeView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView_AfterSelect);
            this.treeView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.treeView_KeyUp);
            this.treeView.MouseClick += new System.Windows.Forms.MouseEventHandler(this.treeView_MouseClick);
            // 
            // UserControlXMLEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.comboBox);
            this.Controls.Add(this.textBox);
            this.Controls.Add(this.G2SDateTime);
            this.Controls.Add(this.treeView);
            this.Controls.Add(this.toolStrip);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UserControlXMLEditor";
            this.Size = new System.Drawing.Size(581, 382);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.UserControlXMLEditor_MouseClick);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ComboBox comboBox;
        private System.Windows.Forms.ToolStripButton toolStripButtonEdit;
        private System.Windows.Forms.ToolStripButton toolStripButtonInclude;
        private System.Windows.Forms.ToolStripButton toolStripButtonExclude;
        private System.Windows.Forms.ToolStripButton toolStripButtonAdd;
        private System.Windows.Forms.ToolStripButton toolStripButtonRemove;
        private mytextbox textBox;
        private mytreeview treeView;
        private G2SDateTimePicker.UserControlG2SDateTimePicker G2SDateTime;
        private System.Windows.Forms.ToolStripButton toolStripButtonSave;
    }
}
