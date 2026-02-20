using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace G2S_Host_Simulator {
    static class Program {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args) {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // whenever there's an unhandled exception in the application, add an entry to the event log
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(
                delegate(object sender, UnhandledExceptionEventArgs e) {
                    if (e.IsTerminating) {
                        object o = e.ExceptionObject;
                        System.Diagnostics.Debug.WriteLine(o.ToString());
                    }
                }
            );

            // show the disclaimer form; if the user accepts the term launch the application, otherwise terminate the program
            DisclaimerForm df = new DisclaimerForm();
            df.DontAgreeButton.Visible = true;
            df.AgreeButton.Visible = true;
            if (df.ShowDialog() == DialogResult.OK)
                Application.Run(new G2SHostSimMainForm());
            df.Close();
        }
    }
}