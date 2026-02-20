using System.Linq;
using System.Xml.Serialization;

namespace G2S_Host_Simulator.ProtocolObjects
{
    [XmlRoot("HostSimClass", IsNullable = false)]

    public class G2SClass
    {
        public ClassInfo BasicInfo;
        [XmlArray("Namespaces")]
        public NamespaceList[] Namespaces;
        [XmlArray("RequestsImplemented")]
        public RequestCommand[] Requests;
        [XmlArray("ResponsesImplemented")]
        public ResponseCommand[] Responses;
        [XmlArray("ErrorCodes")]
        public ErrorCode[] Errors;
        [XmlArray("EventCodes")]
        public EventCode[] Events;
        [XmlElement(IsNullable = false)]
        public Heartbeat Heartbeat;

        public void Sort()
        {
            Requests = Requests.OrderBy(r => r.HostRequest).ToArray();
            Responses = Responses.OrderBy(r => r.EgmRequest).ToArray();
            Errors = Errors.OrderBy(e => e.Name).ToArray();
            Events = Events.OrderBy(e => e.Name).ToArray();
        }
    }

    public class ClassInfo
    {
        public string Name;
        public string Namespace;
        [XmlElement(IsNullable = false)]
        public string SchemaFile;
        public bool ClassSupported;
        public bool SendResponses;
        public bool FilterVisible;
        public int SchemaMode;
        [XmlElement(IsNullable = false)]
        public bool HostOwnedDevice;
    }

    public class NamespaceList
    {
        public string Prefix;
        public string Declaration;
    }

    public class RequestCommand
    {
        public string HostRequest;
        public string EgmResponse;
        public string Namespace;
        [XmlElement(IsNullable = false)]
        public string SchemaFile;
        public bool FilterVisible;
        public bool FilterVisibleEgmResponse;
        public int SchemaMode;
    }

    public class ResponseCommand
    {
        public string EgmRequest;
        public string HostResponse;
        public string Namespace;
        [XmlElement(IsNullable = false)]
        public string SchemaFile;
        public bool SendResponse;
        public bool FilterVisible;
        public bool FilterVisibleEgmRequest;
        public string ResponseXml;
        public int SchemaMode;
    }

    public class ErrorCode
    {
        public string Name;
        public bool FilterVisible;
    }

    public class EventCode
    {
        public string Name;
        public string Description;
    }

    public class Heartbeat
    {
        public string HeartbeatXml;
    }
}
