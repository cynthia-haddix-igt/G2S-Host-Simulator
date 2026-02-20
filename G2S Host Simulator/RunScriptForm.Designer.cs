namespace G2S_Host_Simulator {
    partial class RunScriptForm {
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
            this.FileNameButton = new System.Windows.Forms.Button();
            this.FileNameTextBox = new System.Windows.Forms.TextBox();
            this.FileNameLabel = new System.Windows.Forms.Label();
            this.Cancel_Button = new System.Windows.Forms.Button();
            this.OkButton = new System.Windows.Forms.Button();
            this.ModeLabel = new System.Windows.Forms.Label();
            this.ModeCmb = new System.Windows.Forms.ComboBox();
            this.checkBoxGenerateReport = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // FileNameButton
            // 
            this.FileNameButton.AutoSize = true;
            this.FileNameButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.FileNameButton.Location = new System.Drawing.Point(388, 4);
            this.FileNameButton.Name = "FileNameButton";
            this.FileNameButton.Size = new System.Drawing.Size(26, 23);
            this.FileNameButton.TabIndex = 1;
            this.FileNameButton.Text = "...";
            this.FileNameButton.UseVisualStyleBackColor = true;
            this.FileNameButton.Click += new System.EventHandler(this.FileNameButton_Click);
            // 
            // FileNameTextBox
            // 
            this.FileNameTextBox.Location = new System.Drawing.Point(108, 6);
            this.FileNameTextBox.Name = "FileNameTextBox";
            this.FileNameTextBox.Size = new System.Drawing.Size(274, 20);
            this.FileNameTextBox.TabIndex = 0;
            this.FileNameTextBox.TextChanged += new System.EventHandler(this.FileNameTextBox_TextChanged);
            // 
            // FileNameLabel
            // 
            this.FileNameLabel.AutoSize = true;
            this.FileNameLabel.Location = new System.Drawing.Point(12, 9);
            this.FileNameLabel.Name = "FileNameLabel";
            this.FileNameLabel.Size = new System.Drawing.Size(52, 13);
            this.FileNameLabel.TabIndex = 6;
            this.FileNameLabel.Text = "File name";
            // 
            // Cancel_Button
            // 
            this.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Cancel_Button.Location = new System.Drawing.Point(217, 70);
            this.Cancel_Button.Name = "Cancel_Button";
            this.Cancel_Button.Size = new System.Drawing.Size(75, 23);
            this.Cancel_Button.TabIndex = 5;
            this.Cancel_Button.Text = "Cancel";
            this.Cancel_Button.UseVisualStyleBackColor = true;
            // 
            // OkButton
            // 
            this.OkButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.OkButton.Enabled = false;
            this.OkButton.Location = new System.Drawing.Point(123, 70);
            this.OkButton.Name = "OkButton";
            this.OkButton.Size = new System.Drawing.Size(75, 23);
            this.OkButton.TabIndex = 4;
            this.OkButton.Text = "OK";
            this.OkButton.UseVisualStyleBackColor = true;
            // 
            // ModeLabel
            // 
            this.ModeLabel.AutoSize = true;
            this.ModeLabel.Location = new System.Drawing.Point(12, 36);
            this.ModeLabel.Name = "ModeLabel";
            this.ModeLabel.Size = new System.Drawing.Size(64, 13);
            this.ModeLabel.TabIndex = 7;
            this.ModeLabel.Text = "Script Mode";
            // 
            // ModeCmb
            // 
            this.ModeCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ModeCmb.FormattingEnabled = true;
            this.ModeCmb.Items.AddRange(new object[] {
            "Run once",
            "Loop"});
            this.ModeCmb.Location = new System.Drawing.Point(108, 33);
            this.ModeCmb.Name = "ModeCmb";
            this.ModeCmb.Size = new System.Drawing.Size(195, 21);
            this.ModeCmb.TabIndex = 2;
            this.ModeCmb.SelectedIndexChanged += new System.EventHandler(this.ModeCmb_SelectedIndexChanged);
            // 
            // checkBoxGenerateReport
            // 
            this.checkBoxGenerateReport.AutoSize = true;
            this.checkBoxGenerateReport.Location = new System.Drawing.Point(309, 37);
            this.checkBoxGenerateReport.Name = "checkBoxGenerateReport";
            this.checkBoxGenerateReport.Size = new System.Drawing.Size(105, 17);
            this.checkBoxGenerateReport.TabIndex = 3;
            this.checkBoxGenerateReport.Text = "Generate Report";
            this.checkBoxGenerateReport.UseVisualStyleBackColor = true;
            // 
            // RunScriptForm
            // 
            this.AcceptButton = this.OkButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.Cancel_Button;
            this.ClientSize = new System.Drawing.Size(417, 105);
            this.Controls.Add(this.checkBoxGenerateReport);
            this.Controls.Add(this.ModeCmb);
            this.Controls.Add(this.ModeLabel);
            this.Controls.Add(this.Cancel_Button);
            this.Controls.Add(this.OkButton);
            this.Controls.Add(this.FileNameButton);
            this.Controls.Add(this.FileNameTextBox);
            this.Controls.Add(this.FileNameLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RunScriptForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Run Script";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button FileNameButton;
        private System.Windows.Forms.TextBox FileNameTextBox;
        private System.Windows.Forms.Label FileNameLabel;
        private System.Windows.Forms.Button Cancel_Button;
        private System.Windows.Forms.Button OkButton;
        private System.Windows.Forms.Label ModeLabel;
        private System.Windows.Forms.ComboBox ModeCmb;
        private System.Windows.Forms.CheckBox checkBoxGenerateReport;
    }
}