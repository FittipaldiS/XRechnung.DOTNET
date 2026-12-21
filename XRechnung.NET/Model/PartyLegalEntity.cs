#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class PartyLegalEntity
    {
        /// <summary>BT-27 / BT-44 Name.</summary>
        [XmlElement("RegistrationName", Namespace = UblNs.Cbc, Order = 1)] public string? RegistrationName { get; set; }
        /// <summary>BT-30 / BT-47 Legal registration identifier.</summary>
        [XmlElement("CompanyID", Namespace = UblNs.Cbc, Order = 2)] public Identifier? CompanyId { get; set; }
        /// <summary>BT-33 Seller additional legal information.</summary>
        [XmlElement("CompanyLegalForm", Namespace = UblNs.Cbc, Order = 3)] public string? CompanyLegalForm { get; set; }
    }
}
