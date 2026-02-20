using System;
using System.Windows.Forms;

namespace G2S_Host_Simulator
{
    /// <summary>
    /// Class to generate an XML shell for a raw command.
    /// </summary>
    public partial class EditCommandForm : Form
    {
        #region Public Fields

        /// <summary>
        /// The format of the XML command.
        /// </summary>
        public string Format = string.Empty;

        /// <summary>
        /// Get the command text.
        /// </summary>
        public string Cmd
        {
            get { return CommandRichTextBox.Text; }
        }

        /// <summary>
        /// Get the message format.
        /// </summary>
        public string MessageFormat
        {
            get { return Format; }
        }

        #endregion Public Fields

        #region Private Fields

        /// <summary>
        /// The format of the date/time attribute.
        /// </summary>
        private string dateTimeFormat = "yyyy-MM-dd'T'HH:mm:ssZ";

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Constructor.
        /// </summary>
        public EditCommandForm() 
        {
            InitializeComponent();
        }

        /// <summary>
        /// Overloaded constructor.
        /// </summary>
        /// <param name="cmd"></param>
        public EditCommandForm(string cmd)
        {
            InitializeComponent();
            CommandRichTextBox.Text = cmd;
        }
        
        /// <summary>
        /// When the radio button is clicked, prepopulate the form with an XML message shell.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void radioButtonFormat_Click(object sender, EventArgs e)
        {
            string command;
            switch(((RadioButton)sender).Name)
            {
                case "radioButtonClassCommandXML":
                    {
                        command = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
                            "<g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\">\n" +
                            "   <g2s:g2sBody\n" +
                            "      g2s:hostId=\"\"\n" +
                            "      g2s:egmId=\"\"\n" +
                            "      g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\">\n" +
                            "      <g2s:class\n" +
                            "         g2s:deviceId=\"\"\n" +
                            "         g2s:dateTime=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\"\n" +
                            "         g2s:commandId=\"\"\n" +
                            "         g2s:sessionType=\"\"\n" +
                            "         g2s:sessionId=\"\"\n" +
                            "         g2s:sessionRetry=\"\"\n" +
                            "         g2s:sessionMore=\"\"\n" +
                            "         g2s:timeToLive=\"\" />\n" +
                            "         <g2s:command />\n" +
                            "   </g2s:g2sBody>\n" +
                            "</g2s:g2sMessage>";
                        break;
                    }
                case "radioButtonG2SAckSOAP":
                    {
                        string coreCommand = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                            "<g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\">" +
                            "<g2s:g2sAck g2s:hostId=\"1\" g2s:egmId=\"IGT_01234567\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\"/>" +
                            "</g2s:g2sMessage>";
                        command = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                            "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\"" +
                            " xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
                            "<SOAP-ENV:Body><g2sResponse xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\">" +
                            coreCommand.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                            "</g2sResponse>\n" +
                            "</SOAP-ENV:Body>\n" +
                            "</SOAP-ENV:Envelope>";
                        break;
                    }
                case "radioButtonClassCommandSOAP":
                    {
                        string coreCommand = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
                            "<g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\">\n" +
                            "   <g2s:g2sBody\n" +
                            "      g2s:hostId=\"\"\n" +
                            "      g2s:egmId=\"\"\n" +
                            "      g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\">\n" +
                            "      <g2s:class\n" +
                            "         g2s:deviceId=\"\"\n" +
                            "         g2s:dateTime=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\"\n" +
                            "         g2s:commandId=\"\"\n" +
                            "         g2s:sessionType=\"\"\n" +
                            "         g2s:sessionId=\"\"\n" +
                            "         g2s:sessionRetry=\"\"\n" +
                            "         g2s:sessionMore=\"\"\n" +
                            "         g2s:timeToLive=\"\" />\n" +
                            "         <g2s:command />\n" +
                            "   </g2s:g2sBody>\n" +
                            "</g2s:g2sMessage>";
                        command = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                            "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" " +
                            "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
                            "<SOAP-ENV:Body><g2sRequest xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\"><g2sRequest>" +
                            coreCommand.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                            "</g2sRequest><g2sEgmId>" + "IGT_01234567" + "</g2sEgmId>" +
                            "<g2sHostId>" + "1" + "</g2sHostId></g2sRequest></SOAP-ENV:Body></SOAP-ENV:Envelope>";
                        break;
                    }
                default:
                    {
                        command = string.Empty;
                        break;
                    }
            }
            Format = ((RadioButton)sender).Name;
            CommandRichTextBox.Text = command;
        }

        #endregion Public Methods
    }
}