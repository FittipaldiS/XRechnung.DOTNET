#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class PartyName
    {
        [XmlElement("Name", Namespace = UblNs.Cbc, Order = 1)] public string Name { get; set; } = "";
    }
}
