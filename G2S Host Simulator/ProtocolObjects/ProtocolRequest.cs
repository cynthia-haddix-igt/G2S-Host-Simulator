namespace G2S_Host_Simulator.ProtocolObjects
{
    /// <summary>
    /// Class object for protocol responses.
    /// </summary>
    public class ProtocolRequest : ProtocolBase
    {
        /// <summary>
        /// The name of the response command.
        /// </summary>
        public string EgmResponse;

        /// <summary>
        /// Show the request in filtered transactions.
        /// </summary>
        public bool ShowInFilterResponse;
    }
}