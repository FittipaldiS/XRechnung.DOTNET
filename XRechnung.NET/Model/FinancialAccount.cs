#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>Bank account: payee account (BT-84/85/86), debited account (BT-91).</summary>
    public class FinancialAccount
    {
        /// <summary>BT-84 IBAN / BT-91 debited account.</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = "";
        /// <summary>BT-85 Account name.</summary>
        [XmlElement("Name", Namespace = UblNs.Cbc, Order = 2)] public string? Name { get; set; }
        [XmlElement("FinancialInstitutionBranch", Namespace = UblNs.Cac, Order = 3)] public FinancialInstitutionBranch? FinancialInstitutionBranch { get; set; }
    }
}
