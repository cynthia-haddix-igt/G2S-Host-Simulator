using System;
using System.IO;

namespace G2S_Host_Simulator
{
    /// <summary>
    /// Static class to log information.
    /// </summary>
    public static class Logger
    {
        /// <summary>
        /// Path to log files.
        /// </summary>
        private const string LogPath = @"\\engfile6\Transfer\PublicDrop\G2S_Host_Simulator\Logs\";

        /// <summary>
        /// Log a message to the log file.
        /// </summary>
        /// <param name="logMessage">The message to log.</param>
        /// <param name="newline">Preceed the log message with a newline.</param>
        /// <param name="threadId">The thread id.</param>
        public static void Log(string logMessage, bool newline = false, int threadId = -1)
        {
            // Log file name is [date].txt
            var filePath = Path.Combine(LogPath, DateTime.Now.ToString("yyyyMMdd") + ".txt");

            // Add the message to the log file.
            using(var w = File.AppendText(filePath))
            {
                if(newline)
                {
                    w.WriteLine(" ");
                }
                var title = DateTime.Now.ToString();
                if(threadId > -1)
                {
                    title += " (" + threadId + ")";
                }
                w.WriteLine(title);
                w.WriteLine("  " + logMessage);
            }
        }
    }
}
