using System.Collections.Generic;
using System.Linq;

namespace G2S_Host_Simulator.ProtocolObjects
{
    /// <summary>
    /// Protocol class object.
    /// </summary>
    public class ProtocolClass : ProtocolBase
    {
        #region Public Fields

        /// <summary>
        /// Boolean value if the class is shown as supported in the simulator.
        /// </summary>
        public bool Supported;

        /// <summary>
        /// The list of namespace prefixes and declarations used in the class.
        /// </summary>
        public Dictionary<string, string> NamespaceList;

        /// <summary>
        /// Boolean value if responses are sent for the class.
        /// </summary>
        public bool SendResponses;

        /// <summary>
        /// Boolean value if the device is a host owned device.
        /// </summary>
        public bool HostOwnedDevice;

        /// <summary>
        /// The list of requests implemented for the class.
        /// </summary>
        public ProtocolList<ProtocolRequest> Requests;

        /// <summary>
        /// The list of responses implemented for the class.
        /// </summary>
        public ProtocolList<ProtocolResponse> Responses;

        /// <summary>
        /// The list of known events for the class.
        /// </summary>
        public List<ProtocolEvent> Events;

        /// <summary>
        /// The list of known errors for the class.
        /// </summary>
        public List<ProtocolError> Errors;

        /// <summary>
        /// The XML for a class heartbeat, if available.
        /// </summary>
        public string Heartbeat;

        /// <summary>
        /// Boolean flag if the class was changed and needs to be saved.
        /// </summary>
        public bool ClassChanged;

        #endregion Public Fields

        #region Public Methods

        /// <summary>
        /// Constructor.
        /// </summary>
        public ProtocolClass()
        {
            // Initialize all lists.
            NamespaceList = new Dictionary<string, string>();
            Requests = new ProtocolList<ProtocolRequest>();
            Responses = new ProtocolList<ProtocolResponse>();
            Events = new List<ProtocolEvent>();
            Errors = new List<ProtocolError>();
            ClassChanged = false;
        }

        /// <summary>
        /// Check if class name, namespace, and schema file are known.
        /// </summary>
        /// <returns>Boolean value if the class has basic information.</returns>
        public bool IsEmpty()
        {
            bool result = string.IsNullOrEmpty(Name)
                          && string.IsNullOrEmpty(Namespace)
                          && string.IsNullOrEmpty(SchemaFile);
            return result;
        }

        /// <summary>
        /// Sort the lists within the class alphabetically by name.
        /// </summary>
        public void Sort()
        {
            Requests.Sort();
            Responses.Sort();
            Errors = Errors.OrderBy(e => e.Name).ToList();
            Events = Events.OrderBy(e => e.Name).ToList();
        }

        /// <summary>
        /// Check if there are any requests supported.
        /// </summary>
        /// <returns>Boolean value if any requests are supported.</returns>
        public bool HasRequests()
        {
            return Requests.Any();
        }
        
        /// <summary>
        /// Check if there are any respones supported.
        /// </summary>
        /// <returns>Boolean value if any responses are supported.</returns>
        public bool HasResponses()
        {
            return Responses.Any();
        }

        /// <summary>
        /// Check if there are any events are known.
        /// </summary>
        /// <returns>Boolean value if any events are known.</returns>
        public bool HasEvents()
        {
            return Events.Any();
        }

        /// <summary>
        /// Check if there are any errors are knownw.
        /// </summary>
        /// <returns>Boolean value if any errors are known.</returns>
        public bool HasErrors()
        {
            return Errors.Any();
        }

        /// <summary>
        /// Check if there are a host heartbeat is known.
        /// </summary>
        /// <returns>Boolean value if a host heartbeat is known.</returns>
        public bool HasHeartbeat()
        {
            return !string.IsNullOrEmpty(Heartbeat);
        }

        /// <summary>
        /// Get the event text for an eventCode
        /// </summary>
        /// <param name="eventCode">The event code.</param>
        /// <returns>The event text.</returns>
        public ProtocolEvent GetEvent(string eventCode)
        {
            int index = Events.FindIndex(e => e.Name == eventCode);
            return (index > -1) ? Events[index] : null;
        }

        /// <summary>
        /// Override the error list indexer to search by name.
        /// </summary>
        /// <param name="name">The error code.</param>
        /// <returns>The ProtocolError object.</returns>
        public ProtocolError GetError(string name)
        {
            int index = Errors.FindIndex(n => n.Name == name);
            return (index > -1) ? Errors[index] : null;
        }

        #endregion Public Methods
    }
}