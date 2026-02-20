namespace G2S_Host_Simulator {
    partial class FormSetCommChange2 {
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
            this.components = new System.ComponentModel.Container();
            this.groupBox = new System.Windows.Forms.GroupBox();
            this.dataGridViewDevices = new System.Windows.Forms.DataGridView();
            this.ColumnOwnedDevice = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColumnConfigDevice = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColumnGuestDevice = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColumnDeviceActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonOK = new System.Windows.Forms.Button();
            this.toggleCheckBoxButton = new System.Windows.Forms.Button();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDeviceClass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDeviceId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.groupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDevices)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox
            // 
            this.groupBox.Controls.Add(this.dataGridViewDevices);
            this.groupBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox.Location = new System.Drawing.Point(0, 0);
            this.groupBox.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox.Name = "groupBox";
            this.groupBox.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox.Size = new System.Drawing.Size(680, 425);
            this.groupBox.TabIndex = 0;
            this.groupBox.TabStop = false;
            this.groupBox.Text = "hostId = ";
            // 
            // dataGridViewDevices
            // 
            this.dataGridViewDevices.AllowUserToAddRows = false;
            this.dataGridViewDevices.AllowUserToDeleteRows = false;
            this.dataGridViewDevices.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridViewDevices.BackgroundColor = System.Drawing.Color.LightCyan;
            this.dataGridViewDevices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDevices.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnDeviceClass,
            this.ColumnDeviceId,
            this.ColumnOwnedDevice,
            this.ColumnConfigDevice,
            this.ColumnGuestDevice,
            this.ColumnDeviceActive});
            this.dataGridViewDevices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewDevices.Location = new System.Drawing.Point(4, 19);
            this.dataGridViewDevices.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewDevices.Name = "dataGridViewDevices";
            this.dataGridViewDevices.RowHeadersVisible = false;
            this.dataGridViewDevices.RowHeadersWidth = 51;
            this.dataGridViewDevices.Size = new System.Drawing.Size(672, 402);
            this.dataGridViewDevices.TabIndex = 0;
            this.dataGridViewDevices.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridViewDevices_ColumnHeaderMouseClick);
            this.dataGridViewDevices.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dataGridViewDevices_KeyPress);
            // 
            // ColumnOwnedDevice
            // 
            this.ColumnOwnedDevice.HeaderText = "ownedDevice";
            this.ColumnOwnedDevice.MinimumWidth = 6;
            this.ColumnOwnedDevice.Name = "ColumnOwnedDevice";
            this.ColumnOwnedDevice.Width = 75;
            // 
            // ColumnConfigDevice
            // 
            this.ColumnConfigDevice.HeaderText = "configDevice";
            this.ColumnConfigDevice.MinimumWidth = 6;
            this.ColumnConfigDevice.Name = "ColumnConfigDevice";
            this.ColumnConfigDevice.Width = 75;
            // 
            // ColumnGuestDevice
            // 
            this.ColumnGuestDevice.HeaderText = "guestDevice";
            this.ColumnGuestDevice.MinimumWidth = 6;
            this.ColumnGuestDevice.Name = "ColumnGuestDevice";
            this.ColumnGuestDevice.Width = 75;
            // 
            // ColumnDeviceActive
            // 
            this.ColumnDeviceActive.HeaderText = "deviceActive";
            this.ColumnDeviceActive.MinimumWidth = 6;
            this.ColumnDeviceActive.Name = "ColumnDeviceActive";
            this.ColumnDeviceActive.Width = 75;
            // 
            // buttonCancel
            // 
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(356, 432);
            this.buttonCancel.Margin = new System.Windows.Forms.Padding(4);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(100, 28);
            this.buttonCancel.TabIndex = 2;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonOK
            // 
            this.buttonOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonOK.Location = new System.Drawing.Point(227, 432);
            this.buttonOK.Margin = new System.Windows.Forms.Padding(4);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(100, 28);
            this.buttonOK.TabIndex = 1;
            this.buttonOK.Text = "OK";
            this.buttonOK.UseVisualStyleBackColor = true;
            // 
            // toggleCheckBoxButton
            // 
            this.toggleCheckBoxButton.Location = new System.Drawing.Point(34, 432);
            this.toggleCheckBoxButton.Name = "toggleCheckBoxButton";
            this.toggleCheckBoxButton.Size = new System.Drawing.Size(150, 28);
            this.toggleCheckBoxButton.TabIndex = 3;
            this.toggleCheckBoxButton.Text = "Toggle Checkbox(es)";
            this.toggleCheckBoxButton.UseVisualStyleBackColor = true;
            this.toggleCheckBoxButton.Click += new System.EventHandler(this.toggleCheckBox_Click);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn1.Frozen = true;
            this.dataGridViewTextBoxColumn1.HeaderText = "deviceClass";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 112;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewTextBoxColumn2.Frozen = true;
            this.dataGridViewTextBoxColumn2.HeaderText = "deviceId";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 60;
            // 
            // ColumnDeviceClass
            // 
            this.ColumnDeviceClass.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ColumnDeviceClass.Frozen = true;
            this.ColumnDeviceClass.HeaderText = "deviceClass";
            this.ColumnDeviceClass.MinimumWidth = 6;
            this.ColumnDeviceClass.Name = "ColumnDeviceClass";
            this.ColumnDeviceClass.ReadOnly = true;
            this.ColumnDeviceClass.Width = 112;
            // 
            // ColumnDeviceId
            // 
            this.ColumnDeviceId.Frozen = true;
            this.ColumnDeviceId.HeaderText = "deviceId";
            this.ColumnDeviceId.MinimumWidth = 6;
            this.ColumnDeviceId.Name = "ColumnDeviceId";
            this.ColumnDeviceId.ReadOnly = true;
            this.ColumnDeviceId.Width = 60;
            // 
            // FormSetCommChange2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 468);
            this.Controls.Add(this.toggleCheckBoxButton);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.groupBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormSetCommChange2";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "commConfig.setCommChange.setHostItem";
            this.groupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDevices)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.DataGridView dataGridViewDevices;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDeviceClass;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDeviceId;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColumnOwnedDevice;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColumnConfigDevice;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColumnGuestDevice;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColumnDeviceActive;
        private System.Windows.Forms.Button toggleCheckBoxButton;
        private System.Windows.Forms.ToolTip toolTip;
    }
}