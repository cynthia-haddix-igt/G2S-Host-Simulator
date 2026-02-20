using System;
using System.Xml;

namespace G2S_Host_Simulator {
    class Helper {
        /// <summary>
        /// Adds a G2S element to the indicated parent node.
        /// </summary>
        /// <param name="tagName">Element name.</param>
        /// <param name="parent">Parent XML node.</param>
        /// <returns>The XML node containing the added G2S element.</returns>
        public static XmlNode AddG2SElement(string tagName, XmlNode parent) {
            return AddElement("g2s", "http://www.gamingstandards.com/g2s/schemas/v1.0.3", tagName, parent);
        }

        /// <summary>
        /// Adds a G2S attribute to the indicated parent node.
        /// </summary>
        /// <param name="attributeName">Attribute name.</param>
        /// <param name="attributeValue">Attribute value.</param>
        /// <param name="parent">Parent XML node.</param>
        /// <returns>The XML node containing the added G2S attribute.</returns>
        public static XmlNode AddG2SAttribute(string attributeName, string attributeValue, XmlNode parent) {
            return AddAttribute("g2s", "http://www.gamingstandards.com/g2s/schemas/v1.0.3", attributeName, attributeValue, parent);
                }

        /// <summary>
        /// Adds the indicated element to the indicated parent node, and sets the element's namespace.
        /// </summary>
        /// <param name="nameSpace">Namespace of the element node.</param>
        /// <param name="version">Namespace version.</param>
        /// <param name="tagName">Element name.</param>
        /// <param name="parent">Parent XML node.</param>
        /// <returns>The newly created element node.</returns>
        public static XmlNode AddElement(string nameSpace, string version, string tagName, XmlNode parent) {
            XmlNode node = parent.OwnerDocument.CreateElement(nameSpace, tagName, version);
            parent.AppendChild(node);
            return node;
        }

        /// <summary>
        /// Adds the indicated attribute to the indicated parent node, and sets the attribute's value and namespace.
        /// </summary>
        /// <param name="nameSpace">Namespace of the attribute node.</param>
        /// <param name="version">Namespace version.</param>
        /// <param name="attributeName">Attribute name.</param>
        /// <param name="attributeValue">Attribute value.</param>
        /// <param name="parent">Parent XML node.</param>
        /// <returns>The newly created attribute node.</returns>
        public static XmlNode AddAttribute(string nameSpace, string version, string attributeName, string attributeValue, XmlNode parent) {
            XmlAttribute attribute;
            attribute = parent.OwnerDocument.CreateAttribute(nameSpace, attributeName, version);
            attribute.Value = attributeValue;
            parent.Attributes.Append(attribute);
            return attribute;
        }
    }
}
