namespace G2S_Host_Simulator {
    partial class FormInteriorScript {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormInteriorScript));
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.CurrentMessageStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.CurrentMessageStripStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.CurrentCommandStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.CurrentCommandStripStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.deleteButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.insertMessageButton = new System.Windows.Forms.Button();
            this.insertCommandButton = new System.Windows.Forms.Button();
            this.appendCommandButton = new System.Windows.Forms.Button();
            this.appendMessageButton = new System.Windows.Forms.Button();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.FinishButton = new System.Windows.Forms.Button();
            this.Cancel_Button = new System.Windows.Forms.Button();
            this.prevMessageButton = new System.Windows.Forms.Button();
            this.prevCommandButton = new System.Windows.Forms.Button();
            this.nextCommandButton = new System.Windows.Forms.Button();
            this.nextMessageButton = new System.Windows.Forms.Button();
            this.XMLEditor = new XMLEditor.UserControlXMLEditor();
            this.lvDisplayList = new System.Windows.Forms.ListView();
            this.Id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Class = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Message = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.statusStrip.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.CurrentMessageStripStatusLabel,
            this.CurrentMessageStripStatus,
            this.CurrentCommandStripStatusLabel,
            this.CurrentCommandStripStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 916);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(2, 0, 21, 0);
            this.statusStrip.Size = new System.Drawing.Size(780, 32);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 17;
            this.statusStrip.Text = "statusStrip1";
            // 
            // CurrentMessageStripStatusLabel
            // 
            this.CurrentMessageStripStatusLabel.Name = "CurrentMessageStripStatusLabel";
            this.CurrentMessageStripStatusLabel.Size = new System.Drawing.Size(149, 25);
            this.CurrentMessageStripStatusLabel.Text = "Current Message:";
            // 
            // CurrentMessageStripStatus
            // 
            this.CurrentMessageStripStatus.AutoSize = false;
            this.CurrentMessageStripStatus.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.CurrentMessageStripStatus.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.CurrentMessageStripStatus.Name = "CurrentMessageStripStatus";
            this.CurrentMessageStripStatus.Size = new System.Drawing.Size(50, 25);
            this.CurrentMessageStripStatus.Text = "0";
            // 
            // CurrentCommandStripStatusLabel
            // 
            this.CurrentCommandStripStatusLabel.Name = "CurrentCommandStripStatusLabel";
            this.CurrentCommandStripStatusLabel.Size = new System.Drawing.Size(163, 25);
            this.CurrentCommandStripStatusLabel.Text = "Current Command:";
            // 
            // CurrentCommandStripStatus
            // 
            this.CurrentCommandStripStatus.AutoSize = false;
            this.CurrentCommandStripStatus.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.CurrentCommandStripStatus.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.CurrentCommandStripStatus.Name = "CurrentCommandStripStatus";
            this.CurrentCommandStripStatus.Size = new System.Drawing.Size(50, 25);
            this.CurrentCommandStripStatus.Text = "0";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.XMLEditor, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lvDisplayList, 0, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 385F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(780, 916);
            this.tableLayoutPanel1.TabIndex = 18;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 6;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.Controls.Add(this.deleteButton, 5, 0);
            this.tableLayoutPanel2.Controls.Add(this.saveButton, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.insertMessageButton, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.insertCommandButton, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.appendCommandButton, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.appendMessageButton, 4, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(4, 406);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(772, 55);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // deleteButton
            // 
            this.deleteButton.Font = new System.Drawing.Font("Forte", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.deleteButton.Location = new System.Drawing.Point(581, 5);
            this.deleteButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(128, 45);
            this.deleteButton.TabIndex = 17;
            this.deleteButton.Text = "x";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // saveButton
            // 
            this.saveButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.saveButton.Font = new System.Drawing.Font("Forte", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saveButton.Image = ((System.Drawing.Image)(resources.GetObject("saveButton.Image")));
            this.saveButton.Location = new System.Drawing.Point(60, 5);
            this.saveButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(129, 45);
            this.saveButton.TabIndex = 16;
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // insertMessageButton
            // 
            this.insertMessageButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.insertMessageButton.Font = new System.Drawing.Font("Forte", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.insertMessageButton.Location = new System.Drawing.Point(203, 5);
            this.insertMessageButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.insertMessageButton.Name = "insertMessageButton";
            this.insertMessageButton.Size = new System.Drawing.Size(75, 45);
            this.insertMessageButton.TabIndex = 7;
            this.insertMessageButton.Text = "+ <<";
            this.insertMessageButton.UseVisualStyleBackColor = true;
            this.insertMessageButton.Click += new System.EventHandler(this.insertMessageButton_Click);
            // 
            // insertCommandButton
            // 
            this.insertCommandButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.insertCommandButton.Font = new System.Drawing.Font("Forte", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.insertCommandButton.Location = new System.Drawing.Point(299, 5);
            this.insertCommandButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.insertCommandButton.Name = "insertCommandButton";
            this.insertCommandButton.Size = new System.Drawing.Size(75, 45);
            this.insertCommandButton.TabIndex = 8;
            this.insertCommandButton.Text = "+ <";
            this.insertCommandButton.UseVisualStyleBackColor = true;
            this.insertCommandButton.Click += new System.EventHandler(this.insertCommandButton_Click);
            // 
            // appendCommandButton
            // 
            this.appendCommandButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.appendCommandButton.Font = new System.Drawing.Font("Forte", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.appendCommandButton.Location = new System.Drawing.Point(395, 5);
            this.appendCommandButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.appendCommandButton.Name = "appendCommandButton";
            this.appendCommandButton.Size = new System.Drawing.Size(75, 45);
            this.appendCommandButton.TabIndex = 9;
            this.appendCommandButton.Text = "> +";
            this.appendCommandButton.UseVisualStyleBackColor = true;
            this.appendCommandButton.Click += new System.EventHandler(this.appendCommandButton_Click);
            // 
            // appendMessageButton
            // 
            this.appendMessageButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.appendMessageButton.Font = new System.Drawing.Font("Forte", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.appendMessageButton.Location = new System.Drawing.Point(491, 5);
            this.appendMessageButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.appendMessageButton.Name = "appendMessageButton";
            this.appendMessageButton.Size = new System.Drawing.Size(75, 45);
            this.appendMessageButton.TabIndex = 10;
            this.appendMessageButton.Text = ">> +";
            this.appendMessageButton.UseVisualStyleBackColor = true;
            this.appendMessageButton.Click += new System.EventHandler(this.appendMessageButton_Click);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 6;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.Controls.Add(this.FinishButton, 5, 0);
            this.tableLayoutPanel3.Controls.Add(this.Cancel_Button, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.prevMessageButton, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.prevCommandButton, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.nextCommandButton, 3, 0);
            this.tableLayoutPanel3.Controls.Add(this.nextMessageButton, 4, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(4, 471);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(772, 55);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // FinishButton
            // 
            this.FinishButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.FinishButton.Location = new System.Drawing.Point(581, 5);
            this.FinishButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.FinishButton.Name = "FinishButton";
            this.FinishButton.Size = new System.Drawing.Size(129, 45);
            this.FinishButton.TabIndex = 18;
            this.FinishButton.Text = "Finish";
            this.FinishButton.UseVisualStyleBackColor = true;
            this.FinishButton.Click += new System.EventHandler(this.FinishButton_Click);
            // 
            // Cancel_Button
            // 
            this.Cancel_Button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Cancel_Button.Location = new System.Drawing.Point(61, 5);
            this.Cancel_Button.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Cancel_Button.Name = "Cancel_Button";
            this.Cancel_Button.Size = new System.Drawing.Size(128, 45);
            this.Cancel_Button.TabIndex = 19;
            this.Cancel_Button.Text = "Cancel";
            this.Cancel_Button.UseVisualStyleBackColor = true;
            // 
            // prevMessageButton
            // 
            this.prevMessageButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.prevMessageButton.Font = new System.Drawing.Font("Forte", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.prevMessageButton.Location = new System.Drawing.Point(203, 5);
            this.prevMessageButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.prevMessageButton.Name = "prevMessageButton";
            this.prevMessageButton.Size = new System.Drawing.Size(75, 45);
            this.prevMessageButton.TabIndex = 19;
            this.prevMessageButton.Text = "<<";
            this.prevMessageButton.UseVisualStyleBackColor = true;
            this.prevMessageButton.Click += new System.EventHandler(this.prevMessageButton_Click);
            // 
            // prevCommandButton
            // 
            this.prevCommandButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.prevCommandButton.Font = new System.Drawing.Font("Forte", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.prevCommandButton.Location = new System.Drawing.Point(299, 5);
            this.prevCommandButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.prevCommandButton.Name = "prevCommandButton";
            this.prevCommandButton.Size = new System.Drawing.Size(75, 45);
            this.prevCommandButton.TabIndex = 20;
            this.prevCommandButton.Text = "<";
            this.prevCommandButton.UseVisualStyleBackColor = true;
            this.prevCommandButton.Click += new System.EventHandler(this.prevCommandButton_Click);
            // 
            // nextCommandButton
            // 
            this.nextCommandButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.nextCommandButton.Font = new System.Drawing.Font("Forte", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nextCommandButton.Location = new System.Drawing.Point(395, 5);
            this.nextCommandButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.nextCommandButton.Name = "nextCommandButton";
            this.nextCommandButton.Size = new System.Drawing.Size(75, 45);
            this.nextCommandButton.TabIndex = 21;
            this.nextCommandButton.Text = ">";
            this.nextCommandButton.UseVisualStyleBackColor = true;
            this.nextCommandButton.Click += new System.EventHandler(this.nextCommandButton_Click);
            // 
            // nextMessageButton
            // 
            this.nextMessageButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.nextMessageButton.Font = new System.Drawing.Font("Forte", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nextMessageButton.Location = new System.Drawing.Point(491, 5);
            this.nextMessageButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.nextMessageButton.Name = "nextMessageButton";
            this.nextMessageButton.Size = new System.Drawing.Size(75, 45);
            this.nextMessageButton.TabIndex = 22;
            this.nextMessageButton.Text = ">>";
            this.nextMessageButton.UseVisualStyleBackColor = true;
            this.nextMessageButton.Click += new System.EventHandler(this.nextMessageButton_Click);
            // 
            // XMLEditor
            // 
            this.XMLEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.XMLEditor.Location = new System.Drawing.Point(6, 8);
            this.XMLEditor.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.XMLEditor.Name = "XMLEditor";
            this.XMLEditor.Size = new System.Drawing.Size(768, 385);
            this.XMLEditor.TabIndex = 2;
            this.XMLEditor.Load += new System.EventHandler(this.XMLEditor_Load);
            // 
            // lvDisplayList
            // 
            this.lvDisplayList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Id,
            this.Class,
            this.Message});
            this.lvDisplayList.HideSelection = false;
            this.lvDisplayList.Location = new System.Drawing.Point(4, 536);
            this.lvDisplayList.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lvDisplayList.MultiSelect = false;
            this.lvDisplayList.Name = "lvDisplayList";
            this.lvDisplayList.Size = new System.Drawing.Size(769, 373);
            this.lvDisplayList.TabIndex = 3;
            this.lvDisplayList.UseCompatibleStateImageBehavior = false;
            // 
            // Id
            // 
            this.Id.DisplayIndex = 2;
            // 
            // Class
            // 
            this.Class.DisplayIndex = 0;
            this.Class.Width = 100;
            // 
            // Message
            // 
            this.Message.DisplayIndex = 1;
            this.Message.Width = 200;
            // 
            // FormInteriorScript
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 948);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.statusStrip);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormInteriorScript";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Script";
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel CurrentMessageStripStatusLabel;
        private System.Windows.Forms.ToolStripStatusLabel CurrentMessageStripStatus;
        private System.Windows.Forms.ToolStripStatusLabel CurrentCommandStripStatusLabel;
        private System.Windows.Forms.ToolStripStatusLabel CurrentCommandStripStatus;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button insertMessageButton;
        private System.Windows.Forms.Button insertCommandButton;
        private System.Windows.Forms.Button appendCommandButton;
        private System.Windows.Forms.Button appendMessageButton;
        private System.Windows.Forms.Button prevMessageButton;
        private System.Windows.Forms.Button prevCommandButton;
        private System.Windows.Forms.Button nextCommandButton;
        private System.Windows.Forms.Button nextMessageButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button FinishButton;
        private System.Windows.Forms.Button Cancel_Button;
        private XMLEditor.UserControlXMLEditor XMLEditor;
        private System.Windows.Forms.ListView lvDisplayList;
        private System.Windows.Forms.ColumnHeader Class;
        private System.Windows.Forms.ColumnHeader Message;
        private System.Windows.Forms.ColumnHeader Id;
    }
}