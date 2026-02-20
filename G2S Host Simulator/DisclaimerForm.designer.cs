namespace G2S_Host_Simulator {
    partial class DisclaimerForm {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DisclaimerForm));
            this.DisclaimerRichTextBox = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblCopyright = new System.Windows.Forms.Label();
            this.AgreeButton = new System.Windows.Forms.Button();
            this.DontAgreeButton = new System.Windows.Forms.Button();
            this.OkButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // DisclaimerRichTextBox
            // 
            this.DisclaimerRichTextBox.BackColor = System.Drawing.SystemColors.Control;
            this.DisclaimerRichTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DisclaimerRichTextBox.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.DisclaimerRichTextBox.Location = new System.Drawing.Point(12, 81);
            this.DisclaimerRichTextBox.Name = "DisclaimerRichTextBox";
            this.DisclaimerRichTextBox.Size = new System.Drawing.Size(372, 121);
            this.DisclaimerRichTextBox.TabIndex = 0;
            this.DisclaimerRichTextBox.TabStop = false;
            this.DisclaimerRichTextBox.Text = resources.GetString("DisclaimerRichTextBox.Text");
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(149, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "G2S Host Simulator";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(159, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Version 1.0.1.3";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(103, 205);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(190, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Currently maintained by Cynthia Haddix";
            // 
            // lblCopyright
            // 
            this.lblCopyright.AutoSize = true;
            this.lblCopyright.Location = new System.Drawing.Point(65, 55);
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.Size = new System.Drawing.Size(258, 13);
            this.lblCopyright.TabIndex = 4;
            this.lblCopyright.Text = "Copyright © 2007-{0} International Game Technology";
            this.lblCopyright.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AgreeButton
            // 
            this.AgreeButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.AgreeButton.Location = new System.Drawing.Point(99, 229);
            this.AgreeButton.Name = "AgreeButton";
            this.AgreeButton.Size = new System.Drawing.Size(79, 23);
            this.AgreeButton.TabIndex = 1;
            this.AgreeButton.Text = "I Agree";
            this.AgreeButton.UseVisualStyleBackColor = true;
            this.AgreeButton.Visible = false;
            // 
            // DontAgreeButton
            // 
            this.DontAgreeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.DontAgreeButton.Location = new System.Drawing.Point(218, 229);
            this.DontAgreeButton.Name = "DontAgreeButton";
            this.DontAgreeButton.Size = new System.Drawing.Size(79, 23);
            this.DontAgreeButton.TabIndex = 2;
            this.DontAgreeButton.Text = "I Don\'t Agree";
            this.DontAgreeButton.UseVisualStyleBackColor = true;
            this.DontAgreeButton.Visible = false;
            // 
            // OkButton
            // 
            this.OkButton.Location = new System.Drawing.Point(161, 229);
            this.OkButton.Name = "OkButton";
            this.OkButton.Size = new System.Drawing.Size(75, 23);
            this.OkButton.TabIndex = 5;
            this.OkButton.Text = "OK";
            this.OkButton.UseVisualStyleBackColor = true;
            this.OkButton.Visible = false;
            // 
            // DisclaimerForm
            // 
            this.AcceptButton = this.AgreeButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.DontAgreeButton;
            this.ClientSize = new System.Drawing.Size(396, 259);
            this.Controls.Add(this.OkButton);
            this.Controls.Add(this.DontAgreeButton);
            this.Controls.Add(this.AgreeButton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DisclaimerRichTextBox);
            this.Controls.Add(this.lblCopyright);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DisclaimerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "G2S Host Simulator";
            this.Load += new System.EventHandler(this.DisclaimerForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox DisclaimerRichTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblCopyright;
        public System.Windows.Forms.Button AgreeButton;
        public System.Windows.Forms.Button DontAgreeButton;
        public System.Windows.Forms.Button OkButton;
    }
}