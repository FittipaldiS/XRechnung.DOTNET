#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>VAT category: document level allowance/charge, VAT breakdown (BG-23) and line VAT (BG-30).</summary>
    public class TaxCategory
    {
        /// <summary>
        /// VAT category code (UNCL5305): says whether VAT is charged and, if not, why.
        /// Used in BT-95 (document allowance), BT-102 (document charge), BT-118 (VAT breakdown) and BT-151 (invoice line).
        /// <list type="bullet">
        ///   <item><description><c>S</c> Standard rate (e.g. 19 % or 7 %); <see cref="Percent"/> must be greater than 0.</description></item>
        ///   <item><description><c>Z</c> Zero rated; <see cref="Percent"/> is 0.</description></item>
        ///   <item><description><c>E</c> Exempt from VAT (e.g. § 4 UStG); an exemption reason is required.</description></item>
        ///   <item><description><c>AE</c> Reverse charge (§ 13b UStG); reason required, seller and buyer VAT ids required.</description></item>
        ///   <item><description><c>K</c> Intra-community supply; reason required, seller and buyer VAT ids required.</description></item>
        ///   <item><description><c>G</c> Export outside the EU; reason required, seller VAT id required.</description></item>
        ///   <item><description><c>O</c> Outside the scope of VAT; reason required and <see cref="Percent"/> must be left empty (null).</description></item>
        ///   <item><description><c>L</c> Canary Islands (IGIC), <c>M</c> Ceuta and Melilla (IPSI); rarely used in Germany.</description></item>
        /// </list>
        /// </summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)]
        public Identifier Id { get; set; } = "S";

        /// <summary>BT-96 / BT-103 / BT-119 / BT-152 VAT rate in percent (19, 7, 0). Not allowed for category O.</summary>
        [XmlElement("Percent", Namespace = UblNs.Cbc, Order = 2)] public Number? Percent { get; set; }

        /// <summary>BT-121 VAT exemption reason code (e.g. VATEX-EU-IC). Only for categories E, AE, K, G, O.</summary>
        [XmlElement("TaxExemptionReasonCode", Namespace = UblNs.Cbc, Order = 3)] public string? TaxExemptionReasonCode { get; set; }

        /// <summary>BT-120 VAT exemption reason as text (e.g. "Umsatzsteuerfrei gemäß § 4 UStG"). Only for categories E, AE, K, G, O.</summary>
        [XmlElement("TaxExemptionReason", Namespace = UblNs.Cbc, Order = 4)] public string? TaxExemptionReason { get; set; }

        [XmlElement("TaxScheme", Namespace = UblNs.Cac, Order = 5)] public TaxScheme TaxScheme { get; set; } = new TaxScheme();
    }
}
