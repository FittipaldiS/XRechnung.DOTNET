#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>cac:TaxTotal: BT-110 Invoice total VAT amount, with BG-23 VAT BREAKDOWN; a second one without subtotals holds BT-111.</summary>
    public class TaxTotal
    {
        [XmlElement("TaxAmount", Namespace = UblNs.Cbc, Order = 1)] public Amount TaxAmount { get; set; } = new Amount();
        [XmlElement("TaxSubtotal", Namespace = UblNs.Cac, Order = 2)] public List<TaxSubtotal> TaxSubtotals { get; } = new List<TaxSubtotal>();
    }
}
