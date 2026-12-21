#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>VAT identifier (BT-31, BT-48, BT-63) with scheme VAT, or tax registration identifier (BT-32) with scheme FC.</summary>
    public class PartyTaxScheme
    {
        [XmlElement("CompanyID", Namespace = UblNs.Cbc, Order = 1)] public Identifier CompanyId { get; set; } = "";
        [XmlElement("TaxScheme", Namespace = UblNs.Cac, Order = 2)] public TaxScheme TaxScheme { get; set; } = new TaxScheme();
    }
}
