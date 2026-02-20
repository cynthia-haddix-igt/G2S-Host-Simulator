using System;
using System.Windows.Forms;

namespace G2S_Host_Simulator
{
    /// <summary>
    /// Validate the date of the sbX license.
    /// </summary>
    public partial class UpdateAvailable : Form
    {
        #region Public Methods

        /// <summary>
        /// Constructor
        /// </summary>
        public UpdateAvailable(Version version)
        {
            InitializeComponent();

            if(version != null)
            {
                // Insert the version number into the label text.
                lblInstructions.Text = string.Format(lblInstructions.Text, version.ToString(4));
            }
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Exit window when OK is clicked.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOk_Click(object sender, EventArgs e)
        {
            // Update the "Don't ask again" setting if checked.
            Properties.Settings.Default.AskForUpdate = !chkDontShow.Checked;
            Properties.Settings.Default.Save();
            Close();
        }

        #endregion Private Methods
    }
}
