using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace G2S_Host_Simulator.ProtocolObjects
{
    using System;

    /// <summary>
    /// This class defines a list of ProtocolBase objects.
    /// </summary>
    /// <typeparam name="T">The ProtocolBase object.</typeparam>
    public class ProtocolList<T> : IList<T> where T : ProtocolBase
    {
        #region Public Fields

        /// <summary>
        /// Count of the list.
        /// </summary>
        public int Count { get; private set; }

        /// <summary>
        /// The IsReadOnly flag of the list.
        /// </summary>
        public bool IsReadOnly { get; private set; }

        #endregion Public Fields

        #region Private Fields

        /// <summary>
        /// Internal List structure of type T.
        /// </summary>
        private List<T> List = new List<T>();

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Default constructor.
        /// </summary>
        public ProtocolList()
        { }

        /// <summary>
        /// GetEnumerator() for the list.
        /// </summary>
        /// <returns>The enumerated list of items.</returns>
        public IEnumerator<T> GetEnumerator()
        {
            return List.GetEnumerator();
        }

        /// <summary>
        /// IEnumerable.GetEnumerator() for the list.
        /// </summary>
        /// <returns>The enumerated list of items.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return List.GetEnumerator();
        }

        /// <summary>
        /// Add an item to the list.
        /// </summary>
        /// <param name="item">The item of type T to add.</param>
        public void Add(T item)
        {
            List.Add(item);
        }

        /// <summary>
        /// Clear the list.
        /// </summary>
        public void Clear()
        {
            List.Clear();
        }

        /// <summary>
        /// Check if the list contains item.
        /// </summary>
        /// <param name="item">The item of type T to find.</param>
        /// <returns>Boolean if found.</returns>
        public bool Contains(T item)
        {
            return List.Contains(item);
        }

        /// <summary>
        /// Contains overload for name field searching.
        /// </summary>
        /// <param name="name">The name to search for.</param>
        /// <returns>Boolean result if any found.</returns>
        public bool Contains(string name)
        {
            return List.Any(i => i.Name == name);
        }

        /// <summary>
        /// Copy an array into the list at a specific index.
        /// </summary>
        /// <param name="array">The new array of objects to copy.</param>
        /// <param name="arrayIndex">The index at which the copied array should be inserted.</param>
        public void CopyTo(T[] array, int arrayIndex)
        {
            List.CopyTo(array, arrayIndex);
        }

        /// <summary>
        /// Remove an item from the list.
        /// </summary>
        /// <param name="item">The item of type T to remove.</param>
        /// <returns>Boolean result.</returns>
        public bool Remove(T item)
        {
            return List.Remove(item);
        }

        /// <summary>
        /// The index of an item in the list.
        /// </summary>
        /// <param name="item">The item of type T to find.</param>
        /// <returns>The index of the item.</returns>
        public int IndexOf(T item)
        {
            return List.IndexOf(item);
        }

        /// <summary>
        /// Insert an item at a specific index.
        /// </summary>
        /// <param name="index">The index at which to insert the item.</param>
        /// <param name="item">The item of type T to insert.</param>
        public void Insert(int index, T item)
        {
            List.Insert(index, item);
        }

        /// <summary>
        /// Remove the item at an index.
        /// </summary>
        /// <param name="index">The index at which to remove an item.</param>
        public void RemoveAt(int index)
        {
            List.RemoveAt(index);
        }
        
        /// <summary>
        /// Default behavior of the [] index operator.
        /// </summary>
        /// <param name="index">The index in the list.</param>
        /// <returns>The item of type T at that index.</returns>
        public T this[int index]
        {
            get { return List[index]; }
            set { List[index] = value; }
        }

        /// <summary>
        /// Override behavior of [] index operator to accept a string to find in the Name property of T.
        /// </summary>
        /// <param name="name">The string name value to find.</param>
        /// <returns>The item of type T with the matching Name property.</returns>
        public T this[string name]
        {
            get
            {
                int index = List.FindIndex(n => n.Name == name);
                // Item was found, return the item
                if(index > -1)
                {
                    return List[index];
                }

                // Item was not found, throw an exception
                // Throw custom exception for class not found
                if(GetType() == typeof(ProtocolClass))
                {
                    throw new ProtocolClassNotFoundException(String.Format("Class not found: {0}", name));
                }
                // Throw custom exception for request not found
                if(GetType() == typeof(ProtocolBase))
                {
                    throw new ProtocolCommandNotFoundException(string.Format("Command request not found: {0}", name));
                }
                // Throw custom exception for response not found
                if(GetType() == typeof(ProtocolResponse))
                {
                    throw new ProtocolCommandNotFoundException(string.Format("Command response not found: {0}", name));
                }
                return null;
            }
        }

        /// <summary>
        /// Determine if the list contains an EGM request of name "name"
        /// </summary>
        /// <param name="name">The name of the request command.</param>
        /// <returns>The ProtocolResponse object containing that request name 
        /// or a default ProtocolResponse object if not found.</returns>
        public ProtocolResponse ContainsEgmRequest(string name)
        {
            ProtocolResponse result = null;
            if(typeof(T) == typeof(ProtocolResponse))
            {
                result = List.Cast<ProtocolResponse>().FirstOrDefault(r => r.EgmRequest == name);
            }
            return result;
        }

        /// <summary>
        /// Determine if the list contains an EGM response of name "name"
        /// </summary>
        /// <param name="name">The name of the response command.</param>
        /// <returns>The ProtocolRequest object containing that response name 
        /// or a default ProtocolRequest object if not found.</returns>
        public ProtocolRequest ContainsEgmResponse(string name)
        {
            ProtocolRequest result = null;
            if(typeof(T) == typeof(ProtocolRequest))
            {
                result = List.Cast<ProtocolRequest>().FirstOrDefault(r => r.EgmResponse == name);
            }
            return result;
        }

        /// <summary>
        /// Sort the list based on the Name property of the items.
        /// </summary>
        public void Sort()
        {
            var list = List.OrderBy(n => n.Name);
            List.Clear();
            List.AddRange(list);
        }

        #endregion Public Methods
    }
}