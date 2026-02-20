using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace G2S_Host_Simulator
{
    public partial class FormSetCommChange2 : Form
    {
        #region Public Fields

        /// <summary>
        /// Updates and returns tag.
        /// </summary>
        public new Dictionary<string, Dictionary<string, Dictionary<string, bool>>> Tag
        {
            get
            {
                foreach(DataGridViewRow row in dataGridViewDevices.Rows)
                {
                    tag[row.Cells[0].Value.ToString()][row.Cells[1].Value.ToString()]["ownedDevice"] = (bool)row.Cells[2].Value;
                    tag[row.Cells[0].Value.ToString()][row.Cells[1].Value.ToString()]["configDevice"] = (bool)row.Cells[3].Value;
                    tag[row.Cells[0].Value.ToString()][row.Cells[1].Value.ToString()]["guestDevice"] = (bool)row.Cells[4].Value;
                    tag[row.Cells[0].Value.ToString()][row.Cells[1].Value.ToString()]["deviceActive"] = (bool)row.Cells[5].Value;
                }
                return tag;
            }
        }

        #endregion Public Fields

        #region Private Fields

        /// <summary>
        /// The tag information of an item.
        /// </summary>
        private Dictionary<string, Dictionary<string, Dictionary<string, bool>>> tag;

        /// <summary>
        /// Used to update all the Owner checkboxes in a column.
        /// </summary>
        private bool owner;

        /// <summary>
        /// Used to update all the Config checkboxes in a column.
        /// </summary>
        private bool config;

        /// <summary>
        /// Used to update all the Guest checkboxes in a column.
        /// </summary>
        private bool guest;
        
        /// <summary>
        /// Used to update all the Active checkboxes in a column.
        /// </summary>
        private bool active;

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Initializes the form. Copies the reference to the dictionary and stores it in tag.
        /// It sets the widths of the columns to be slightly larger than the column headers' text.
        /// Updates the text of the group box to reflect the new host ID.
        /// Adds rows to the data grid view and sets the row's cells' values.
        /// </summary>
        /// <param name="tag">[deviceClass][deviceId][ownedDevice|configDevice|guestDevice] = [true|false] dictionary.</param>
        /// <param name="hostId">Host ID identifying which host's devices to be edited.</param>
        public FormSetCommChange2(Dictionary<string, Dictionary<string, Dictionary<string, bool>>> tag, string hostId)
        {
            InitializeComponent();

            this.tag = tag;
            groupBox.Text = "hostId = " + hostId;

            Graphics grfx = CreateGraphics();
            foreach(DataGridViewColumn col in dataGridViewDevices.Columns)
            {
                col.Width = (int)grfx.MeasureString(col.HeaderText, dataGridViewDevices.ColumnHeadersDefaultCellStyle.Font).Width + 10;
            }
            grfx.Dispose();

            var deviceClassOrder = new List<string> (tag.Keys);
            deviceClassOrder.Sort();
            foreach (string deviceClass in deviceClassOrder)
            {
                var deviceIDOrder = new List<string>(tag[deviceClass].Keys);
                IntComparer stoi = new IntComparer();
                deviceIDOrder.Sort(stoi);
                foreach (string deviceId in deviceIDOrder)
                {
                    var row = new DataGridViewRow {Height = 18};
                    row.CreateCells(dataGridViewDevices);
                    row.Cells[0].Value = deviceClass;
                    row.Cells[1].Value = deviceId;
                    row.Cells[2].Value = tag[deviceClass][deviceId]["ownedDevice"];
                    row.Cells[2].ToolTipText = "Click on column header to change all the check boxes in the column.";
                    row.Cells[2].Style.BackColor = Color.LightCyan;
                    row.Cells[3].Value = tag[deviceClass][deviceId]["configDevice"];
                    row.Cells[3].ToolTipText = "Click on column header to change all the check boxes in the column.";
                    row.Cells[3].Style.BackColor = Color.LightCyan;
                    row.Cells[4].Value = tag[deviceClass][deviceId]["guestDevice"];
                    row.Cells[4].ToolTipText = "Click on column header to change all the check boxes in the column.";
                    row.Cells[4].Style.BackColor = Color.LightCyan;
                    row.Cells[5].Value = tag[deviceClass][deviceId]["deviceActive"];
                    row.Cells[5].ToolTipText = "Click on column header to change all the check boxes in the column.";
                    row.Cells[5].Style.BackColor = Color.LightCyan;
                    dataGridViewDevices.Rows.Add(row);
                }   
            }

            // Tooltip
            toolTip.SetToolTip(toggleCheckBoxButton, "Toggle value of selected checkbox cells (Spacebar)");
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Checks/unchecks all the checkboxes in the column.
        /// Sets focus on the cell 0 in row 0 (top-left cell).
        /// </summary>
        private void dataGridViewDevices_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e) 
        {
            if (e.Button == MouseButtons.Left) 
            {
                dataGridViewDevices.CurrentCell = dataGridViewDevices[0,0];
                switch (e.ColumnIndex) 
                {
                    case 2:
                        owner = !owner;
                        foreach (DataGridViewRow row in dataGridViewDevices.Rows)
                            row.Cells[2].Value = owner;
                        break;
                    case 3:
                        config = !config;
                        foreach (DataGridViewRow row in dataGridViewDevices.Rows)
                            row.Cells[3].Value = config;
                        break;
                    case 4:
                        guest = !guest;
                        foreach (DataGridViewRow row in dataGridViewDevices.Rows)
                            row.Cells[4].Value = guest;
                        break;
                    case 5:
                        active = !active;
                        foreach (DataGridViewRow row in dataGridViewDevices.Rows)
                            row.Cells[5].Value = active;
                        break;
                }
            }
        }

        /// <summary>
        /// Click event on toggleCheckBox button. Toggles checkbox value on every selected datagridviewcell with a checkbox.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toggleCheckBox_Click(object sender, EventArgs e) {
            foreach (DataGridViewCell cell in dataGridViewDevices.SelectedCells) {
                if (cell.Value is bool) {
                    cell.Value = !(bool)cell.Value;
                }
            }
        }

        /// <summary>
        /// On Space pressed, toggle checkbox values
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dataGridViewDevices_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == ' ') {
                toggleCheckBox_Click(sender, e);
            }
        }
    }

    #endregion Private Methods

    #region Helper Classes

    /// <summary>
    /// Comparer class.
    /// </summary>
    public class IntComparer : IComparer<string>
    {
        public int Compare(string x, string y)
        {
            if (x == null)
            {
                if(y == null)
                {
                    return 0;
                }
                return -1;
            }
            if(y == null)
            {
                return 1;
            }
            return (Convert.ToInt32(x).CompareTo(Convert.ToInt32(y)));
        }
    }

    #endregion Helper Classes
}