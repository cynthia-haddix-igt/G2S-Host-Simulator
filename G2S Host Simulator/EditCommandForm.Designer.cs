namespace G2S_Host_Simulator {
    partial class EditCommandForm {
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
            this.Sendbutton = new System.Windows.Forms.Button();
            this.Cancelbutton = new System.Windows.Forms.Button();
            this.CommandRichTextBox = new System.Windows.Forms.RichTextBox();
            this.radioButtonClassCommandSOAP = new System.Windows.Forms.RadioButton();
            this.radioButtonG2SAckSOAP = new System.Windows.Forms.RadioButton();
            this.radioButtonClassCommandXML = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // Sendbutton
            // 
            this.Sendbutton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Sendbutton.Location = new System.Drawing.Point(160, 370);
            this.Sendbutton.Name = "Sendbutton";
            this.Sendbutton.Size = new System.Drawing.Size(75, 23);
            this.Sendbutton.TabIndex = 0;
            this.Sendbutton.Text = "Send";
            this.Sendbutton.UseVisualStyleBackColor = true;
            // 
            // Cancelbutton
            // 
            this.Cancelbutton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Cancelbutton.Location = new System.Drawing.Point(265, 370);
            this.Cancelbutton.Name = "Cancelbutton";
            this.Cancelbutton.Size = new System.Drawing.Size(75, 23);
            this.Cancelbutton.TabIndex = 1;
            this.Cancelbutton.Text = "Cancel";
            this.Cancelbutton.UseVisualStyleBackColor = true;
            // 
            // CommandRichTextBox
            // 
            this.CommandRichTextBox.Location = new System.Drawing.Point(12, 55);
            this.CommandRichTextBox.Name = "CommandRichTextBox";
            this.CommandRichTextBox.Size = new System.Drawing.Size(477, 309);
            this.CommandRichTextBox.TabIndex = 2;
            this.CommandRichTextBox.Text = "";
            // 
            // radioButtonClassCommandSOAP
            // 
            this.radioButtonClassCommandSOAP.AutoSize = true;
            this.radioButtonClassCommandSOAP.Location = new System.Drawing.Point(12, 3);
            this.radioButtonClassCommandSOAP.Name = "radioButtonClassCommandSOAP";
            this.radioButtonClassCommandSOAP.Size = new System.Drawing.Size(156, 17);
            this.radioButtonClassCommandSOAP.TabIndex = 3;
            this.radioButtonClassCommandSOAP.Text = "raw SOAP (class command)";
            this.radioButtonClassCommandSOAP.UseVisualStyleBackColor = true;
            this.radioButtonClassCommandSOAP.Click += new System.EventHandler(this.radioButtonFormat_Click);
            // 
            // radioButtonG2SAckSOAP
            // 
            this.radioButtonG2SAckSOAP.AutoSize = true;
            this.radioButtonG2SAckSOAP.Location = new System.Drawing.Point(12, 26);
            this.radioButtonG2SAckSOAP.Name = "radioButtonG2SAckSOAP";
            this.radioButtonG2SAckSOAP.Size = new System.Drawing.Size(119, 17);
            this.radioButtonG2SAckSOAP.TabIndex = 4;
            this.radioButtonG2SAckSOAP.Text = "raw SOAP (g2sAck)";
            this.radioButtonG2SAckSOAP.UseVisualStyleBackColor = true;
            this.radioButtonG2SAckSOAP.Click += new System.EventHandler(this.radioButtonFormat_Click);
            // 
            // radioButtonClassCommandXML
            // 
            this.radioButtonClassCommandXML.AutoSize = true;
            this.radioButtonClassCommandXML.Location = new System.Drawing.Point(184, 3);
            this.radioButtonClassCommandXML.Name = "radioButtonClassCommandXML";
            this.radioButtonClassCommandXML.Size = new System.Drawing.Size(149, 17);
            this.radioButtonClassCommandXML.TabIndex = 5;
            this.radioButtonClassCommandXML.Text = "raw XML (class command)";
            this.radioButtonClassCommandXML.UseVisualStyleBackColor = true;
            this.radioButtonClassCommandXML.Click += new System.EventHandler(this.radioButtonFormat_Click);
            // 
            // EditCommandForm
            // 
            this.AcceptButton = this.Sendbutton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.Cancelbutton;
            this.ClientSize = new System.Drawing.Size(505, 405);
            this.Controls.Add(this.radioButtonClassCommandXML);
            this.Controls.Add(this.radioButtonG2SAckSOAP);
            this.Controls.Add(this.radioButtonClassCommandSOAP);
            this.Controls.Add(this.CommandRichTextBox);
            this.Controls.Add(this.Cancelbutton);
            this.Controls.Add(this.Sendbutton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditCommandForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "G2S Host Simulator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Sendbutton;
        private System.Windows.Forms.Button Cancelbutton;
        private System.Windows.Forms.RichTextBox CommandRichTextBox;
        private System.Windows.Forms.RadioButton radioButtonClassCommandSOAP;
        private System.Windows.Forms.RadioButton radioButtonG2SAckSOAP;
        private System.Windows.Forms.RadioButton radioButtonClassCommandXML;
    }
}