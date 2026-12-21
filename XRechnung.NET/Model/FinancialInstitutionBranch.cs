#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class FinancialInstitutionBranch
    {
        /// <summary>BT-86 Payment service provider identifier (BIC).</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = "";
    }
}
