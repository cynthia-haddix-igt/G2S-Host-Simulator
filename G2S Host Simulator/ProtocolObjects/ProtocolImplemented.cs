using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace G2S_Host_Simulator.ProtocolObjects
{
    /// <summary>
    /// Enum list of schema modes.
    /// </summary>
    public enum SchemaMode
    {
        /// <summary>
        /// The normal mode of schemas and commands.
        /// </summary>
        Default,
        /// <summary>
        /// Classes and commands that only apply to domestic.
        /// </summary>
        Domestic,
        /// <summary>
        /// Special Italy version of the schemas.
        /// </summary>
        Italy
    }

    /// <summary>
    /// Singleton class to load all supported G2S classes, responses, requests, error codes, 
    /// event codes, and host heartbeat.
    /// </summary>
    public sealed class ProtocolImplemented : IEnumerable
    {
        #region Public Fields

        /// <summary>
        /// Get the instance of the class.
        /// </summary>
        public static ProtocolImplemented Instance
        {
            get
            {
                // Threadsafe lock without deadlock.
                lock(LOCK)
                {
                    return LocalInstance;
                }
            }
        }

        /// <summary>
        /// List of supported classes.
        /// </summary>
        public List<ProtocolClass> ClassList;

        /// <summary>
        /// Protocol class that contains data for references to "All" or class not specified (G2S_MSX* and G2S_APX*).
        /// </summary>
        public ProtocolClass All;

        /// <summary>
        /// List of known namespace prefixes.
        /// </summary>
        public List<string> NamespacePrefixes;

        /// <summary>
        /// The current schema mode of the simulator.
        /// </summary>
        public SchemaMode SchemaMode;

        /// <summary>
        /// The path to the schemas in the current mode.
        /// </summary>
        public string SchemaPath
        {
            get
            {
                return Path.Combine(Application.StartupPath,
                    SchemaMode == SchemaMode.Italy ? "schemasItaly" : "schemas");
            }
        }

        #endregion Public Fields

        #region Private Fields

        /// <summary>
        /// Object to lock to prevent multiple instances and threading issues.
        /// </summary>
        private static Object LOCK = new Object();

        /// <summary>
        /// Local instance of the singleton.
        /// </summary>
        private static readonly ProtocolImplemented LocalInstance = new ProtocolImplemented();

        /// <summary>
        /// Directory path of the supported class files.
        /// </summary>
        private readonly string classDataPath = Path.Combine(Application.StartupPath, "ClassData");

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Constructor.
        /// </summary>
        static ProtocolImplemented()
        {
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        private ProtocolImplemented()
        {
            ClassList = new List<ProtocolClass>();
            All = new ProtocolClass();
            NamespacePrefixes = new List<string>();
            SchemaMode = SchemaMode.Domestic;
        }

        /// <summary>
        /// Overload list index to check for Name property in the current or default schema mode.
        /// </summary>
        /// <param name="name">The name of the class to find.</param>
        /// <returns>The class object.</returns>
        public ProtocolClass this[string name]
        {
            get
            {
                try
                {
                    // Return the Class item if found
                    return ClassList[ClassList.FindIndex(c => c.Name == name && (c.SchemaMode == SchemaMode || c.SchemaMode == SchemaMode.Default))];
                }
                catch(Exception e)
                {
                    // Throw a custom exception if it wasn't
                    throw new ProtocolClassNotFoundException(String.Format("Class was not found: {0}", name), e);
                }
            }
        }

        /// <summary>
        /// GetEnumerator() for the list.
        /// </summary>
        /// <returns>The enumerated list of items.</returns>
        public IEnumerator GetEnumerator()
        {
            return ClassList.GetEnumerator();
        }

        /// <summary>
        /// IEnumerable.GetEnumerator() for the list.
        /// </summary>
        /// <returns>The enumerated list of items.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return ClassList.GetEnumerator();
        }

        /// <summary>
        /// Check if the class list contains a class named "name" in the current schema mode.
        /// </summary>
        /// <param name="name">The name of the class.</param>
        /// <returns>Boolean result.</returns>
        public bool ContainsKey(string name)
        {
            return ClassList.Any(c => c.Name == name && (c.SchemaMode == SchemaMode || c.SchemaMode == SchemaMode.Default));
        }

        /// <summary>
        /// Get list of classes, namespace prefixes, and schema file names for XmlSchemaDoc.dll.
        /// </summary>
        /// <returns>Array of [ClassName, ClassNsPrefix, ClassSchemaFile].</returns>
        public string[][] GetListToLoadSchemas()
        {
            return ClassList.Where(c => c.SchemaMode == SchemaMode || c.SchemaMode == SchemaMode.Default)
                .Select(c => new[] {c.Name, c.Namespace, c.SchemaFile}).ToArray();
        }

        /// <summary>
        /// Get the list of classes in the current schema mode and in the default schema.
        /// </summary>
        /// <returns></returns>
        public List<ProtocolClass> ClassesInCurrentMode()
        {
            return ClassList.Where(c => c.SchemaMode == SchemaMode || c.SchemaMode == SchemaMode.Default).OrderBy(c => c.Name).ToList();
        }

        /// <summary>
        /// Get a list of requests for the specified class that are in the current or default schema mode.
        /// </summary>
        /// <param name="classname">The name of the class.</param>
        /// <returns>The list of requests in the current or default schema mode.</returns>
        public List<ProtocolRequest> RequestsInCurrentMode(string classname)
        {
            var requests = new List<ProtocolRequest>();
            if(ContainsKey(classname))
            {
                requests.AddRange(this[classname].Requests.Where(r => r.SchemaMode == SchemaMode || r.SchemaMode == SchemaMode.Default));
            }
            return requests;
        }

        /// <summary>
        /// Get a list of responses for the specified class that are in the current or default schema mode.
        /// </summary>
        /// <param name="classname">The name of the class.</param>
        /// <returns>The list of responses in the current or default schema mode.</returns>
        public List<ProtocolResponse> ResponsesInCurrentMode(string classname)
        {
            var requests = new List<ProtocolResponse>();
            if(ContainsKey(classname))
            {
                requests.AddRange(this[classname].Responses.Where(r => r.SchemaMode == SchemaMode || r.SchemaMode == SchemaMode.Default));
            }
            return requests;
        }

        /// <summary>
        /// Get all class heartbeat commands for the current schema mode.
        /// </summary>
        /// <returns>An array of heartbeats for the current schema mode.</returns>
        public string[] HeartbeatsInCurrentMode()
        {
            var heartbeats = new List<string>();
            foreach(var cls in ClassList.Where(cls => (cls.SchemaMode == SchemaMode || cls.SchemaMode == SchemaMode.Default) && cls.HasHeartbeat()))
            {
                var result = String.Format("<{0}:{1}>{2}</{0}:{1}>", cls.Namespace, cls.Name, cls.Heartbeat);
                foreach(var ns in this[cls.Name].NamespaceList)
                {
                    if(result.Contains(ns.Key + ":"))
                    {
                        var index = result.IndexOf('>');
                        if(index > 0 && result.Substring(index - 1, 1) == "/")
                        {
                            index--;
                        }
                        result = result.Insert(index, String.Format(" xmlns:{0}=\"{1}\"", ns.Key, ns.Value));
                    }
                }
                heartbeats.Add(result);
            }
            return heartbeats.ToArray();
        }

        /// <summary>
        /// Return a list of all namespace declarations in loaded classes.
        /// </summary>
        /// <returns>A dictionary of namespace prefixes and declarations.</returns>
        public Dictionary<string, string> GetNamespaceDeclarations()
        {
            var result = new Dictionary<string, string>();
            foreach(var cls in ClassesInCurrentMode())
            {
                foreach(var nsList in cls.NamespaceList)
                {
                    if (!result.ContainsKey(nsList.Key))
                    {
                        result.Add(nsList.Key, nsList.Value);
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Get the names of host owned devices.
        /// </summary>
        /// <param name="prefix">Boolean value if the result should include prefixes on the class names.</param>
        /// <returns>An array of the names of host owned devices.</returns>
        public string[] GetHostOwnedDevices(bool prefix)
        {
            var result = prefix 
                ? ClassesInCurrentMode().Where(cls => cls.HostOwnedDevice).Select(cls => String.Format("{0}_{1}", cls.Namespace.Substring(0,3).ToUpper(), cls.Name)).ToArray() 
                : ClassesInCurrentMode().Where(cls => cls.HostOwnedDevice).Select(cls => cls.Name).ToArray();
            return result;
        }

        /// <summary>
        /// Load supported classes from classDataPath.
        /// </summary>
        /// <returns>Result code.</returns>
        public void LoadSupportedClasses()
        {
            // Throw an exception if the directory of classes does not exist.
            if(!Directory.Exists(classDataPath))
            {
                throw new ProtocolErrorLoadingClassesException(
                    String.Format("The directory of classes does not exist: {0}", classDataPath));
            }

            // Loop through each file in the directory
            foreach(var file in Directory.GetFiles(classDataPath))
            {
                // Only read .xml files and ignore any files starting with an underscore
                if(!file.Substring(file.LastIndexOf('\\') + 1).StartsWith("_") 
                    && file.EndsWith(".xml"))
                {
                    var clsItem = DeserializeClass(file);
                    if(clsItem != null && !clsItem.IsEmpty())
                    {
                        ClassList.Add(clsItem);
                    }
                }
                // Get the values from _all.xml that apply to all classes
                else if(file.Substring(file.LastIndexOf('\\') + 1) == "_all.xml")
                {
                    All = DeserializeClass(file);
                }
            }

            if(ClassList.Count > 0)
            {
                // Sort the lists alphabetically by name
                ClassList.Sort();
                ClassList = ClassList.OrderBy(c => c.Name).ToList();
            }

            // Get a unique list of namespace prefixes
            foreach(var cls in ClassList)
            {
                foreach(var ns in cls.NamespaceList.Where(ns => !NamespacePrefixes.Contains(ns.Key)))
                {
                    NamespacePrefixes.Add(ns.Key);
                }
            }

            // Special cases - EGM uses a different namespace prefix
            var specialCaseNs = new[] {"gtkSt"};
            foreach(var ns in specialCaseNs.Where(ns => !NamespacePrefixes.Contains(ns)))
            {
                NamespacePrefixes.Add(ns);
            }

            NamespacePrefixes.Sort();
        }

        /// <summary>
        /// Save the ClassList objects to their respective XML documents.
        /// </summary>
        /// <param name="saveChangedOnly">Flag if only classes with ClassChanged=true should be saved.</param>
        public void SaveClassXml(bool saveChangedOnly)
        {
            foreach(var cls in ClassList)
            {
                if(saveChangedOnly && cls.ClassChanged)
                {
                    SerializeClass(cls);
                    cls.ClassChanged = false;
                }
                else if (!saveChangedOnly)
                {
                    SerializeClass(cls);
                }
            }
            // Save the generic "all" class
            if(All.ClassChanged)
            {
                SerializeClass(All);
            }
        }

        /// <summary>
        /// Create a new xml class file.
        /// </summary>
        /// <param name="newClass">The new ProtocolClass object.</param>
        /// <param name="overwrite">Boolean flag to overwrite existing class of the same name.</param>
        /// <returns>Boolean result.</returns>
        public bool SaveNewClassXml(ProtocolClass newClass, bool overwrite)
        {
            // Create an XML file for the new class.
            SerializeClass(newClass);
            // Check if the file successfully saved.
            bool success = ClassFileExists(newClass.Name, (newClass.Name == "all") ? "" : newClass.Namespace);

            // Add the class to the class list if it was successful.
            if(success)
            {
                if(newClass.Name == "all")
                {
                    All = newClass;
                }
                else
                {
                    // Remove existing instance of the same class, if it exists
                    if(ClassList.Any(cls => cls.Name == newClass.Name && cls.Namespace == newClass.Namespace))
                    {
                        ClassList.Remove(
                            ClassList.Find(cls => cls.Name == newClass.Name && cls.Namespace == newClass.Namespace));
                    }
                    ClassList.Add(newClass);
                    ClassList.Sort();
                }
            }

            return success;
        }

        /// <summary>
        /// Check if a class file XML exists.
        /// </summary>
        /// <param name="clsName">The name of the class.</param>
        /// <param name="prefix">The class prefix.</param>
        /// <returns>Boolean result.</returns>
        public bool ClassFileExists(string clsName, string prefix)
        {
            return File.Exists(Path.Combine(classDataPath, String.Format("{0}_{1}.xml", prefix, clsName)));
        }

        /// <summary>
        /// Get the ShowInFilter flag of a class, request, response, or error.
        /// </summary>
        /// <param name="name">The name of the class, request, response, or error.</param>
        /// <param name="clsName">The name of the parent class, if known.</param>
        /// <returns>Boolean result if the object is shown in filtered transactions.</returns>
        public bool GetFilterStatus(string name, string clsName = "")
        {
            // If the command isn't found, default it to be shown
            var result = true;
            // If the name is a class
            if(clsName == "" && ClassList.Any(cls => cls.Name == name))
            {
                result = this[name].ShowInFilter;
            }
            // If the name is g2sAck or is an application or class level error
            else if(name == "g2sAck" || name.Contains("MSX") || name.Contains("APX"))
            {
                result = All.Requests["g2sAck"].ShowInFilter;
            }
            // If the class name is known, search only that class
            else if(clsName != "")
            {
                var cls = ClassList.Find(c => c.Name == clsName);
                if(cls != null)
                {
                    // Show True and Not Found items
                    result = (GetItemShowInFilter(cls, name) != 0);
                }
            }
            // If the class name is not known, search each class
            else
            {
                foreach(var cls in ClassList)
                {
                    var found = GetItemShowInFilter(cls, name);
                    if(found < 2)
                    {
                        // Show True and Not Found items
                        result = (found != 0);
                        break;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Update the ShowInFilter flag for a string item.
        /// </summary>
        /// <param name="name">The name of the item.</param>
        /// <param name="state">The boolean state of ShowInFilter.</param>
        /// <param name="clsName">The name of the parent class, if known.</param>
        public void UpdateFilterState(string name, bool state, string clsName = "")
        {
            // If the item is a class, search only in the classes
            if(clsName == "" && ClassList.Any(cls => cls.Name == name))
            {
                if(this[name].ShowInFilter != state)
                {
                    this[name].ShowInFilter = state;
                    this[name].ClassChanged = true;
                }
                
            }
            // The item is a request, response, or error
            else
            {
                // If the class name is known, search only that class
                if(clsName != "")
                {
                    // Update an item is _all
                    if(clsName == "All")
                    {
                        UpdateItemShowInFilter(All, name, state);
                        return;
                    }

                    // Update an item in a G2S class
                    var cls = ClassList.Find(c => c.Name == clsName);
                    if(cls != null)
                    {
                        UpdateItemShowInFilter(cls, name, state);
                        return;
                    }
                }

                // If the class name is not known, search each class
                foreach(var cls in ClassList)
                {
                    UpdateItemShowInFilter(cls, name, state);
                }
            }
        }

        /// <summary>
        /// Update the SendResponse flag for a class and/or command.
        /// </summary>
        /// <param name="className">The name of the class.</param>
        /// <param name="classSend">Boolean flag to send the class responses.</param>
        /// <param name="commandName">The name of the command. (Optional)</param>
        /// <param name="commandSend">Boolean flag to send the command response. (Optional)</param>
        public void UpdateSendResponse(string className, bool classSend, string commandName = null,
            bool commandSend = false)
        {
            if(ContainsKey(className))
            {
                if(this[className].SendResponses != classSend)
                {
                    this[className].SendResponses = classSend;
                    this[className].ClassChanged = true;

                    // If no command is specified, update all commands
                    if(string.IsNullOrEmpty(commandName))
                    {
                        foreach(var resp in this[className].Responses)
                        {
                            resp.SendResponse = classSend;
                        }
                    }
                }
                // Update only the command flag
                if(this[className].Responses.Contains(commandName) &&
                   this[className].Responses[commandName].SendResponse != commandSend)
                {
                    this[className].Responses[commandName].SendResponse = commandSend;
                    this[className].ClassChanged = true;
                }
            }
            else if(className == "all")
            {
                All.SendResponses = classSend;
                All.ClassChanged = true;

                // Update all classes and responses
                foreach(var cls in ClassList.Where(c => c.SendResponses != classSend))
                {
                    cls.SendResponses = classSend;
                    cls.ClassChanged = true;
                    foreach(var resp in cls.Responses.Where(r => r.SendResponse != classSend))
                    {
                        resp.SendResponse = classSend;
                    }
                }
            }
        }

        /// <summary>
        /// Update the supported flag of a class.
        /// </summary>
        /// <param name="name">The name of the class.</param>
        /// <param name="state">Boolean flag for supported.</param>
        public void UpdateSupportedClass(string name, bool state)
        {
            if(ClassList.Any(cls => cls.Name == name))
            {
                if(this[name].Supported != state)
                {
                    this[name].Supported = state;
                    this[name].ClassChanged = true;
                }

            }
        }

        /// <summary>
        /// Return the supported flag for a class.
        /// </summary>
        /// <param name="name">The name of a class.</param>
        /// <returns>Boolean flag if supported.</returns>
        public bool GetSupportedStatus(string name)
        {
            return (ClassList.Any(cls => cls.Name == name)) && this[name].Supported;
        }

        /// <summary>
        /// When the selected EGM is changed, check to see if any classes, commmands, or errors 
        /// are shown in the current schema mode.
        /// </summary>
        /// <returns>Boolean result if any transaction messages are shown.</returns>
        public bool AnyShown()
        {
            return ClassList.Any(cls => (cls.ShowInFilter && cls.SchemaMode == SchemaMode) 
                || cls.Requests.Any(r => r.ShowInFilter && r.SchemaMode == SchemaMode) 
                || cls.Responses.Any(r => r.ShowInFilter && r.SchemaMode == SchemaMode) 
                || cls.Errors.Any(e => e.ShowInFilter));
        }

        /// <summary>
        /// Find the host response to an EGM request in the current schema mode.
        /// </summary>
        /// <param name="name">The name of the EGM request.</param>
        /// <returns>A ClassCommandPair cached snapshot of pertinent data of the host response.</returns>
        public ClassCommandPair FindHostResponse(string name)
        {
            name = name.Substring(name.IndexOf(':') + 1);
            var commandPair = new ClassCommandPair();
            foreach(var cls in ClassList)
            {
                var foundResponse = cls.Responses.FirstOrDefault(response => (response.EgmRequest == name || response.Name == name) 
                    && (response.SchemaMode == SchemaMode || response.SchemaMode == SchemaMode.Default));
                if(foundResponse != null)
                {
                    commandPair.Class = cls.Name;
                    commandPair.Request = foundResponse.EgmRequest;
                    commandPair.Response = foundResponse.Name;
                    commandPair.SendResponse = foundResponse.SendResponse;
                    commandPair.ResponseXml = GetResponseXml(cls.Name, foundResponse.Name);
                    break;
                }
            }
            return commandPair;
        }

        /// <summary>
        /// Check if the string name is a known host request or response command.
        /// </summary>
        /// <param name="name">The name of the command</param>
        /// <param name="className"></param>
        /// <returns>Boolean result if the name is a known host command.</returns>
        public bool IsHostCommand(string name, string className)
        {
            if(name.Contains(":"))
            {
                name = name.Split(':')[1];
            }
            if(className.Contains(":"))
            {
                className = className.Split(':')[1];
            }
            return (ContainsKey(className))
                ? ClassList.Any(cls => cls.Name == className && (cls.Requests.Any(r => r.Name == name) || cls.Responses.Any(r => r.Name == name)))
                : ClassList.Any(cls => cls.Requests.Any(r => r.Name == name) || cls.Responses.Any(r => r.Name == name));
        }

        /// <summary>
        /// Create a dictionary of host requests [class][commands] for the current schema mode.
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string[]> GetHostRequestList()
        {
            return ClassList.Where(c => c.SchemaMode == SchemaMode || c.SchemaMode == SchemaMode.Default)
                .ToDictionary(c => c.Name, c => c.Requests.Select(r => r.Name).ToArray());
        }

        /// <summary>
        /// Return boolean if the EGM response is blank, signifying that the host request is actually a notification.
        /// </summary>
        /// <param name="className">The class to search.</param>
        /// <param name="hostRequest">The host request to find.</param>
        /// <returns>Boolean if the EGM response is blank.</returns>
        public bool IsHostNotification(string className, string hostRequest)
        {
            return (ContainsKey(className) 
                && this[className].Requests.Contains(hostRequest) 
                && this[className].Requests[hostRequest].EgmResponse == "");
        }

        /// <summary>
        /// Create a dictionary of all host request and response commands [class][commands] for the current schema mode.
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string[]> GetHostCommandList()
        {
            var result = new Dictionary<string, string[]> ();
            foreach(var c in ClassList.Where(c => c.SchemaMode == SchemaMode || c.SchemaMode == SchemaMode.Default))
            {
                var cmdList = c.Requests.Where(r => r.SchemaMode == SchemaMode || r.SchemaMode == SchemaMode.Default).Select(r => r.Name).ToList();
                cmdList.AddRange(c.Responses.Where(r => r.SchemaMode == SchemaMode || r.SchemaMode == SchemaMode.Default).Select(r => r.Name));
                result.Add(c.Name, cmdList.ToArray());
            }
            return result;
        }

        /// <summary>
        /// Create a dictionary of classes and namespaces in the current schema mode.
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetNamespaceList()
        {
            var result = new Dictionary<string, string>();
            foreach(var c in ClassList.Where(c => c.SchemaMode == SchemaMode || c.SchemaMode == SchemaMode.Default))
            {
                foreach(var r in c.Requests.Where(r => r.SchemaMode == SchemaMode || r.SchemaMode == SchemaMode.Default))
                {
                    var classCommand = String.Format("{0}.{1}", c.Name, r.Name);
                    if(!result.ContainsKey(classCommand))
                    {
                        result.Add(classCommand, r.Namespace);
                    }
                }
                foreach(var r in c.Responses.Where(r => r.SchemaMode == SchemaMode || r.SchemaMode == SchemaMode.Default))
                {
                    var classCommand = String.Format("{0}.{1}", c.Name, r.Name);
                    if(!result.ContainsKey(classCommand))
                    {
                        result.Add(classCommand, r.Namespace);
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Get an array of the class names in the current mode.
        /// </summary>
        /// <returns>An array of class names.</returns>
        public string[] GetClassNames()
        {
            return ClassesInCurrentMode().Select(c => c.Name).ToArray();
        }

        /// <summary>
        /// Get a list of request command names in the specified class.
        /// </summary>
        /// <param name="className">The class for which to get requests.</param>
        /// <returns>An array of request command names.</returns>
        public string[] GetClassRequestNames(string className)
        {
            return (ContainsKey(className)) 
                ? this[className].Requests.Where(r => r.SchemaMode == SchemaMode || r.SchemaMode == SchemaMode.Default).Select(r => r.Name).ToArray()
                : null;
        }

        /// <summary>
        /// Return the text for an eventCode.
        /// </summary>
        /// <param name="eventCode"></param>
        /// <returns></returns>
        public string GetEventText(string eventCode)
        {
            string result = null;
            var foundEvent = ClassList.FirstOrDefault(c => c.Events.Any(e => e.Name == eventCode));
            if(foundEvent != null)
            {
                result = foundEvent.GetEvent(eventCode).Text;
            }
            return result;
        }

        /// <summary>
        /// Get the XML with appropriate namespace declarations for a response.
        /// </summary>
        /// <param name="classname">The name of the class.</param>
        /// <param name="responseCommand">The name of the response command.</param>
        /// <returns>The XML of the response command with namespace declarations.</returns>
        public string GetResponseXml(string classname, string responseCommand)
        {
            var result = "";

            if(ContainsKey(classname))
            {
                // Check if there's a namespace prefix on the command.
                string[] responseCommandSplit = null;
                if(responseCommand.Contains(":"))
                {
                    responseCommandSplit = responseCommand.Split(':');
                }
                
                // Find the command.
                foreach(var r in this[classname].Responses)
                {
                    if(((responseCommandSplit == null && r.Name == responseCommand) 
                        || (responseCommandSplit != null && r.Name == responseCommandSplit[1] && r.Namespace == responseCommandSplit[0]))
                        && (r.SchemaMode == SchemaMode || r.SchemaMode == SchemaMode.Default))
                    {
                        var cmdXml = r.ResponseXml;
                        result = String.Format("<{0}:{1}>{2}</{0}:{1}>", this[classname].Namespace, classname, cmdXml);
                        foreach(var ns in this[classname].NamespaceList)
                        {
                            if(result.Contains(ns.Key + ":"))
                            {
                                var index = result.IndexOf('>');
                                if(index > 0 && result.Substring(index - 1, 1) == "/")
                                {
                                    index--;
                                }
                                result = result.Insert(index, String.Format(" xmlns:{0}=\"{1}\"", ns.Key, ns.Value));
                            }
                        }

                        break;
                    }
                }
            }
            return result;
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Find and update the ShowInFilter flag of a request, response, or error. 
        /// Set the ClassChanged flag if the flag was changed.
        /// </summary>
        /// <param name="cls">The ProtocolClass object to search.</param>
        /// <param name="name">The name of the command or error to find.</param>
        /// <param name="state">The boolean flag for ShowInFilter.</param>
        private void UpdateItemShowInFilter(ProtocolClass cls, string name, bool state)
        {
            // Search for "name" as a host request in the host requests list
            if(cls.Requests.Any(r => r.Name == name))
            {
                if(cls.Requests[name].ShowInFilter != state)
                {
                    cls.Requests[name].ShowInFilter = state;
                    cls.ClassChanged = true;
                }
            }
            // Search for "name" as an EGM response in the host requests list
            else if(cls.Requests.Any(r => r.EgmResponse == name))
            {
                var foundReq = cls.Requests.ContainsEgmResponse(name);
                if(foundReq.ShowInFilterResponse != state)
                {
                    cls.Requests[foundReq.Name].ShowInFilterResponse = state;
                    cls.ClassChanged = true;
                }
            }
            // Search for "name" as a host response in the host responses list
            else if(cls.Responses.Any(r => r.Name == name))
            {
                if(cls.Responses[name].ShowInFilter != state)
                {
                    cls.Responses[name].ShowInFilter = state;
                    cls.ClassChanged = true;
                }
            }
            // Search for "name" as an EGM request in the host responses list
            else if(cls.Responses.Any(r => r.EgmRequest == name))
            {
                var foundResp = cls.Responses.ContainsEgmRequest(name);
                if(foundResp.ShowInFilterRequest != state)
                {
                    cls.Responses[foundResp.Name].ShowInFilterRequest = state;
                    cls.ClassChanged = true;
                }
            }
            // Search for "name" in the error list
            else if(cls.Errors.Any(e => e.Name == name))
            {
                if(cls.GetError(name).ShowInFilter != state)
                {
                    cls.GetError(name).ShowInFilter = state;
                    cls.ClassChanged = true;
                }
            }
        }

        /// <summary>
        /// Get the ShowInFilter flag of a request, response, or error.
        /// </summary>
        /// <param name="cls">The class object to search.</param>
        /// <param name="name">The name of the command or error.</param>
        /// <returns>0 for false result, 1 for true result, and 2 if the name was not found..</returns>
        private int GetItemShowInFilter(ProtocolClass cls, string name)
        {
            int result = 2;
            if(cls.Requests.Any(r => r.Name == name))
            {
                result = cls.Requests[name].ShowInFilter ? 1 : 0;
            }
            else if(cls.Requests.Any(r => r.EgmResponse == name))
            {
                result = cls.Requests.ContainsEgmResponse(name).ShowInFilterResponse ? 1 : 0;
            }
            else if(cls.Responses.Any(r => r.Name == name))
            {
                result = cls.Responses[name].ShowInFilter ? 1 : 0;
            }
            else if(cls.Responses.Any(r => r.EgmRequest == name))
            {
                result = cls.Responses.ContainsEgmRequest(name).ShowInFilterRequest ? 1 : 0;
            }
            else if(cls.Errors.Any(e => e.Name == name))
            {
                result = cls.GetError(name).ShowInFilter ? 1 : 0;
            }
            else if(cls.HasHeartbeat() && cls.Heartbeat.Contains(name))
            {
                result = 1;
            }
            return result;
        }

        /// <summary>
        /// Use the ProtocolSerialized.cs classes to serialize the G2S supported data
        /// and save into an xml file of the class name.
        /// </summary>
        /// <param name="cls">The ProtocolClass object to save.</param>
        private void SerializeClass(ProtocolClass cls)
        {
            var path = Path.Combine(classDataPath, String.Format("{0}_{1}.xml", (cls.Name == "all") ? "" : cls.Namespace, cls.Name));
            var serializer = new XmlSerializer(typeof(G2SClass));
            TextWriter writer = new StreamWriter(path, false);

            #region Basic Class Info

            // Save basic info
            var g2sClass = new G2SClass
            {
                BasicInfo = new ClassInfo
                {
                    Name = cls.Name,
                    Namespace = cls.Namespace,
                    SchemaFile = cls.SchemaFile,
                    ClassSupported = cls.Supported,
                    SendResponses = cls.SendResponses,
                    FilterVisible = cls.ShowInFilter,
                    SchemaMode = (int)cls.SchemaMode,
                    HostOwnedDevice = cls.HostOwnedDevice
                }
            };

            #endregion Basic Class Info

            #region Namespace Declarations

            // Save namespace declarations
            g2sClass.Namespaces = cls.NamespaceList.Select(ns => new NamespaceList
            {
                Prefix = ns.Key, 
                Declaration = ns.Value
            }).ToArray();

            #endregion Namespace Declarations

            #region EgmRequest List

            // Save request list
            var requestList = new List<RequestCommand>();
            foreach(var existingReq in cls.Requests)
            {
                var reqItem = new RequestCommand
                {
                    HostRequest = existingReq.Name,
                    EgmResponse = existingReq.EgmResponse,
                    Namespace = existingReq.Namespace,
                    FilterVisible = existingReq.ShowInFilter,
                    FilterVisibleEgmResponse = existingReq.ShowInFilterResponse,
                    SchemaMode = (int)existingReq.SchemaMode
                };
                if(!string.IsNullOrEmpty(existingReq.SchemaFile))
                {
                    reqItem.SchemaFile = existingReq.SchemaFile;
                }
                requestList.Add(reqItem);
            }
            g2sClass.Requests = requestList.ToArray();

            #endregion EgmRequest List

            #region Response List

            // Save response list
            var responseList = new List<ResponseCommand>();
            foreach(var existingResp in cls.Responses)
            {
                var reqItem = new ResponseCommand
                {
                    EgmRequest = existingResp.EgmRequest,
                    HostResponse = existingResp.Name,
                    Namespace = existingResp.Namespace,
                    SendResponse = existingResp.SendResponse,
                    FilterVisible = existingResp.ShowInFilter,
                    FilterVisibleEgmRequest = existingResp.ShowInFilterRequest,
                    ResponseXml = existingResp.ResponseXml,
                    SchemaMode = (int)existingResp.SchemaMode
                };
                if(!string.IsNullOrEmpty(existingResp.SchemaFile))
                {
                    reqItem.SchemaFile = existingResp.SchemaFile;
                }
                responseList.Add(reqItem);
            }
            g2sClass.Responses = responseList.ToArray();

            #endregion Response List

            #region Error List

            // Save error list
            g2sClass.Errors = cls.Errors.Select(existingCode => new ErrorCode
            {
                Name = existingCode.Name,
                FilterVisible = existingCode.ShowInFilter
            }).ToArray();

            #endregion Error List

            #region Event List

            // Save event list
            g2sClass.Events = cls.Events.Select(existingCode => new EventCode
            {
                Name = existingCode.Name,
                Description = existingCode.Text
            }).ToArray();

            #endregion Event List

            #region Heartbeat

            // Save heartbeat
            if(!string.IsNullOrEmpty(cls.Heartbeat))
            {
                if(g2sClass.Heartbeat == null)
                {
                    g2sClass.Heartbeat = new Heartbeat();
                }
                g2sClass.Heartbeat.HeartbeatXml = cls.Heartbeat;
            }

            #endregion Heartbeat

            g2sClass.Sort();

            // Serialize the data, save to XML, and close
            serializer.Serialize(writer, g2sClass);
            writer.Close();
        }

        /// <summary>
        /// Read a G2S class file from XML into a class object.
        /// </summary>
        /// <param name="filename">The filename of the xml.</param>
        /// <returns>A ProtocolClass object for the file.</returns>
        private ProtocolClass DeserializeClass(string filename)
        {
            var serializer = new XmlSerializer(typeof(G2SClass));

            ProtocolClass currentClass = null;

            try
            {
                G2SClass g2sClass;
                using(var fs = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    g2sClass = (G2SClass)serializer.Deserialize(fs);
                }

                if(g2sClass.BasicInfo != null)
                {
                    #region Basic Class Info

                    currentClass = new ProtocolClass
                    {
                        Name = g2sClass.BasicInfo.Name,
                        Namespace = g2sClass.BasicInfo.Namespace,
                        Supported = g2sClass.BasicInfo.ClassSupported,
                        SendResponses = g2sClass.BasicInfo.SendResponses,
                        ShowInFilter = g2sClass.BasicInfo.FilterVisible,
                        SchemaMode = (SchemaMode)g2sClass.BasicInfo.SchemaMode,
                        HostOwnedDevice = g2sClass.BasicInfo.HostOwnedDevice
                    };
                    if(g2sClass.BasicInfo.SchemaFile != null)
                    {
                        currentClass.SchemaFile = g2sClass.BasicInfo.SchemaFile;
                    }

                    #endregion Basic Class Info

                    #region Namespace Declarations

                    if(g2sClass.Namespaces != null)
                    {
                        foreach(var ns in g2sClass.Namespaces)
                        {
                            currentClass.NamespaceList.Add(ns.Prefix, ns.Declaration);
                        }
                    }

                    #endregion Namespace Declarations

                    #region EgmRequest List

                    if(g2sClass.Requests != null)
                    {
                        foreach(var request in g2sClass.Requests)
                        {
                            var newRequest = new ProtocolRequest
                            {
                                Name = request.HostRequest,
                                EgmResponse = request.EgmResponse,
                                Namespace = request.Namespace,
                                ShowInFilter = request.FilterVisible,
                                ShowInFilterResponse = request.FilterVisibleEgmResponse,
                                SchemaMode = (SchemaMode)request.SchemaMode
                            };
                            if(request.SchemaFile != null)
                            {
                                newRequest.SchemaFile = request.SchemaFile;
                            }
                            currentClass.Requests.Add(newRequest);
                        }
                    }

                    #endregion EgmRequest List

                    #region Response List

                    if(g2sClass.Responses != null)
                    {
                        foreach(var response in g2sClass.Responses)
                        {
                            var newResponse = new ProtocolResponse
                            {
                                EgmRequest = response.EgmRequest,
                                Name = response.HostResponse,
                                Namespace = response.Namespace,
                                SendResponse = response.SendResponse,
                                ShowInFilter = response.FilterVisible,
                                ShowInFilterRequest = response.FilterVisibleEgmRequest,
                                ResponseXml = response.ResponseXml,
                                SchemaMode = (SchemaMode)response.SchemaMode
                            };
                            if(response.SchemaFile != null)
                            {
                                newResponse.SchemaFile = response.SchemaFile;
                            }
                            currentClass.Responses.Add(newResponse);
                        }
                    }

                    #endregion Response List

                    #region Error List

                    if(g2sClass.Errors != null)
                    {
                        foreach(var error in g2sClass.Errors)
                        {
                            var newError = new ProtocolError
                            {
                                Name = error.Name,
                                ShowInFilter = error.FilterVisible
                            };
                            currentClass.Errors.Add(newError);
                        }
                    }

                    #endregion Error List

                    #region Event List

                    if(g2sClass.Events != null)
                    {
                        foreach(var item in g2sClass.Events)
                        {
                            var newEvent = new ProtocolEvent
                            {
                                Name = item.Name,
                                Text = item.Description
                            };
                            currentClass.Events.Add(newEvent);
                        }
                    }

                    #endregion Event List

                    #region Host Heartbeat

                    if(g2sClass.Heartbeat != null
                       && !String.IsNullOrEmpty(g2sClass.Heartbeat.HeartbeatXml))
                    {
                        currentClass.Heartbeat = g2sClass.Heartbeat.HeartbeatXml;
                    }

                    #endregion Host Heartbeat
                }
            }
            catch(Exception e)
            {
                // File was not of the correct format.
                MessageBox.Show(String.Format("Error reading file: {0}\n\n{1}\n{2}",
                    filename, e.Message, e.StackTrace));
            }

            return currentClass;
        }

        #endregion Private Methods

    }

    #region Helper Data Types

    /// <summary>
    /// Helper struct to cache the data for a request/response pair in a class.
    /// </summary>
    public struct ClassCommandPair
    {
        /// <summary>
        /// The class containing the request response pair.
        /// </summary>
        public string Class;

        /// <summary>
        /// The request command.
        /// </summary>
        public string Request;

        /// <summary>
        /// The response command.
        /// </summary>
        public string Response;
        
        /// <summary>
        /// Boolean flag if a response is sent.
        /// </summary>
        public bool SendResponse;

        /// <summary>
        /// The response XML.
        /// </summary>
        public string ResponseXml;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="cls">The name of the class.</param>
        /// <param name="req">The name of the request.</param>
        /// <param name="resp">The name of the response.</param>
        /// <param name="sendResp">Boolean flag to send a response.</param>
        /// <param name="xml">The xml of the response.</param>
        public ClassCommandPair(string cls, string req, string resp, bool sendResp, string xml)
        {
            Class = cls;
            Request = req;
            Response = resp;
            SendResponse = sendResp;
            ResponseXml = xml;
        }
    }

    #endregion Helper Data Types
}
