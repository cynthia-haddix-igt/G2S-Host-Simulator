namespace G2S_Host_Simulator {
    partial class ViewCertificateForm {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewCertificateForm));
            this.CertificateListView = new System.Windows.Forms.ListView();
            this.FieldColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ValueColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // CertificateListView
            // 
            this.CertificateListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.FieldColumn,
            this.ValueColumn});
            this.CertificateListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CertificateListView.Location = new System.Drawing.Point(0, 0);
            this.CertificateListView.Name = "CertificateListView";
            this.CertificateListView.Size = new System.Drawing.Size(381, 262);
            this.CertificateListView.TabIndex = 0;
            this.CertificateListView.UseCompatibleStateImageBehavior = false;
            this.CertificateListView.View = System.Windows.Forms.View.Details;
            // 
            // FieldColumn
            // 
            this.FieldColumn.Text = "Field";
            this.FieldColumn.Width = 79;
            // 
            // ValueColumn
            // 
            this.ValueColumn.Text = "Value";
            this.ValueColumn.Width = 298;
            // 
            // ViewCertificateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(381, 262);
            this.Controls.Add(this.CertificateListView);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ViewCertificateForm";
            this.Text = "Certificate";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView CertificateListView;
        private System.Windows.Forms.ColumnHeader FieldColumn;
        private System.Windows.Forms.ColumnHeader ValueColumn;
    }
}