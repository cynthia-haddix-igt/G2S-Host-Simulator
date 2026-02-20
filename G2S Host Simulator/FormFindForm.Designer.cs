namespace G2S_Host_Simulator
{
    partial class FormFindForm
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
            this.findNextButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.findPreviousButton = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.findComboBox = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // findNextButton
            // 
            this.findNextButton.Location = new System.Drawing.Point(187, 49);
            this.findNextButton.Name = "findNextButton";
            this.findNextButton.Size = new System.Drawing.Size(79, 24);
            this.findNextButton.TabIndex = 1;
            this.findNextButton.Text = "Next";
            this.findNextButton.UseVisualStyleBackColor = true;
            this.findNextButton.Click += new System.EventHandler(this.findNextButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Find:";
            // 
            // findPreviousButton
            // 
            this.findPreviousButton.Location = new System.Drawing.Point(83, 49);
            this.findPreviousButton.Name = "findPreviousButton";
            this.findPreviousButton.Size = new System.Drawing.Size(79, 24);
            this.findPreviousButton.TabIndex = 6;
            this.findPreviousButton.Text = "Previous";
            this.findPreviousButton.UseVisualStyleBackColor = true;
            this.findPreviousButton.Click += new System.EventHandler(this.findPreviousButton_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "label2";
            // 
            // findComboBox
            // 
            this.findComboBox.FormattingEnabled = true;
            this.findComboBox.Location = new System.Drawing.Point(65, 15);
            this.findComboBox.Name = "findComboBox";
            this.findComboBox.Size = new System.Drawing.Size(241, 21);
            this.findComboBox.TabIndex = 8;
            // 
            // FormFindForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(331, 85);
            this.Controls.Add(this.findComboBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.findPreviousButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.findNextButton);
            this.Name = "FormFindForm";
            this.Text = "Find in...";
            this.Activated += new System.EventHandler(this.FormFindForm_Activated);
            this.Load += new System.EventHandler(this.FormFindForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button findNextButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button findPreviousButton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox findComboBox;
    }
}