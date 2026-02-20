using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Prng;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.Crypto.Parameters;
using System.Windows.Forms;
using Org.BouncyCastle.Pkcs;
using System.Security.Cryptography.Pkcs;
using System.Reflection;
using System.Diagnostics;

namespace G2S_Host_Simulator
{
    public partial class SecurityForm : Form
    {
        #region Fields
        private readonly G2SHostSimMainForm mainForm;
        private readonly string TEMP_CERTIFICATE_NAME = "G2S_Host_Simulator_temp_cert";
        private readonly string COMMON_NAME = "G2S Host Simulator Security Certificate";
        private readonly string ORGANIZATIONAL_UNIT= "G2S_Host";
        private readonly string CERTIFICATE_PASSWORD = "IGTtest1";
        private string selectedCertThumbprint;
        private string progressString;
        #endregion Fields

        /// <summary>
        /// 
        /// </summary>
        private class ScepArguments {
            public string ServerLocation, Challenge, SaveCertificateFileName;
            public SecurityHelper.RsaKeyLength KeySize;
            public SecurityHelper.SignatureAlgorithm SignatureAlgorithm;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="mainForm"></param>
        public SecurityForm(G2SHostSimMainForm mainForm) {
            InitializeComponent();
            this.mainForm = mainForm;
            ProgressLabel.Text = "";

            // Security
            UsingSSLCheckBox.Checked = Properties.Settings.Default.chkUsingSSL;
            ServerTCPPortTextBox.Text = Properties.Settings.Default.txtServerTCPPort;

            // Certificate Enrollment
            KeySizeComboBox.DataSource = Enum.GetValues(typeof(SecurityHelper.RsaKeyLength)).Cast<int>().ToArray();
            KeySizeComboBox.SelectedIndex = Properties.Settings.Default.csrKeySize;
            SignatureAlgorithmComboBox.DataSource = Enum.GetValues(typeof(SecurityHelper.SignatureAlgorithm));
            SignatureAlgorithmComboBox.SelectedIndex = Properties.Settings.Default.csrSigAlgorithm;
            SCEPServerLocationTextBox.Text = Properties.Settings.Default.scepServerLocation;
            ChallengeTextBox.Text = Properties.Settings.Default.csrChallenge;
            selectedCertThumbprint = Properties.Settings.Default.certificateThumbprint;

            SettingChanged(null, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ApplyButton_Click(object sender, EventArgs e) {
            ProgressBar.Value = 0;
            SaveSettings();
            int temp;
            if (!int.TryParse(ServerTCPPortTextBox.Text, out temp)) {
                ProgressLabel.Text = "Port is invalid";
                ProgressLabel.ForeColor = Color.Red;
            } else {
                DisableControls();
                Properties.Settings.Default.txtServerTCPPort = ServerTCPPortTextBox.Text;
                if (Properties.Settings.Default.chkUsingSSL) {
                    ApplyBackgroundWorker.RunWorkerAsync();
                } else {
                    CloseApplication(null);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Request_Certificate_Click(object sender, EventArgs e) {
            ProgressLabel.Text = "";
            string saveCertFileName = "";

            // Checks
            if (string.IsNullOrWhiteSpace(SCEPServerLocationTextBox.Text)) {
                ProgressLabel.Text = "Server Location is invalid";
                ProgressLabel.ForeColor = Color.Red;

                //} else if (SaveLocationComboBox.SelectedIndex == -1) {
                //    ProgressLabel.Text = "Please select a location to save or import the certificate";
                //    ProgressLabel.ForeColor = Color.Red;
            } else if (!int.TryParse(ServerTCPPortTextBox.Text, out _)) {
                ProgressLabel.Text = "Port is invalid";
                ProgressLabel.ForeColor = Color.Red;
            } else if (!ScepBackgroundWorker.IsBusy) {
                // Disable buttons on page
                DisableControls();
                Properties.Settings.Default.txtServerTCPPort = ServerTCPPortTextBox.Text;

                // Pass UI content to backgroundworker
                ScepArguments arguments = new ScepArguments {
                    ServerLocation = SCEPServerLocationTextBox.Text,
                    Challenge = ChallengeTextBox.Text,
                    KeySize = (SecurityHelper.RsaKeyLength)KeySizeComboBox.SelectedItem,
                    SignatureAlgorithm = (SecurityHelper.SignatureAlgorithm)SignatureAlgorithmComboBox.SelectedItem,
                    //SaveLocationIndex = SaveLocationComboBox.SelectedIndex,
                    SaveCertificateFileName = saveCertFileName
                };
                ScepBackgroundWorker.RunWorkerAsync(argument: arguments);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ViewCertificateButton_Click(object sender, EventArgs e) {
            var viewCertForm = new ViewCertificateForm();
            viewCertForm.ShowDialog();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DeleteCertificateButton_Click(object sender, EventArgs e) {
            bool removed = SecurityHelper.RemoveCertFromStoreByName(COMMON_NAME, StoreName.My, StoreLocation.LocalMachine);
            if (removed) {
                Properties.Settings.Default.certificateThumbprint = "";
                SettingChanged(null, null);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SaveSettings()
        {
            Properties.Settings.Default.chkUsingSSL = UsingSSLCheckBox.Checked;
            Properties.Settings.Default.certificateThumbprint = selectedCertThumbprint;
            Properties.Settings.Default.scepServerLocation = SCEPServerLocationTextBox.Text;
            Properties.Settings.Default.csrChallenge = ChallengeTextBox.Text;
            Properties.Settings.Default.csrKeySize = KeySizeComboBox.SelectedIndex;
            Properties.Settings.Default.csrSigAlgorithm = SignatureAlgorithmComboBox.SelectedIndex;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SettingChanged(object sender, EventArgs e)
        {
            if ((Properties.Settings.Default.chkUsingSSL != UsingSSLCheckBox.Checked
                    || Properties.Settings.Default.txtServerTCPPort != ServerTCPPortTextBox.Text)
                    && !string.IsNullOrWhiteSpace(ServerTCPPortTextBox.Text)) {
                ApplyButton.Enabled = true;
            } else {
                ApplyButton.Enabled = false;
            }

            if (SecurityHelper.CertExistsInStoreByThumprint(Properties.Settings.Default.certificateThumbprint, StoreName.My, StoreLocation.LocalMachine)) {
                ViewCertificateButton.Enabled = true;
                DeleteCertificateButton.Enabled = true;
            } else {
                ViewCertificateButton.Enabled = false;
                DeleteCertificateButton.Enabled = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void DisableControls() {
            foreach (Control c in this.Controls) {
                c.Enabled = false;
            }
            this.ControlBox = false;
        }

        /// <summary>
        /// 
        /// </summary>
        private void EnableControls() {
            foreach (Control c in this.Controls) {
                c.Enabled = true;
            }
            this.ControlBox = true;

            SettingChanged(null, null);
            //RefreshCertStoreList(null, null);
        }

        /// <summary>
        /// 
        /// </summary>
        private static void CloseApplication(string message) {
            if (string.IsNullOrWhiteSpace(message)) {
                message = "G2S Host Simulator will close";
            }
            MessageBox.Show(message, "Security");
            ProcessStartInfo Info = new ProcessStartInfo();
            Info.Arguments = "/C ping 127.0.0.1 -n 2 && \"" + Application.ExecutablePath + "\"";
            Info.WindowStyle = ProcessWindowStyle.Hidden;
            Info.CreateNoWindow = true;
            Info.FileName = "cmd.exe";
            Process.Start(Info);
            Application.Exit();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormClose(object sender, EventArgs e) {
            SaveSettings();
            this.Close();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SecurityForm_FormClosing(object sender, FormClosingEventArgs e) {
            SaveSettings();
        }

        #region Scep Background Worker

        /// <summary>
        /// Facilitates the certificate request and binding procedure
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ScepBackgroundWorker_DoWork(object sender, DoWorkEventArgs e) {
            BackgroundWorker worker = sender as BackgroundWorker;
            ScepArguments arg = (ScepArguments)e.Argument;
            X509Certificate2 tempCert = null; // temp self-signed cert
            X509Certificate2 sslCert = null;
            worker.ReportProgress(0);
            progressString = "Generating self-signed certificate";

            // Create Self-Signed Cert
            if (!SecurityHelper.CertExistsInStoreBySubject(TEMP_CERTIFICATE_NAME, StoreName.My, StoreLocation.LocalMachine)) {
                tempCert = SecurityHelper.GenerateCertificate(TEMP_CERTIFICATE_NAME);
                SecurityHelper.SaveCertToStore(tempCert, StoreName.My, StoreLocation.LocalMachine);
            }
            worker.ReportProgress(10);
            progressString = "Generating key pair";

            // Create KeyPair and CSR
            SecurityHelper.Csr csr = SecurityHelper.GenerateCSR(COMMON_NAME, ORGANIZATIONAL_UNIT, arg.Challenge, arg.KeySize, arg.SignatureAlgorithm);
            worker.ReportProgress(30);
            progressString = "Requesting certificate from server";

            // Enroll SCEP
            ScepClient scepClient = new ScepClient(arg.ServerLocation, TEMP_CERTIFICATE_NAME);
            var pkcs10RequestWithChallenge = csr.Request.Replace("\r\n", "")
                .Replace("-----END CERTIFICATE REQUEST-----", "")
                .Replace("-----BEGIN CERTIFICATE REQUEST-----", "");
            // 
            var cmsByteArray = scepClient.SubmitPkcs10ToScep(pkcs10RequestWithChallenge);
            worker.ReportProgress(50);

            // Delete Temp Cert
            SecurityHelper.RemoveCertFromStoreByName(TEMP_CERTIFICATE_NAME, StoreName.My, StoreLocation.LocalMachine);

            // Decode CMS
            SignedCms cms = new SignedCms();
            cms.Decode(cmsByteArray);

            // Create PFX
            sslCert = new X509Certificate2(cms.Certificates[0].Export(X509ContentType.Cert)) {
                PrivateKey = csr.PrivateKey
            };
            sslCert = new X509Certificate2(sslCert.Export(X509ContentType.Pfx, CERTIFICATE_PASSWORD), CERTIFICATE_PASSWORD, 
                X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
            worker.ReportProgress(60);
            progressString = "Creating PKCS #12 certificate";

            // Delete previous certs
            SecurityHelper.RemoveCertFromStoreByName(COMMON_NAME, StoreName.My, StoreLocation.LocalMachine);
            worker.ReportProgress(70);

            // Import PFX
            SecurityHelper.SaveCertToStore(sslCert, StoreName.My, StoreLocation.LocalMachine);
            worker.ReportProgress(80);
            progressString = "Importing certificate to store";

            // Bind Certificate
            SecurityHelper.BindCertificateToPort(Properties.Settings.Default.txtServerTCPPort, sslCert.Thumbprint);
            selectedCertThumbprint = sslCert.Thumbprint;
            worker.ReportProgress(100);
            progressString = "Binding certificate to port";
        }

        private void ScepBackgroundWorker_ProgressChanged(object sender, ProgressChangedEventArgs e) {
            ProgressBar.Value = (int)e.ProgressPercentage;
            ProgressLabel.ForeColor = Color.Black;
            ProgressLabel.Text = progressString;
        }

        private void ScepBackgroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e) {
            if (e.Error != null)
            {
                MessageBox.Show(e.Error.Message);
            } else if (e.Cancelled)
            {

            } else
            {
                SaveSettings();
                ProgressLabel.ForeColor = Color.Black;
                ProgressLabel.Text = "Certificate enrollment complete";
                if (UsingSSLCheckBox.Checked)
                {
                    CloseApplication("Certificate enrollment completed. \nThe G2S Host Simulator will now restart.");
                }
                else
                {
                    EnableControls();
                }
            }
        }

        #endregion Scep Background Worker

        #region Apply Background Worker

        private void ApplyBackgroundWorker_DoWork(object sender, DoWorkEventArgs e) {
            BackgroundWorker worker = sender as BackgroundWorker;
            worker.ReportProgress(20);
            progressString = "Binding certificate to port";
            SecurityHelper.BindCertificateToPort(Properties.Settings.Default.txtServerTCPPort, Properties.Settings.Default.certificateThumbprint);
            worker.ReportProgress(100);
        }

        private void ApplyBackgroundWorker_ProgressChanged(object sender, ProgressChangedEventArgs e) {
            ProgressBar.Value = (int)e.ProgressPercentage;
            ProgressLabel.ForeColor = Color.Black;
            ProgressLabel.Text = progressString;
        }

        private void ApplyBackgroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e) {
            ProgressLabel.ForeColor = Color.Black;
            ProgressLabel.Text = "Binding complete";
            CloseApplication("The selected certificate has been bound to port " + Properties.Settings.Default.txtServerTCPPort + "\nThe G2S Host Simulator will now restart.");
        }

        #endregion Apply Background Worker
    }
}
