#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class ExternalReference
    {
        [XmlElement("URI", Namespace = UblNs.Cbc, Order = 1)] public string Uri { get; set; } = "";
    }
}
