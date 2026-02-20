using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;

namespace G2S_Host_Simulator {
    /// <summary>
    /// Disclaimer form.
    /// </summary>
    public partial class DisclaimerForm : Form
    {
        /// <summary>
        /// Error file location.
        /// </summary>
        private readonly string logFileLocation = Path.Combine("\\\\engfile6\\transfer\\PublicDrop\\G2S_Host_Simulator\\Error", "SimVersion.txt");

        /// <summary>
        /// Constructor.
        /// </summary>
        public DisclaimerForm() {
            InitializeComponent();
        }

        /// <summary>
        /// Updates the version number shown on the form.
        /// </summary>
        private void DisclaimerForm_Load(object sender, EventArgs e)
        {
            var hForVersion = new Helper();
            var tForVersion = hForVersion.GetType();
            var simVersion = System.Reflection.Assembly.GetAssembly(tForVersion).GetName().Version.ToString();

            // Add version  to disclaimer form text
            label2.Text = string.Format("Version {0}", simVersion);
            lblCopyright.Text = string.Format(lblCopyright.Text, DateTime.Now.Year);

            try
            {
                // Copy over settings if this is an updated version of the simulator
                if(Properties.Settings.Default.UpdateSettings)
                {
                    Properties.Settings.Default.Upgrade();
                    Properties.Settings.Default.UpdateSettings = false;
                    Properties.Settings.Default.Save();
                }
            }
            catch(Exception) { }

            // Check if host simulator version setting is current
            if(Properties.Settings.Default.UsingVersion != simVersion)
            {
                // Update the version in the user log
                try
                {
                    if(!File.Exists(logFileLocation))
                    {
                        File.Create(logFileLocation);
                    }

                    // Get the user's IP address and the version they're using
                    var host = Dns.GetHostEntry(Dns.GetHostName());
                    var localIp = host.AddressList.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
                    if(localIp != null)
                    {
                        if(!File.ReadLines(logFileLocation).Any(line => line.Contains(localIp + "," + simVersion)))
                        {
                            using(var sw = File.AppendText(logFileLocation))
                            {
                                // Add IP address and simulator version for version install tracking
                                sw.WriteLine("{0},{1}", localIp, simVersion);
                            }
                        }
                    }
                    // Update the version setting so this code doesn't run again for this version of simulator
                    Properties.Settings.Default.UsingVersion = simVersion;
                    Properties.Settings.Default.Save();
                }
                catch(Exception)
                {
                    //MessageBox.Show(exception.Message + "\n\n" + exception.StackTrace);
                }
            }
        }
    }
}