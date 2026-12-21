#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class TaxScheme
    {
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = "VAT";
    }
}
