#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class TaxSubtotal
    {
        /// <summary>BT-116 VAT category taxable amount.</summary>
        [XmlElement("TaxableAmount", Namespace = UblNs.Cbc, Order = 1)] public Amount TaxableAmount { get; set; } = new Amount();
        /// <summary>BT-117 VAT category tax amount.</summary>
        [XmlElement("TaxAmount", Namespace = UblNs.Cbc, Order = 2)] public Amount TaxAmount { get; set; } = new Amount();
        [XmlElement("TaxCategory", Namespace = UblNs.Cac, Order = 3)] public TaxCategory TaxCategory { get; set; } = new TaxCategory();
    }
}
