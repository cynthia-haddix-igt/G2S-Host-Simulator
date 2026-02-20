using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;

namespace G2S_Host_Simulator {
    public partial class ViewCertificateForm : Form {
        public ViewCertificateForm() {
            InitializeComponent();
            X509Store certStore = new X509Store(StoreName.My, StoreLocation.LocalMachine);
            certStore.Open(OpenFlags.ReadWrite);
            X509Certificate2Collection certCollection = certStore.Certificates.Find(
                X509FindType.FindByThumbprint, Properties.Settings.Default.certificateThumbprint, false);
            certStore.Close();

            X509Certificate2 cert = certCollection[0];

            CertificateListView.Items.Add(new ListViewItem(new string[] { "Subject", cert.Subject }));
            CertificateListView.Items.Add(new ListViewItem(new string[] { "Thumbprint", cert.Thumbprint}));
            CertificateListView.Items.Add(new ListViewItem(new string[] { "Serial Number", cert.SerialNumber}));
            CertificateListView.Items.Add(new ListViewItem(new string[] { "Not Before", cert.NotBefore.ToUniversalTime().ToString() + " UTC"}));
            CertificateListView.Items.Add(new ListViewItem(new string[] { "Not After", cert.NotAfter.ToUniversalTime().ToString() + " UTC"}));
        }
    }
}
