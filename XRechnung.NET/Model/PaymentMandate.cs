#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>BG-19 DIRECT DEBIT.</summary>
    public class PaymentMandate
    {
        /// <summary>BT-89 Mandate reference identifier.</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier? Id { get; set; }
        [XmlElement("PayerFinancialAccount", Namespace = UblNs.Cac, Order = 2)] public FinancialAccount? PayerFinancialAccount { get; set; }
    }
}
