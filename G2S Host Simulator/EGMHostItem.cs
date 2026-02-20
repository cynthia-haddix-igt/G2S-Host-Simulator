using System;
using System.Collections.Generic;
using System.Linq;

namespace G2S_Host_Simulator
{
    public class EgmHostItem : IDisposable
    {
        #region Public Fields

        /// <summary>
        /// The host object.
        /// </summary>
        public Host Host;

        /// <summary>
        /// EGM ID.
        /// </summary>
        public string EgmId { get; private set; }

        /// <summary>
        /// EGM IP.
        /// </summary>
        public string EgmIp { get; private set; }

        /// <summary>
        /// Host ID.
        /// </summary>
        public string HostId { get; private set; }

        /// <summary>
        /// DateTime the EGM connected.
        /// </summary>
        public string DateConnected { get; private set; }

        #endregion Public Fields

        #region Private Fields

        /// <summary>
        /// List of transaction messages.
        /// </summary>
        private List<G2SMessageList> messages;

        /// <summary>
        /// List of event messages.
        /// </summary>
        private List<G2SMessageList> events;

        /// <summary>
        /// List of error messages.
        /// </summary>
        private List<G2SMessageList> errors;

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Create new EGM connection
        /// </summary>
        /// <param name="egmId">EGM ID</param>
        /// <param name="egmIp">EGM IP</param>
        /// <param name="hostId">Host ID</param>
        /// <param name="connDate">Connection Date</param>
        /// <param name="hostRef">Reference to host object</param>
        public EgmHostItem(string egmId, string egmIp, string hostId, string connDate, ref Host hostRef)
        {
            EgmId = egmId;
            EgmIp = egmIp;
            HostId = hostId;
            DateConnected = connDate;
            Host = hostRef;
            messages = new List<G2SMessageList>();
            events = new List<G2SMessageList>();
            errors = new List<G2SMessageList>();
        }

        /// <summary>
        /// Clear objects and release memory
        /// </summary>
        public void Dispose()
        {
            if (Host != null)
            {
                Host.Dispose();
            }
            messages.Clear();
            events.Clear();
            errors.Clear();
        }

        /// <summary>
        /// Check if there are any messages.
        /// </summary>
        /// <returns>Boolean result if there are messages.</returns>
        public bool AnyMessages()
        {
            return messages.Any();
        }

        /// <summary>
        /// Add message to requested message window pane
        /// </summary>
        /// <param name="msgPane">LVName.G2S, LVName.Events, LVName.Errors.</param>
        /// <param name="lvi">ListViewItem to be added.</param>
        /// <param name="msg">The message to add to the list.</param>
        public int AddMessage(LvName msgPane, System.Windows.Forms.ListViewItem lvi, string msg)
        {
            var size = 0;
            switch (msgPane)
            {
                case LvName.Events:
                    events.Add(new G2SMessageList(lvi, msg));
                    break;
                case LvName.Errors:
                    errors.Add(new G2SMessageList(lvi, msg));
                    break;
                default: //LVName.G2S
                    messages.Add(new G2SMessageList(lvi, msg));
                    size = messages.Last().MsgSize;
                    break;
            }
            return size;
        }
        
        /// <summary>
        /// Remove all messsages from selected window pane
        /// </summary>
        /// <param name="msgPane">LVName.G2S, LVName.Events, LVName.Errors</param>
        public void RemoveMessage(LvName msgPane)
        {
            switch (msgPane)
            {
                case LvName.Events:
                    events.Clear();
                    events.TrimExcess();
                    break;
                case LvName.Errors:
                    errors.Clear();
                    errors.TrimExcess();
                    break;
                default: //LVName.G2S
                    messages.Clear();
                    messages.TrimExcess();
                    break;
            }
        }

        /// <summary>
        /// Public method to remove selected message from selected window pane
        /// </summary>
        /// <param name="msgPane">LVName.G2S, LVName.Events, LVName.Errors</param>
        /// <param name="lvi">Message(s) to be removed</param>
        public void RemoveMessage(LvName msgPane, System.Windows.Forms.ListViewItem lvi)
        {
            switch (msgPane)
            {
                case LvName.Events:
                    RemoveSingleMessage(events, lvi);
                    break;
                case LvName.Errors:
                    RemoveSingleMessage(errors, lvi);
                    break;
                default: //LVName.G2S
                    RemoveSingleMessage(messages, lvi);
                    break;
            }
        }

        /// <summary>
        /// Public method to remove range of messages from selected window pane
        /// </summary>
        /// <param name="msgPane">LVName.G2S, LVName.Events, LVName.Errors</param>
        /// <param name="start">Index to start message removal</param>
        /// <param name="count">Number of messages to remove</param>
        public void RemoveMessage(LvName msgPane, int start, int count)
        {
            switch(msgPane)
            {
                case LvName.Events:
                    RemoveAllMessages(events, start, count);
                    break;
                case LvName.Errors:
                    RemoveAllMessages(errors, start, count);
                    break;
                default: //LVName.G2S
                    RemoveAllMessages(messages, start, count);
                    break;
            }
        }

        /// <summary>
        /// Return the list of requested messages
        /// </summary>
        /// <param name="msgPane">LVName.G2S, LVName.Events, LVName.Errors</param>
        /// <returns>list of requested messages</returns>
        public List<System.Windows.Forms.ListViewItem> GetAllMesssages(LvName msgPane)
        {
            var allMessages = new List<System.Windows.Forms.ListViewItem>();
            switch(msgPane)
            {
                case LvName.Events:
                    allMessages.AddRange(events.Select(msg => msg.G2SListViewItem));
                    break;
                case LvName.Errors:
                    allMessages.AddRange(errors.Select(msg => msg.G2SListViewItem));
                    break;
                default: //LVName.G2S
                    allMessages.AddRange(messages.Select(msg => msg.G2SListViewItem));
                    break;
            }
            return allMessages;
        }

        /// <summary>
        /// Public method to get the XML message associated with ListViewItem
        /// </summary>
        /// <param name="msgPane">The selected window pane</param>
        /// <param name="lvi">The ListViewItem for which the message is needed</param>
        /// <returns>The Xml string message associated with the list item</returns>
        public string GetTag(LvName msgPane, System.Windows.Forms.ListViewItem lvi)
        {
            switch(msgPane)
            {
                case LvName.Events:
                    return getXmlMessage(events, lvi);
                case LvName.Errors:
                    return getXmlMessage(errors, lvi);
                default: //LVName.G2S
                    return getXmlMessage(messages, lvi);
            }
        }

        /// <summary>
        /// Get the size in bytes of a message.
        /// </summary>
        /// <param name="lvi">The ListViewItem of the message.</param>
        /// <returns>The size in bytes of the message.</returns>
        public int GetMessageSize(System.Windows.Forms.ListViewItem lvi)
        {
            var size = 0;

            G2SMessageList result = messages.Find(item => item.G2SListViewItem == lvi);
            if(result != null)
            {
                size = result.MsgSize;
            }

            return size;
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Private method to remove a single message from the selected window pane
        /// </summary>
        /// <param name="list">The list object for the window pane</param>
        /// <param name="lvi">The message to remove</param>
        private static void RemoveSingleMessage(List<G2SMessageList> list, System.Windows.Forms.ListViewItem lvi)
        {
            G2SMessageList result = list.Find(item => item.G2SListViewItem == lvi);
            if (result != null)
            {
                list.Remove(result);
                result.Clear();
            }
        }
        
        /// <summary>
        /// Private method to remove selected messages from the window pane
        /// </summary>
        /// <param name="list">The List of ListViewItems</param>
        /// <param name="start">The start index</param>
        /// <param name="count">The number of messages to remove</param>
        private static void RemoveAllMessages(List<G2SMessageList> list, int start, int count)
        {
            foreach(var item in list.GetRange(start, count))
            {
                item.Clear();
            }
            list.RemoveRange(start, count);
        }
        
        /// <summary>
        /// Private method to find the XML message for a specific ListViewItem
        /// </summary>
        /// <param name="list">The List of ListViewItems for the selected window pane</param>
        /// <param name="lvi">The ListViewItem for which the message is needed</param>
        /// <returns>The Xml string message associated with the list item</returns>
        private string getXmlMessage(List<G2SMessageList> list, System.Windows.Forms.ListViewItem lvi)
        {
            var result = "";
            // Loop through each message
            foreach(var g2SMessage in list)
            {
                var same = false;
                // Continue if the subitem counts are the same
                if(g2SMessage.G2SListViewItem.SubItems.Count == lvi.SubItems.Count)
                {
                    // Loop through the subitems
                    for(var j = 0; j < g2SMessage.G2SListViewItem.SubItems.Count; j++)
                    {
                        // Check if the subitems are the same
                        same = (g2SMessage.G2SListViewItem.SubItems[j].Text == lvi.SubItems[j].Text);
                        // If differing subitems are found, exit the current loop
                        if(!same)
                        {
                            j = g2SMessage.G2SListViewItem.SubItems.Count;
                        }
                    }
                }
                // If subitems are the same
                if(same)
                {
                    // Save the message XML
                    result = g2SMessage.G2SXmlMessage;
                    break;
                }
            }
            // The message wasn't found; create an error message
            if(result == "")
            {
                result = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>"
                         + "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" "
                         + "xmlns:SOAP-ENC=\"http://schemas.xmlsoap.org/soap/encoding/\" "
                         + "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" "
                         + "xmlns:g2s=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\">"
                         + "<SOAP-ENV:Body><g2s:g2sRequest><g2s:g2sRequest>&lt;?xml version=\"1.0\" encoding=\"UTF-8\"?&gt;"
                         + "&lt;g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"&gt;&lt;g2s:g2sBody&gt;"
                         + "&lt;g2s:error/&gt;Error: Message Not Found&lt;/g2s:error&gt;&lt;/g2s:error&gt;"
                         + "&lt;/g2s:g2sBody&gt;&lt;/g2s:g2sMessage&gt;</g2s:g2sRequest><g2s:g2sEgmId /><g2s:g2sHostId />"
                         + "</g2s:g2sRequest></SOAP-ENV:Body></SOAP-ENV:Envelope>";
            }
            return result;
        }

        #endregion Private Methods

        #region Helper Classes

        /// <summary>
        /// Struct of G2S messages - ListViewItem and string message
        /// </summary>
        public class G2SMessageList
        {
            /// <summary>
            /// ListViewItem for the message.
            /// </summary>
            public System.Windows.Forms.ListViewItem G2SListViewItem;

            /// <summary>
            /// Xml string of the message.
            /// </summary>
            public string G2SXmlMessage;

            /// <summary>
            /// The size of the message.
            /// </summary>
            public int MsgSize;

            /// <summary>
            /// Constructor.
            /// </summary>
            /// <param name="lvi">The ListViewItem of the message.</param>
            /// <param name="msg">The XML string of the message.</param>
            public G2SMessageList(System.Windows.Forms.ListViewItem lvi, string msg)
            {
                G2SListViewItem = lvi;
                G2SXmlMessage = msg;
                MsgSize = msg.Length * sizeof(Char);
            }

            /// <summary>
            /// Clear the message item.
            /// </summary>
            public void Clear()
            {
                G2SListViewItem = null;
                G2SXmlMessage = string.Empty;
            }
        }

        #endregion Helper Classes
    }
}
