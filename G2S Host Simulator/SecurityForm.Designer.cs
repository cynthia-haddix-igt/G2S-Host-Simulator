namespace G2S_Host_Simulator
{
    partial class SecurityForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SecurityForm));
            this.UsingSSLCheckBox = new System.Windows.Forms.CheckBox();
            this.ApplyButton = new System.Windows.Forms.Button();
            this.CloseButton = new System.Windows.Forms.Button();
            this.ServerTCPPortTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ScepBackgroundWorker = new System.ComponentModel.BackgroundWorker();
            this.KeySizeLabel = new System.Windows.Forms.Label();
            this.ChallengeLabel = new System.Windows.Forms.Label();
            this.SignatureAlgorithmLabel = new System.Windows.Forms.Label();
            this.KeySizeComboBox = new System.Windows.Forms.ComboBox();
            this.SCEPServerLocationTextBox = new System.Windows.Forms.TextBox();
            this.EnrollScepButton = new System.Windows.Forms.Button();
            this.ChallengeTextBox = new System.Windows.Forms.TextBox();
            this.SignatureAlgorithmComboBox = new System.Windows.Forms.ComboBox();
            this.ScepServerLocationLabel = new System.Windows.Forms.Label();
            this.ProgressBar = new System.Windows.Forms.ProgressBar();
            this.CertificateRequestGroupBox = new System.Windows.Forms.GroupBox();
            this.DeleteCertificateButton = new System.Windows.Forms.Button();
            this.ViewCertificateButton = new System.Windows.Forms.Button();
            this.ProgressLabel = new System.Windows.Forms.Label();
            this.SaveCertDialog = new System.Windows.Forms.SaveFileDialog();
            this.ApplyBackgroundWorker = new System.ComponentModel.BackgroundWorker();
            this.label1 = new System.Windows.Forms.Label();
            this.CertificateRequestGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // UsingSSLCheckBox
            // 
            this.UsingSSLCheckBox.AutoSize = true;
            this.UsingSSLCheckBox.Checked = true;
            this.UsingSSLCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.UsingSSLCheckBox.Location = new System.Drawing.Point(24, 21);
            this.UsingSSLCheckBox.Name = "UsingSSLCheckBox";
            this.UsingSSLCheckBox.Size = new System.Drawing.Size(123, 17);
            this.UsingSSLCheckBox.TabIndex = 0;
            this.UsingSSLCheckBox.Text = "Enable SSL Security";
            this.UsingSSLCheckBox.UseVisualStyleBackColor = true;
            this.UsingSSLCheckBox.CheckedChanged += new System.EventHandler(this.SettingChanged);
            // 
            // ApplyButton
            // 
            this.ApplyButton.Enabled = false;
            this.ApplyButton.Location = new System.Drawing.Point(24, 319);
            this.ApplyButton.Name = "ApplyButton";
            this.ApplyButton.Size = new System.Drawing.Size(75, 23);
            this.ApplyButton.TabIndex = 4;
            this.ApplyButton.Text = "Apply";
            this.ApplyButton.UseVisualStyleBackColor = true;
            this.ApplyButton.Click += new System.EventHandler(this.ApplyButton_Click);
            // 
            // CloseButton
            // 
            this.CloseButton.Location = new System.Drawing.Point(105, 319);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(75, 23);
            this.CloseButton.TabIndex = 5;
            this.CloseButton.Text = "Close";
            this.CloseButton.UseVisualStyleBackColor = true;
            this.CloseButton.Click += new System.EventHandler(this.FormClose);
            // 
            // ServerTCPPortTextBox
            // 
            this.ServerTCPPortTextBox.Location = new System.Drawing.Point(284, 19);
            this.ServerTCPPortTextBox.Name = "ServerTCPPortTextBox";
            this.ServerTCPPortTextBox.Size = new System.Drawing.Size(72, 20);
            this.ServerTCPPortTextBox.TabIndex = 1;
            this.ServerTCPPortTextBox.TextChanged += new System.EventHandler(this.SettingChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(194, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Server TCP Port";
            // 
            // ScepBackgroundWorker
            // 
            this.ScepBackgroundWorker.WorkerReportsProgress = true;
            this.ScepBackgroundWorker.WorkerSupportsCancellation = true;
            this.ScepBackgroundWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.ScepBackgroundWorker_DoWork);
            this.ScepBackgroundWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.ScepBackgroundWorker_ProgressChanged);
            this.ScepBackgroundWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.ScepBackgroundWorker_RunWorkerCompleted);
            // 
            // KeySizeLabel
            // 
            this.KeySizeLabel.AutoSize = true;
            this.KeySizeLabel.Location = new System.Drawing.Point(6, 78);
            this.KeySizeLabel.Name = "KeySizeLabel";
            this.KeySizeLabel.Size = new System.Drawing.Size(48, 13);
            this.KeySizeLabel.TabIndex = 5;
            this.KeySizeLabel.Text = "Key Size";
            // 
            // ChallengeLabel
            // 
            this.ChallengeLabel.AutoSize = true;
            this.ChallengeLabel.Location = new System.Drawing.Point(6, 105);
            this.ChallengeLabel.Name = "ChallengeLabel";
            this.ChallengeLabel.Size = new System.Drawing.Size(103, 13);
            this.ChallengeLabel.TabIndex = 5;
            this.ChallengeLabel.Text = "Challenge Password";
            // 
            // SignatureAlgorithmLabel
            // 
            this.SignatureAlgorithmLabel.AutoSize = true;
            this.SignatureAlgorithmLabel.Location = new System.Drawing.Point(6, 51);
            this.SignatureAlgorithmLabel.Name = "SignatureAlgorithmLabel";
            this.SignatureAlgorithmLabel.Size = new System.Drawing.Size(98, 13);
            this.SignatureAlgorithmLabel.TabIndex = 5;
            this.SignatureAlgorithmLabel.Text = "Signature Algorithm";
            // 
            // KeySizeComboBox
            // 
            this.KeySizeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.KeySizeComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.KeySizeComboBox.FormattingEnabled = true;
            this.KeySizeComboBox.Location = new System.Drawing.Point(130, 75);
            this.KeySizeComboBox.Name = "KeySizeComboBox";
            this.KeySizeComboBox.Size = new System.Drawing.Size(202, 21);
            this.KeySizeComboBox.TabIndex = 2;
            // 
            // SCEPServerLocationTextBox
            // 
            this.SCEPServerLocationTextBox.Location = new System.Drawing.Point(130, 22);
            this.SCEPServerLocationTextBox.Name = "SCEPServerLocationTextBox";
            this.SCEPServerLocationTextBox.Size = new System.Drawing.Size(202, 20);
            this.SCEPServerLocationTextBox.TabIndex = 0;
            // 
            // EnrollScepButton
            // 
            this.EnrollScepButton.Location = new System.Drawing.Point(226, 133);
            this.EnrollScepButton.Name = "EnrollScepButton";
            this.EnrollScepButton.Size = new System.Drawing.Size(106, 23);
            this.EnrollScepButton.TabIndex = 7;
            this.EnrollScepButton.Text = "Request Certificate";
            this.EnrollScepButton.UseVisualStyleBackColor = true;
            this.EnrollScepButton.Click += new System.EventHandler(this.Request_Certificate_Click);
            // 
            // ChallengeTextBox
            // 
            this.ChallengeTextBox.Location = new System.Drawing.Point(130, 102);
            this.ChallengeTextBox.Name = "ChallengeTextBox";
            this.ChallengeTextBox.Size = new System.Drawing.Size(202, 20);
            this.ChallengeTextBox.TabIndex = 3;
            // 
            // SignatureAlgorithmComboBox
            // 
            this.SignatureAlgorithmComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SignatureAlgorithmComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.SignatureAlgorithmComboBox.FormattingEnabled = true;
            this.SignatureAlgorithmComboBox.Location = new System.Drawing.Point(130, 48);
            this.SignatureAlgorithmComboBox.Name = "SignatureAlgorithmComboBox";
            this.SignatureAlgorithmComboBox.Size = new System.Drawing.Size(202, 21);
            this.SignatureAlgorithmComboBox.TabIndex = 1;
            // 
            // ScepServerLocationLabel
            // 
            this.ScepServerLocationLabel.AutoSize = true;
            this.ScepServerLocationLabel.Location = new System.Drawing.Point(6, 25);
            this.ScepServerLocationLabel.Name = "ScepServerLocationLabel";
            this.ScepServerLocationLabel.Size = new System.Drawing.Size(73, 13);
            this.ScepServerLocationLabel.TabIndex = 5;
            this.ScepServerLocationLabel.Text = "SCEP Server*";
            // 
            // ProgressBar
            // 
            this.ProgressBar.Location = new System.Drawing.Point(24, 270);
            this.ProgressBar.Name = "ProgressBar";
            this.ProgressBar.Size = new System.Drawing.Size(341, 23);
            this.ProgressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.ProgressBar.TabIndex = 8;
            // 
            // CertificateRequestGroupBox
            // 
            this.CertificateRequestGroupBox.Controls.Add(this.DeleteCertificateButton);
            this.CertificateRequestGroupBox.Controls.Add(this.ScepServerLocationLabel);
            this.CertificateRequestGroupBox.Controls.Add(this.ViewCertificateButton);
            this.CertificateRequestGroupBox.Controls.Add(this.SignatureAlgorithmComboBox);
            this.CertificateRequestGroupBox.Controls.Add(this.ChallengeTextBox);
            this.CertificateRequestGroupBox.Controls.Add(this.EnrollScepButton);
            this.CertificateRequestGroupBox.Controls.Add(this.SCEPServerLocationTextBox);
            this.CertificateRequestGroupBox.Controls.Add(this.KeySizeComboBox);
            this.CertificateRequestGroupBox.Controls.Add(this.SignatureAlgorithmLabel);
            this.CertificateRequestGroupBox.Controls.Add(this.ChallengeLabel);
            this.CertificateRequestGroupBox.Controls.Add(this.KeySizeLabel);
            this.CertificateRequestGroupBox.Location = new System.Drawing.Point(24, 53);
            this.CertificateRequestGroupBox.Name = "CertificateRequestGroupBox";
            this.CertificateRequestGroupBox.Size = new System.Drawing.Size(341, 211);
            this.CertificateRequestGroupBox.TabIndex = 2;
            this.CertificateRequestGroupBox.TabStop = false;
            this.CertificateRequestGroupBox.Text = "Certificate Enrollment";
            // 
            // DeleteCertificateButton
            // 
            this.DeleteCertificateButton.Location = new System.Drawing.Point(104, 170);
            this.DeleteCertificateButton.Name = "DeleteCertificateButton";
            this.DeleteCertificateButton.Size = new System.Drawing.Size(106, 35);
            this.DeleteCertificateButton.TabIndex = 10;
            this.DeleteCertificateButton.Text = "Delete Certificate";
            this.DeleteCertificateButton.UseVisualStyleBackColor = true;
            this.DeleteCertificateButton.Click += new System.EventHandler(this.DeleteCertificateButton_Click);
            // 
            // ViewCertificateButton
            // 
            this.ViewCertificateButton.Location = new System.Drawing.Point(9, 170);
            this.ViewCertificateButton.Name = "ViewCertificateButton";
            this.ViewCertificateButton.Size = new System.Drawing.Size(88, 35);
            this.ViewCertificateButton.TabIndex = 10;
            this.ViewCertificateButton.Text = "View Certificate Information";
            this.ViewCertificateButton.UseVisualStyleBackColor = true;
            this.ViewCertificateButton.Click += new System.EventHandler(this.ViewCertificateButton_Click);
            // 
            // ProgressLabel
            // 
            this.ProgressLabel.AutoSize = true;
            this.ProgressLabel.ForeColor = System.Drawing.Color.Black;
            this.ProgressLabel.Location = new System.Drawing.Point(21, 298);
            this.ProgressLabel.Name = "ProgressLabel";
            this.ProgressLabel.Size = new System.Drawing.Size(74, 13);
            this.ProgressLabel.TabIndex = 9;
            this.ProgressLabel.Text = "ProgressLabel";
            // 
            // SaveCertDialog
            // 
            this.SaveCertDialog.Filter = "Pfx file|*.pfx";
            this.SaveCertDialog.Title = "Save Certificate";
            // 
            // ApplyBackgroundWorker
            // 
            this.ApplyBackgroundWorker.WorkerReportsProgress = true;
            this.ApplyBackgroundWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.ApplyBackgroundWorker_DoWork);
            this.ApplyBackgroundWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.ApplyBackgroundWorker_ProgressChanged);
            this.ApplyBackgroundWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.ApplyBackgroundWorker_RunWorkerCompleted);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.DarkRed;
            this.label1.Location = new System.Drawing.Point(14, 355);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(354, 26);
            this.label1.TabIndex = 2;
            this.label1.Text = "* The G2S Host Simulator will restart after enabling/disabling SSL Security\r\n   o" +
    "r requesting a new certificate";
            // 
            // SecurityForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(385, 396);
            this.Controls.Add(this.ProgressLabel);
            this.Controls.Add(this.ProgressBar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.ServerTCPPortTextBox);
            this.Controls.Add(this.CertificateRequestGroupBox);
            this.Controls.Add(this.CloseButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ApplyButton);
            this.Controls.Add(this.UsingSSLCheckBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "SecurityForm";
            this.Text = "Security";
            this.CertificateRequestGroupBox.ResumeLayout(false);
            this.CertificateRequestGroupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox UsingSSLCheckBox;
        private System.Windows.Forms.Button ApplyButton;
        private System.Windows.Forms.Button CloseButton;
        private System.Windows.Forms.TextBox ServerTCPPortTextBox;
        private System.Windows.Forms.Label label2;
        private System.ComponentModel.BackgroundWorker ScepBackgroundWorker;
        private System.Windows.Forms.Label KeySizeLabel;
        private System.Windows.Forms.Label ChallengeLabel;
        private System.Windows.Forms.Label SignatureAlgorithmLabel;
        private System.Windows.Forms.ComboBox KeySizeComboBox;
        private System.Windows.Forms.TextBox SCEPServerLocationTextBox;
        private System.Windows.Forms.Button EnrollScepButton;
        private System.Windows.Forms.TextBox ChallengeTextBox;
        private System.Windows.Forms.ComboBox SignatureAlgorithmComboBox;
        private System.Windows.Forms.Label ScepServerLocationLabel;
        private System.Windows.Forms.ProgressBar ProgressBar;
        private System.Windows.Forms.GroupBox CertificateRequestGroupBox;
        private System.Windows.Forms.Label ProgressLabel;
        private System.Windows.Forms.SaveFileDialog SaveCertDialog;
        private System.ComponentModel.BackgroundWorker ApplyBackgroundWorker;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button ViewCertificateButton;
        private System.Windows.Forms.Button DeleteCertificateButton;
    }
}