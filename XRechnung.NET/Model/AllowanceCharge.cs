#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>
    /// cac:AllowanceCharge: document level allowance (BG-20) / charge (BG-21), line level (BG-27/28) and price discount (BT-147).
    /// </summary>
    public class AllowanceCharge
    {
        /// <summary>true = charge, false = allowance.</summary>
        [XmlElement("ChargeIndicator", Namespace = UblNs.Cbc, Order = 1)] public bool ChargeIndicator { get; set; }
        [XmlElement("AllowanceChargeReasonCode", Namespace = UblNs.Cbc, Order = 2)] public string? AllowanceChargeReasonCode { get; set; }
        [XmlElement("AllowanceChargeReason", Namespace = UblNs.Cbc, Order = 3)] public string? AllowanceChargeReason { get; set; }
        [XmlElement("MultiplierFactorNumeric", Namespace = UblNs.Cbc, Order = 4)] public Number? MultiplierFactorNumeric { get; set; }
        [XmlElement("Amount", Namespace = UblNs.Cbc, Order = 5)] public Amount Amount { get; set; } = new Amount();
        [XmlElement("BaseAmount", Namespace = UblNs.Cbc, Order = 6)] public Amount? BaseAmount { get; set; }
        /// <summary>Document level only.</summary>
        [XmlElement("TaxCategory", Namespace = UblNs.Cac, Order = 7)] public TaxCategory? TaxCategory { get; set; }
    }
}
