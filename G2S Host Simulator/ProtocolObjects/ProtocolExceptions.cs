using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace G2S_Host_Simulator.ProtocolObjects
{
    /// <summary>
    /// Custom exception for Class Not Found in protocol list
    /// </summary>
    public class ProtocolClassNotFoundException : Exception
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public ProtocolClassNotFoundException()
        { }

        /// <summary>
        /// Constructor.
        /// </summary>
        public ProtocolClassNotFoundException(string message) : base(message)
        { }

        /// <summary>
        /// Constructor.
        /// </summary>
        public ProtocolClassNotFoundException(string message, Exception inner)
            : base(message, inner)
        { }
    }

    /// <summary>
    /// Custom exception for Command Not Found in protocol class item
    /// </summary>
    public class ProtocolCommandNotFoundException : Exception
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public ProtocolCommandNotFoundException()
        { }

        /// <summary>
        /// Constructor.
        /// </summary>
        public ProtocolCommandNotFoundException(string message)
            : base(message)
        { }

        /// <summary>
        /// Constructor.
        /// </summary>
        public ProtocolCommandNotFoundException(string message, Exception inner)
            : base(message, inner)
        { }
    }

    /// <summary>
    /// Custom exception for error loading protocol classes
    /// </summary>
    public class ProtocolErrorLoadingClassesException : Exception
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public ProtocolErrorLoadingClassesException()
        { }

        /// <summary>
        /// Constructor.
        /// </summary>
        public ProtocolErrorLoadingClassesException(string message)
            : base(message)
        { }

        /// <summary>
        /// Constructor.
        /// </summary>
        public ProtocolErrorLoadingClassesException(string message, Exception inner)
            : base(message, inner)
        { }
    }
}
