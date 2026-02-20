using System;
using System.IO;


namespace G2S_Host_Simulator
{
    public class TranscriptLog
    {
        private string fileName;
        private string startPath;

        public TranscriptLog()
        {
            // Create file name based on date
            startPath = System.Windows.Forms.Application.StartupPath;
            fileName = Path.Combine(startPath, "logs", string.Format("{0:yyyy-MM-dd}.txt", DateTime.Now));

            // Compress logs older than today
            CompressOldLogs();

            // Delete logs older than 2 weeks
            DeleteOldLogs();
        }

        public void WriteTranscriptLog(string strLogText)
        {
            // Verify that we're still using the correct log file
            if (!fileName.Contains(string.Format("{0:yyyy-MM-dd}.txt", DateTime.Now)))
            {
                // Update fileName, compress yesterday's logs, and delete older logs
                fileName = Path.Combine(startPath, "logs", string.Format("{0:yyyy-MM-dd}.txt", DateTime.Now)); ;
                CompressOldLogs();
                DeleteOldLogs();
            }

            // Append G2S transaction to log file
            FileStream fs = File.Open(fileName, FileMode.Append, FileAccess.Write);
            StreamWriter log = new StreamWriter(fs, System.Text.Encoding.UTF8);
            
            log.WriteLine(strLogText);
            log.WriteLine();

            log.Close();
            log.Dispose();
            fs.Close();
            fs.Dispose();
        }

        /// <summary>
        /// Compress logs older than today
        /// </summary>
        private void CompressOldLogs()
        {
            if (!Directory.Exists(Path.Combine(startPath, "logs")))
                Directory.CreateDirectory(Path.Combine(startPath, "logs"));

            string[] files = Directory.GetFiles(Path.Combine(startPath, "logs"));

            zipFile zip = new zipFile();
            foreach (string file in files)
            {
                FileInfo fi = new FileInfo(file);
                if (fi.FullName != fileName && fi.Extension != ".gz")
                    zip.Compress(file);
            }
        }

        /// <summary>
        /// Delete logs older than 2 weeks
        /// </summary>
        private void DeleteOldLogs()
        {
            string[] files = Directory.GetFiles(Path.Combine(startPath, "logs"));
            foreach (string file in files)
            {
                FileInfo fi = new FileInfo(file);
                if (fi.CreationTime < DateTime.Now.AddDays(-14))
                    fi.Delete();
            }
        }
    }
}
