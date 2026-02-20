using System;
using System.Windows.Forms;
using System.Xml;

namespace G2S_Host_Simulator {
    public partial class FirstScriptForm : Form {
        private System.IO.Stream stream;

        public string path {
            get {
                return FileNameTextBox.Text;
            }
        }          // location of the script

        public string description {
            get {
                return DescriptionTextBox.Text;
            }
        }   // description of the script

        public FirstScriptForm(string text) {
            InitializeComponent();
            this.Text = text;
        }

        /// <summary>
        /// If this form tries to create a new script:
        /// - display the save dialog box
        /// - if the file exists and has a script description display it in the description text box
        /// - create the file, set the input focus on the description text box, and enable the Next button
        /// Otherwise, this form tries to open an existing script:
        /// - display the open file dialog
        /// - if the file contains a script update the description shown in the description text box,
        ///   otherwise, notify the user
        /// </summary>
        /// @Nic Herndon
        private void FileNameButton_Click(object sender, EventArgs e) {
            #region New Script
            if (this.Text == "New Script") {
                // display the save file dialog
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.DefaultExt = "script";
                saveFileDialog.AddExtension = true;
                saveFileDialog.DereferenceLinks = true;
                saveFileDialog.Filter = "script files (*.script)|*.script|All files (*.*)|*.*";

                if (saveFileDialog.ShowDialog() == DialogResult.OK) {
                    FileNameTextBox.Text = saveFileDialog.FileName;
                    if (System.IO.File.Exists(saveFileDialog.FileName))
                    { // if the file exists
                        XmlDocument xDoc = new XmlDocument();
                        try {
                            // get the script description from file and display it in the description text box
                            xDoc.Load(saveFileDialog.FileName);
                            DescriptionTextBox.Text = xDoc.GetElementsByTagName("script")[0].Attributes["description"].Value;
                        }
                        catch (XmlException) { }
                        xDoc = null;
                    }
                    stream = new System.IO.FileStream(saveFileDialog.FileName, System.IO.FileMode.Create);
                    stream.Close();
                    NextButton.Enabled = true;
                }
                DescriptionTextBox.Focus();
            }
            #endregion
            #region Open Script
            else {
                // display the open file dialog
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.DefaultExt = "script";
                openFileDialog.DereferenceLinks = true;
                openFileDialog.Filter = "script files (*.script)|*.script|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK) {
                    FileNameTextBox.Text = openFileDialog.FileName;
                    if ((stream = openFileDialog.OpenFile()) != null) {
                        XmlDocument xDoc = new XmlDocument();
                        try {
                            xDoc.Load(openFileDialog.FileName);
                            DescriptionTextBox.Text = xDoc.GetElementsByTagName("script")[0].Attributes["description"].Value;
                            xDoc = null;
                            stream.Close();
                            NextButton.Enabled = true;
                        }
                        catch (XmlException) {
                            MessageBox.Show("The selected file does not contain a G2S Host Simulator script.", "G2S Host Simulator", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            DescriptionTextBox.Text = "";
                            NextButton.Enabled = false;
                            return;
                        }
                    }
                }
                NextButton.Focus();
            }
            #endregion
        }

        /// <summary>
        /// Enables/disables the Next button based on whether the path listed in FileNameTextBox exists.
        /// </summary>
        /// @Nic Herndon
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FileNameTextBox_TextChanged(object sender, EventArgs e) {
            NextButton.Enabled = (System.IO.File.Exists(FileNameTextBox.Text)) ? true : false;
        }
    }
}