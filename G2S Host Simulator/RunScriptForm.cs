using System;
using System.Windows.Forms;
using System.IO;

namespace G2S_Host_Simulator
{
    public partial class RunScriptForm : Form
    {
        public string Path
        {
            get
            {
                return FileNameTextBox.Text;
            }
            set
            {
                FileNameTextBox.Text = value;
            }
        }          // script location

        public string Mode
        {
            get
            {
                return ModeCmb.Text;
            }
        }          // how to run a script (once or loop)

        public bool GenerateReport
        {
            get
            {
                return checkBoxGenerateReport.Enabled && checkBoxGenerateReport.Checked;
            }
        }  // indicates if the Generate Report check box is enabled and checked


        public RunScriptForm()
        {
            InitializeComponent();
            ModeCmb.Text = "Run once";
        }

        /// <summary>
        /// Enables/disables the OK button based on whether the file exists.
        /// </summary>
        /// @Nic Herndon
        private void FileNameTextBox_TextChanged(object sender, EventArgs e)
        {
            OkButton.Enabled = File.Exists(FileNameTextBox.Text);
        }

        /// <summary>
        /// Prompts the user using a open file dialog to select the file.
        /// Displays the file location in the file name text box, enables the OK button, and sets the input focus on Script Mode combo box.
        /// </summary>
        /// @Nic Herndon
        private void FileNameButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.DefaultExt = "script";
            openFileDialog.DereferenceLinks = true;
            openFileDialog.Filter = "script files (*.script)|*.script|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileNameTextBox.Text = openFileDialog.FileName;
                OkButton.Enabled = true;
            }
            ModeCmb.Focus();
        }

        /// <summary>
        /// Disables/enables the Generate Report check box based on whether the loop mode is selected in the Script Mode combo box.
        /// </summary>
        private void ModeCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            checkBoxGenerateReport.Enabled = (ModeCmb.SelectedIndex == 1);
        }
    }
}