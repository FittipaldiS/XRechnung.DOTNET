#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class AddressLine
    {
        [XmlElement("Line", Namespace = UblNs.Cbc, Order = 1)] public string Line { get; set; } = "";
    }
}
