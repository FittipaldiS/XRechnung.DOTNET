#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>cac:PaymentTerms (BT-20).</summary>
    public class PaymentTerms
    {
        [XmlElement("Note", Namespace = UblNs.Cbc, Order = 1)] public string Note { get; set; } = "";
    }
}
