#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>cac:PaymentMeans (BG-16 PAYMENT INSTRUCTIONS).</summary>
    public class PaymentMeans
    {
        /// <summary>BT-81 Payment means type code (name = BT-82 text).</summary>
        [XmlElement("PaymentMeansCode", Namespace = UblNs.Cbc, Order = 1)] public Code PaymentMeansCode { get; set; } = new Code("58");
        [XmlElement("PaymentDueDate", Namespace = UblNs.Cbc, Order = 2)] public Date? PaymentDueDate { get; set; }
        /// <summary>BT-83 Remittance information.</summary>
        [XmlElement("PaymentID", Namespace = UblNs.Cbc, Order = 3)] public string? PaymentId { get; set; }
        [XmlElement("CardAccount", Namespace = UblNs.Cac, Order = 4)] public CardAccount? CardAccount { get; set; }
        [XmlElement("PayeeFinancialAccount", Namespace = UblNs.Cac, Order = 5)] public FinancialAccount? PayeeFinancialAccount { get; set; }
        [XmlElement("PaymentMandate", Namespace = UblNs.Cac, Order = 6)] public PaymentMandate? PaymentMandate { get; set; }
    }
}
