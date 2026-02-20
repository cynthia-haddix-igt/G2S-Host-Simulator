namespace G2S_Host_Simulator
{
    partial class FormLicensePayload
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
            this.pnlXmlEditor = new System.Windows.Forms.Panel();
            this.XMLEditor = new XMLEditor.UserControlXMLEditor();
            this.btnEncodeXML = new System.Windows.Forms.Button();
            this.btnEncodeText = new System.Windows.Forms.Button();
            this.btnDecodeText = new System.Windows.Forms.Button();
            this.txtEncodedXML = new System.Windows.Forms.TextBox();
            this.lblPayloadEncoded = new System.Windows.Forms.Label();
            this.btnGetCert = new System.Windows.Forms.Button();
            this.lblGetCert = new System.Windows.Forms.Label();
            this.btnSignedSelectAll = new System.Windows.Forms.Button();
            this.btnSignedCopy = new System.Windows.Forms.Button();
            this.btnSignedClear = new System.Windows.Forms.Button();
            this.btnEncodedClear = new System.Windows.Forms.Button();
            this.btnEncodedCopy = new System.Windows.Forms.Button();
            this.btnEncodedSelectAll = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuClose = new System.Windows.Forms.ToolStripMenuItem();
            this.lblCopiedXML = new System.Windows.Forms.Label();
            this.tmrCopiedText = new System.Windows.Forms.Timer(this.components);
            this.txtRegularXML = new System.Windows.Forms.RichTextBox();
            this.grpSignedXML = new System.Windows.Forms.GroupBox();
            this.grpEncodedXML = new System.Windows.Forms.GroupBox();
            this.grpGenerateXML = new System.Windows.Forms.GroupBox();
            this.pnlXmlEditor.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.grpSignedXML.SuspendLayout();
            this.grpEncodedXML.SuspendLayout();
            this.grpGenerateXML.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlXmlEditor
            // 
            this.pnlXmlEditor.Controls.Add(this.XMLEditor);
            this.pnlXmlEditor.Location = new System.Drawing.Point(6, 17);
            this.pnlXmlEditor.Name = "pnlXmlEditor";
            this.pnlXmlEditor.Size = new System.Drawing.Size(490, 150);
            this.pnlXmlEditor.TabIndex = 0;
            // 
            // XMLEditor
            // 
            this.XMLEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.XMLEditor.Location = new System.Drawing.Point(0, 0);
            this.XMLEditor.Name = "XMLEditor";
            this.XMLEditor.Size = new System.Drawing.Size(490, 150);
            this.XMLEditor.TabIndex = 3;
            // 
            // btnEncodeXML
            // 
            this.btnEncodeXML.AutoSize = true;
            this.btnEncodeXML.Enabled = false;
            this.btnEncodeXML.Location = new System.Drawing.Point(507, 71);
            this.btnEncodeXML.Name = "btnEncodeXML";
            this.btnEncodeXML.Size = new System.Drawing.Size(171, 23);
            this.btnEncodeXML.TabIndex = 4;
            this.btnEncodeXML.Text = "Sign and Encode XML";
            this.btnEncodeXML.UseVisualStyleBackColor = true;
            this.btnEncodeXML.Click += new System.EventHandler(this.btnEncodeXML_Click);
            // 
            // btnEncodeText
            // 
            this.btnEncodeText.AutoSize = true;
            this.btnEncodeText.Location = new System.Drawing.Point(6, 236);
            this.btnEncodeText.Name = "btnEncodeText";
            this.btnEncodeText.Size = new System.Drawing.Size(154, 23);
            this.btnEncodeText.TabIndex = 5;
            this.btnEncodeText.Text = "Encode Signed XML";
            this.btnEncodeText.UseVisualStyleBackColor = true;
            this.btnEncodeText.Click += new System.EventHandler(this.btnEncodeText_Click);
            // 
            // btnDecodeText
            // 
            this.btnDecodeText.AutoSize = true;
            this.btnDecodeText.Location = new System.Drawing.Point(6, 215);
            this.btnDecodeText.Name = "btnDecodeText";
            this.btnDecodeText.Size = new System.Drawing.Size(154, 23);
            this.btnDecodeText.TabIndex = 6;
            this.btnDecodeText.Text = "Decode Signed XML";
            this.btnDecodeText.UseVisualStyleBackColor = true;
            this.btnDecodeText.Click += new System.EventHandler(this.btnDecodeText_Click);
            // 
            // txtEncodedXML
            // 
            this.txtEncodedXML.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEncodedXML.Location = new System.Drawing.Point(6, 19);
            this.txtEncodedXML.Multiline = true;
            this.txtEncodedXML.Name = "txtEncodedXML";
            this.txtEncodedXML.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtEncodedXML.Size = new System.Drawing.Size(670, 190);
            this.txtEncodedXML.TabIndex = 7;
            // 
            // lblPayloadEncoded
            // 
            this.lblPayloadEncoded.AutoSize = true;
            this.lblPayloadEncoded.Location = new System.Drawing.Point(5, 480);
            this.lblPayloadEncoded.Name = "lblPayloadEncoded";
            this.lblPayloadEncoded.Size = new System.Drawing.Size(0, 13);
            this.lblPayloadEncoded.TabIndex = 8;
            // 
            // btnGetCert
            // 
            this.btnGetCert.AutoSize = true;
            this.btnGetCert.Location = new System.Drawing.Point(507, 17);
            this.btnGetCert.Name = "btnGetCert";
            this.btnGetCert.Size = new System.Drawing.Size(171, 23);
            this.btnGetCert.TabIndex = 9;
            this.btnGetCert.Text = "Load Certificate to Clipboard";
            this.btnGetCert.UseVisualStyleBackColor = true;
            this.btnGetCert.Click += new System.EventHandler(this.btnGetCert_Click);
            // 
            // lblGetCert
            // 
            this.lblGetCert.AutoSize = true;
            this.lblGetCert.Location = new System.Drawing.Point(532, 43);
            this.lblGetCert.Name = "lblGetCert";
            this.lblGetCert.Size = new System.Drawing.Size(101, 13);
            this.lblGetCert.TabIndex = 10;
            this.lblGetCert.Text = "(Use Ctrl-V to paste)";
            // 
            // btnSignedSelectAll
            // 
            this.btnSignedSelectAll.AutoSize = true;
            this.btnSignedSelectAll.Location = new System.Drawing.Point(527, 236);
            this.btnSignedSelectAll.Name = "btnSignedSelectAll";
            this.btnSignedSelectAll.Size = new System.Drawing.Size(61, 23);
            this.btnSignedSelectAll.TabIndex = 12;
            this.btnSignedSelectAll.Text = "Select All";
            this.btnSignedSelectAll.UseVisualStyleBackColor = true;
            this.btnSignedSelectAll.Click += new System.EventHandler(this.btnSignedSelectAll_Click);
            // 
            // btnSignedCopy
            // 
            this.btnSignedCopy.AutoSize = true;
            this.btnSignedCopy.Location = new System.Drawing.Point(592, 236);
            this.btnSignedCopy.Name = "btnSignedCopy";
            this.btnSignedCopy.Size = new System.Drawing.Size(41, 23);
            this.btnSignedCopy.TabIndex = 13;
            this.btnSignedCopy.Text = "Copy";
            this.btnSignedCopy.UseVisualStyleBackColor = true;
            this.btnSignedCopy.Click += new System.EventHandler(this.btnSignedCopy_Click);
            // 
            // btnSignedClear
            // 
            this.btnSignedClear.AutoSize = true;
            this.btnSignedClear.Location = new System.Drawing.Point(637, 236);
            this.btnSignedClear.Name = "btnSignedClear";
            this.btnSignedClear.Size = new System.Drawing.Size(41, 23);
            this.btnSignedClear.TabIndex = 14;
            this.btnSignedClear.Text = "Clear";
            this.btnSignedClear.UseVisualStyleBackColor = true;
            this.btnSignedClear.Click += new System.EventHandler(this.btnSignedClear_Click);
            // 
            // btnEncodedClear
            // 
            this.btnEncodedClear.AutoSize = true;
            this.btnEncodedClear.Location = new System.Drawing.Point(637, 215);
            this.btnEncodedClear.Name = "btnEncodedClear";
            this.btnEncodedClear.Size = new System.Drawing.Size(41, 23);
            this.btnEncodedClear.TabIndex = 17;
            this.btnEncodedClear.Text = "Clear";
            this.btnEncodedClear.UseVisualStyleBackColor = true;
            this.btnEncodedClear.Click += new System.EventHandler(this.btnEncodedClear_Click);
            // 
            // btnEncodedCopy
            // 
            this.btnEncodedCopy.AutoSize = true;
            this.btnEncodedCopy.Location = new System.Drawing.Point(592, 215);
            this.btnEncodedCopy.Name = "btnEncodedCopy";
            this.btnEncodedCopy.Size = new System.Drawing.Size(41, 23);
            this.btnEncodedCopy.TabIndex = 16;
            this.btnEncodedCopy.Text = "Copy";
            this.btnEncodedCopy.UseVisualStyleBackColor = true;
            this.btnEncodedCopy.Click += new System.EventHandler(this.btnEncodedCopy_Click);
            // 
            // btnEncodedSelectAll
            // 
            this.btnEncodedSelectAll.AutoSize = true;
            this.btnEncodedSelectAll.Location = new System.Drawing.Point(527, 215);
            this.btnEncodedSelectAll.Name = "btnEncodedSelectAll";
            this.btnEncodedSelectAll.Size = new System.Drawing.Size(61, 23);
            this.btnEncodedSelectAll.TabIndex = 15;
            this.btnEncodedSelectAll.Text = "Select All";
            this.btnEncodedSelectAll.UseVisualStyleBackColor = true;
            this.btnEncodedSelectAll.Click += new System.EventHandler(this.btnEncodedSelectAll_Click);
            // 
            // toolTip1
            // 
            this.toolTip1.ToolTipTitle = "Load a generic signing certificate and copy to the clipboard. For use in the \"cer" +
                "tificate\" element.";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuClose});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(702, 24);
            this.menuStrip1.TabIndex = 18;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuClose
            // 
            this.mnuClose.Name = "mnuClose";
            this.mnuClose.Size = new System.Drawing.Size(72, 20);
            this.mnuClose.Text = "Close Form";
            this.mnuClose.Click += new System.EventHandler(this.mnuClose_Click);
            // 
            // lblCopiedXML
            // 
            this.lblCopiedXML.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblCopiedXML.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCopiedXML.Location = new System.Drawing.Point(507, 100);
            this.lblCopiedXML.Name = "lblCopiedXML";
            this.lblCopiedXML.Size = new System.Drawing.Size(171, 36);
            this.lblCopiedXML.TabIndex = 19;
            this.lblCopiedXML.Text = "Signed and encoded payload XML copied to clipboard";
            this.lblCopiedXML.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCopiedXML.Visible = false;
            // 
            // tmrCopiedText
            // 
            this.tmrCopiedText.Interval = 10000;
            this.tmrCopiedText.Tick += new System.EventHandler(this.tmrCopiedText_Tick);
            // 
            // txtRegularXML
            // 
            this.txtRegularXML.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRegularXML.Location = new System.Drawing.Point(6, 19);
            this.txtRegularXML.Name = "txtRegularXML";
            this.txtRegularXML.Size = new System.Drawing.Size(670, 210);
            this.txtRegularXML.TabIndex = 20;
            this.txtRegularXML.Text = "";
            this.txtRegularXML.WordWrap = false;
            // 
            // grpSignedXML
            // 
            this.grpSignedXML.Controls.Add(this.txtRegularXML);
            this.grpSignedXML.Controls.Add(this.btnEncodeText);
            this.grpSignedXML.Controls.Add(this.btnSignedSelectAll);
            this.grpSignedXML.Controls.Add(this.btnSignedCopy);
            this.grpSignedXML.Controls.Add(this.btnSignedClear);
            this.grpSignedXML.Location = new System.Drawing.Point(8, 213);
            this.grpSignedXML.Name = "grpSignedXML";
            this.grpSignedXML.Size = new System.Drawing.Size(685, 265);
            this.grpSignedXML.TabIndex = 21;
            this.grpSignedXML.TabStop = false;
            this.grpSignedXML.Text = "Signed XML";
            // 
            // grpEncodedXML
            // 
            this.grpEncodedXML.Controls.Add(this.txtEncodedXML);
            this.grpEncodedXML.Controls.Add(this.btnEncodedClear);
            this.grpEncodedXML.Controls.Add(this.btnDecodeText);
            this.grpEncodedXML.Controls.Add(this.btnEncodedCopy);
            this.grpEncodedXML.Controls.Add(this.btnEncodedSelectAll);
            this.grpEncodedXML.Location = new System.Drawing.Point(8, 484);
            this.grpEncodedXML.Name = "grpEncodedXML";
            this.grpEncodedXML.Size = new System.Drawing.Size(685, 245);
            this.grpEncodedXML.TabIndex = 22;
            this.grpEncodedXML.TabStop = false;
            this.grpEncodedXML.Text = "Signed and base64 Encoded XML";
            // 
            // grpGenerateXML
            // 
            this.grpGenerateXML.Controls.Add(this.lblCopiedXML);
            this.grpGenerateXML.Controls.Add(this.btnEncodeXML);
            this.grpGenerateXML.Controls.Add(this.pnlXmlEditor);
            this.grpGenerateXML.Controls.Add(this.btnGetCert);
            this.grpGenerateXML.Controls.Add(this.lblGetCert);
            this.grpGenerateXML.Location = new System.Drawing.Point(8, 29);
            this.grpGenerateXML.Name = "grpGenerateXML";
            this.grpGenerateXML.Size = new System.Drawing.Size(685, 178);
            this.grpGenerateXML.TabIndex = 23;
            this.grpGenerateXML.TabStop = false;
            this.grpGenerateXML.Text = "Generate XML";
            // 
            // FormLicensePayload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(702, 736);
            this.Controls.Add(this.lblPayloadEncoded);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.grpSignedXML);
            this.Controls.Add(this.grpEncodedXML);
            this.Controls.Add(this.grpGenerateXML);
            this.Location = new System.Drawing.Point(100, 50);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormLicensePayload";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Licensing Payload";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormLicensePayload_FormClosing);
            this.pnlXmlEditor.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.grpSignedXML.ResumeLayout(false);
            this.grpSignedXML.PerformLayout();
            this.grpEncodedXML.ResumeLayout(false);
            this.grpEncodedXML.PerformLayout();
            this.grpGenerateXML.ResumeLayout(false);
            this.grpGenerateXML.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlXmlEditor;
        private XMLEditor.UserControlXMLEditor XMLEditor;
        private System.Windows.Forms.Button btnEncodeXML;
        private System.Windows.Forms.Button btnEncodeText;
        private System.Windows.Forms.Button btnDecodeText;
        private System.Windows.Forms.TextBox txtEncodedXML;
        private System.Windows.Forms.Label lblPayloadEncoded;
        private System.Windows.Forms.Button btnGetCert;
        private System.Windows.Forms.Label lblGetCert;
        private System.Windows.Forms.Button btnSignedSelectAll;
        private System.Windows.Forms.Button btnSignedCopy;
        private System.Windows.Forms.Button btnSignedClear;
        private System.Windows.Forms.Button btnEncodedClear;
        private System.Windows.Forms.Button btnEncodedCopy;
        private System.Windows.Forms.Button btnEncodedSelectAll;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuClose;
        private System.Windows.Forms.Label lblCopiedXML;
        private System.Windows.Forms.Timer tmrCopiedText;
        private System.Windows.Forms.RichTextBox txtRegularXML;
        private System.Windows.Forms.GroupBox grpSignedXML;
        private System.Windows.Forms.GroupBox grpEncodedXML;
        private System.Windows.Forms.GroupBox grpGenerateXML;


    }
}

