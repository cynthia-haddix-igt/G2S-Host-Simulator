namespace G2S_Host_Simulator.ProtocolObjects
{
    using System;

    /// <summary>
    /// Basic properties for stored protocol information.
    /// </summary>
    public class ProtocolBase : IComparable<ProtocolBase>
    {
        /// <summary>
        /// The Name of the protocol object.
        /// </summary>
        public string Name;

        /// <summary>
        /// The namespace of the protocol object.
        /// </summary>
        public string Namespace;

        /// <summary>
        /// The schema file name of the protocol object.
        /// </summary>
        public string SchemaFile;

        /// <summary>
        /// Boolean value if the object should be shown in filter transactions.
        /// </summary>
        public bool ShowInFilter;

        /// <summary>
        /// The schema mode enum value. 0 is the default value.
        /// </summary>
        public SchemaMode SchemaMode = SchemaMode.Default;
        
        /// <summary>
        /// Compare string values.
        /// </summary>
        /// <param name="other">The string to compare to.</param>
        /// <returns>Boolean result of the comparison.</returns>
        public int CompareTo(ProtocolBase other)
        {
            return String.Compare(other.Name, this.Name);
        }
    }
}
