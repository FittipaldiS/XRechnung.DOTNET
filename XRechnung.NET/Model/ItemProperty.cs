#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>BG-32 ITEM ATTRIBUTES.</summary>
    public class ItemProperty
    {
        [XmlElement("Name", Namespace = UblNs.Cbc, Order = 1)] public string Name { get; set; } = "";
        [XmlElement("Value", Namespace = UblNs.Cbc, Order = 2)] public string Value { get; set; } = "";
    }
}
