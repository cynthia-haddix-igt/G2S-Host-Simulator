using System;
using System.Windows.Forms;

namespace G2S_Host_Simulator
{
    /// <summary>
    /// Queue Item class for the queue list
    /// </summary>
    public class QueueItem
    {
        // Testing Comment for TFS
        public int commandId { get; set; }
        public int sessionId { get; set; }
        public string command { get; set; }

        public QueueItem()
        {
            commandId = 0;
            sessionId = 0;
        }
    }



    /// <summary>
    /// class QueueSize for host inbound queue size popup
    /// </summary>
    public static class QueueSize
    {
        /// <summary>
        /// Create and show the host inbound queue size prompt
        /// </summary>
        /// <param name="queue">Current host inbound queue size</param>
        /// <returns></returns>
        public static string ShowDialog(int queue)
        {
            Form prompt = new Form();
            int xint = -1;
            prompt.Width = 375;
            prompt.Height = 125;
            prompt.Text = "Host Inbound Message Queue";
            Label textLabel1 = new Label() { Left = 20, Top = 20, AutoSize = true, Text = "Enter the size of the host inbound message queue size" };
            Label textLabel2 = new Label() { Left = 20, Top = 50, AutoSize = true, Text = "[0-1000], 0 for no limit" };
            TextBox textBox = new TextBox() { Left = 140, Top = 47, Width = 50, Text = queue.ToString() };
            Button confirmation = new Button() { Text = "Ok", Left = 200, Top = 46, Width = 50 };
            Button cancel = new Button() { Text = "Cancel", Left = 260, Top = 46, Width = 70 };
            confirmation.Click += (sender, e) => { prompt.Close(); };
            cancel.Click += (sender, e) => { textBox.Text = queue.ToString(); prompt.Close(); };
            confirmation.Enabled = (queue >= 0 && queue <= 1000);
            textBox.TextChanged += (sender, e) => { if (int.TryParse(textBox.Text, out xint) && xint >= 0 && xint <= 1000) { confirmation.Enabled = true; } else { confirmation.Enabled = false; } };
            prompt.AcceptButton = confirmation;
            prompt.CancelButton = cancel;
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancel);
            prompt.Controls.Add(textLabel1);
            prompt.Controls.Add(textLabel2);
            prompt.Controls.Add(textBox);
            prompt.StartPosition = FormStartPosition.CenterParent;
            prompt.ShowDialog();
            return textBox.Text;
        }
    }
}
