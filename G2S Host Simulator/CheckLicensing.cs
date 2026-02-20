using System;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

namespace G2S_Host_Simulator
{
    /// <summary>
    /// Validate the date of the sbX license.
    /// </summary>
    public partial class CheckLicensing : Form
    {
        #region Public Methods

        /// <summary>
        /// Constructor
        /// </summary>
        public CheckLicensing()
        {
            InitializeComponent();
            
            var store = new X509Store("My");
            string certName = "FLM Signing Certificate";
            store.Open(OpenFlags.ReadOnly);
            X509Certificate2Collection certCollection = store.Certificates.Find(X509FindType.FindBySubjectName, certName, false);
            certCollection.AddRange(store.Certificates.Find(X509FindType.FindBySubjectName, certName, false));//"sbX Licensing Service"

            string expDateToDisplay = "";
            foreach (X509Certificate2 mCert in certCollection)
            {
                DateTime currCertExpDate = DateTime.Parse(mCert.GetExpirationDateString());

                // If the date of the certificate is after today, the certificate is valid and no action is required
                if (currCertExpDate > DateTime.Now)
                {
                    exitWindow();
                    return;
                }

                // An expired certificate was found, save the most recent expiration date
                if(expDateToDisplay == "" || DateTime.Parse(expDateToDisplay) < currCertExpDate)
                {
                    expDateToDisplay = currCertExpDate.ToShortDateString();
                }
            }

            // No valid certificates were found, display the most recent certificate expiration date
            lblExpireDate.Text = expDateToDisplay;
            Show();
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
            exitWindow();   
        }

        /// <summary>
        /// Update the license check property and close the form.
        /// </summary>
        private void exitWindow()
        {
            if(chkDontShow.Checked)
            {
                Properties.Settings.Default.licenseCheck = false;
            }
            Close();
            Dispose();
        }

        #endregion Private Methods
    }
}
