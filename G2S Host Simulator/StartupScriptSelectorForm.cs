using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Xml;

namespace G2S_Host_Simulator
{
    public partial class StartupScriptSelectorForm : Form
    {
        public StartupScriptSelectorForm() {
            InitializeComponent();

            FileTextBox.Text = Properties.Settings.Default.startupScriptPath;
        }

        /// <summary>
        /// Enables/disables the OK button based on whether the file exists.
        /// </summary>
        private void FileTextBox_TextChanged(object sender, EventArgs e) {
        }

        /// <summary>
        /// Open Dialog to select script file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FileButton_Click(object sender, EventArgs e) {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.DefaultExt = "script";
            openFileDialog.DereferenceLinks = true;
            openFileDialog.Filter = "script files (*.script)|*.script|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK) {
                FileTextBox.Text = openFileDialog.FileName;
            }
        }

        /// <summary>
        /// Validate the script file selected is a script file before setting the startup script as the selected script.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OkButton_Click(object sender, EventArgs e) {
            var xScr = new XmlDocument();
            string filePath = FileTextBox.Text;

            // Validate script file
            if (filePath != "") {
                try {
                    xScr.Load(filePath);
                    var checkMessage = xScr.GetElementsByTagName("message");
                } catch (Exception ex) {
                    MessageBox.Show(String.Format("The file at \"{0}\" does not contain a valid G2S Host Simulator script.", filePath));
                    return;
                }
            }

            // Set and Save startup script property
            Properties.Settings.Default.startupScriptPath = filePath;
            Properties.Settings.Default.Save();

            // Return OK Result
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        /// <summary>
        /// Remove path for startup script
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void clearButton_Click(object sender, EventArgs e) {
            FileTextBox.Text = "";
            Properties.Settings.Default.startupScriptPath = "";
            Properties.Settings.Default.Save();
        }
    }
}
