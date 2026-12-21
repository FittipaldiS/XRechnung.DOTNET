#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>cac:LegalMonetaryTotal (BG-22 DOCUMENT TOTALS).</summary>
    public class MonetaryTotal
    {
        /// <summary>BT-106 Sum of Invoice line net amount.</summary>
        [XmlElement("LineExtensionAmount", Namespace = UblNs.Cbc, Order = 1)] public Amount LineExtensionAmount { get; set; } = new Amount();
        /// <summary>BT-109 Invoice total amount without VAT.</summary>
        [XmlElement("TaxExclusiveAmount", Namespace = UblNs.Cbc, Order = 2)] public Amount TaxExclusiveAmount { get; set; } = new Amount();
        /// <summary>BT-112 Invoice total amount with VAT.</summary>
        [XmlElement("TaxInclusiveAmount", Namespace = UblNs.Cbc, Order = 3)] public Amount TaxInclusiveAmount { get; set; } = new Amount();
        /// <summary>BT-107 Sum of allowances on document level.</summary>
        [XmlElement("AllowanceTotalAmount", Namespace = UblNs.Cbc, Order = 4)] public Amount? AllowanceTotalAmount { get; set; }
        /// <summary>BT-108 Sum of charges on document level.</summary>
        [XmlElement("ChargeTotalAmount", Namespace = UblNs.Cbc, Order = 5)] public Amount? ChargeTotalAmount { get; set; }
        /// <summary>BT-113 Paid amount.</summary>
        [XmlElement("PrepaidAmount", Namespace = UblNs.Cbc, Order = 6)] public Amount? PrepaidAmount { get; set; }
        /// <summary>BT-114 Rounding amount.</summary>
        [XmlElement("PayableRoundingAmount", Namespace = UblNs.Cbc, Order = 7)] public Amount? PayableRoundingAmount { get; set; }
        /// <summary>BT-115 Amount due for payment.</summary>
        [XmlElement("PayableAmount", Namespace = UblNs.Cbc, Order = 8)] public Amount PayableAmount { get; set; } = new Amount();
    }
}
