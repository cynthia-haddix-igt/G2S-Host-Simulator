namespace G2S_Host_Simulator.ProtocolObjects
{
    /// <summary>
    /// Class object for protocol responses.
    /// </summary>
    public class ProtocolResponse : ProtocolBase
    {
        /// <summary>
        /// The name of the request command.
        /// </summary>
        public string EgmRequest;

        /// <summary>
        /// The name of the response command.
        /// </summary>
        public bool SendResponse;

        /// <summary>
        /// Show the request in filtered transactions.
        /// </summary>
        public bool ShowInFilterRequest;

        /// <summary>
        /// The XML value of the response.
        /// </summary>
        public string ResponseXml;
    }
}