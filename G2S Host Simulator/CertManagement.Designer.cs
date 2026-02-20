namespace G2S_Host_Simulator
{
    partial class CertManagement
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
            this.createRequestButton = new System.Windows.Forms.Button();
            this.sendRequestButton = new System.Windows.Forms.Button();
            this.acceptPKCS7Button = new System.Windows.Forms.Button();
            this.requestText = new System.Windows.Forms.TextBox();
            this.responseText = new System.Windows.Forms.TextBox();
            this.lblRequest = new System.Windows.Forms.Label();
            this.lblResponse = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // createRequestButton
            // 
            this.createRequestButton.AutoSize = true;
            this.createRequestButton.Location = new System.Drawing.Point(12, 31);
            this.createRequestButton.Name = "createRequestButton";
            this.createRequestButton.Size = new System.Drawing.Size(91, 23);
            this.createRequestButton.TabIndex = 0;
            this.createRequestButton.Text = "Create Request";
            this.createRequestButton.UseVisualStyleBackColor = true;
            this.createRequestButton.Click += new System.EventHandler(this.createRequestButton_Click);
            // 
            // sendRequestButton
            // 
            this.sendRequestButton.AutoSize = true;
            this.sendRequestButton.Location = new System.Drawing.Point(109, 31);
            this.sendRequestButton.Name = "sendRequestButton";
            this.sendRequestButton.Size = new System.Drawing.Size(91, 23);
            this.sendRequestButton.TabIndex = 1;
            this.sendRequestButton.Text = "Send Request";
            this.sendRequestButton.UseVisualStyleBackColor = true;
            this.sendRequestButton.Click += new System.EventHandler(this.sendRequestButton_Click);
            // 
            // acceptPKCS7Button
            // 
            this.acceptPKCS7Button.AutoSize = true;
            this.acceptPKCS7Button.Location = new System.Drawing.Point(202, 31);
            this.acceptPKCS7Button.Name = "acceptPKCS7Button";
            this.acceptPKCS7Button.Size = new System.Drawing.Size(91, 23);
            this.acceptPKCS7Button.TabIndex = 2;
            this.acceptPKCS7Button.Text = "Accept PKCS7";
            this.acceptPKCS7Button.UseVisualStyleBackColor = true;
            this.acceptPKCS7Button.Click += new System.EventHandler(this.acceptPKCS7Button_Click);
            // 
            // requestText
            // 
            this.requestText.Location = new System.Drawing.Point(97, 84);
            this.requestText.Name = "requestText";
            this.requestText.Size = new System.Drawing.Size(197, 20);
            this.requestText.TabIndex = 3;
            // 
            // responseText
            // 
            this.responseText.Location = new System.Drawing.Point(97, 110);
            this.responseText.Name = "responseText";
            this.responseText.Size = new System.Drawing.Size(197, 20);
            this.responseText.TabIndex = 4;
            // 
            // lblRequest
            // 
            this.lblRequest.AutoSize = true;
            this.lblRequest.Location = new System.Drawing.Point(12, 87);
            this.lblRequest.Name = "lblRequest";
            this.lblRequest.Size = new System.Drawing.Size(71, 13);
            this.lblRequest.TabIndex = 5;
            this.lblRequest.Text = "Request Text";
            // 
            // lblResponse
            // 
            this.lblResponse.AutoSize = true;
            this.lblResponse.Location = new System.Drawing.Point(12, 113);
            this.lblResponse.Name = "lblResponse";
            this.lblResponse.Size = new System.Drawing.Size(79, 13);
            this.lblResponse.TabIndex = 6;
            this.lblResponse.Text = "Response Text";
            // 
            // CertManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(315, 161);
            this.Controls.Add(this.lblResponse);
            this.Controls.Add(this.lblRequest);
            this.Controls.Add(this.responseText);
            this.Controls.Add(this.requestText);
            this.Controls.Add(this.acceptPKCS7Button);
            this.Controls.Add(this.sendRequestButton);
            this.Controls.Add(this.createRequestButton);
            this.Name = "CertManagement";
            this.Text = "Security Certificate Request";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button createRequestButton;
        private System.Windows.Forms.Button sendRequestButton;
        private System.Windows.Forms.Button acceptPKCS7Button;
        private System.Windows.Forms.TextBox requestText;
        private System.Windows.Forms.TextBox responseText;
        private System.Windows.Forms.Label lblRequest;
        private System.Windows.Forms.Label lblResponse;
    }
}