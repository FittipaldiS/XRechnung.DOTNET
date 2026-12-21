#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>cac:Party: seller, buyer, payee, tax representative.</summary>
    public class Party
    {
        /// <summary>BT-34 / BT-49 Electronic address.</summary>
        [XmlElement("EndpointID", Namespace = UblNs.Cbc, Order = 1)] public Identifier? EndpointId { get; set; }
        [XmlElement("PartyIdentification", Namespace = UblNs.Cac, Order = 2)] public List<PartyIdentification> PartyIdentifications { get; } = new List<PartyIdentification>();
        [XmlElement("PartyName", Namespace = UblNs.Cac, Order = 3)] public List<PartyName> PartyNames { get; } = new List<PartyName>();
        [XmlElement("PostalAddress", Namespace = UblNs.Cac, Order = 4)] public Address? PostalAddress { get; set; }
        [XmlElement("PartyTaxScheme", Namespace = UblNs.Cac, Order = 5)] public List<PartyTaxScheme> PartyTaxSchemes { get; } = new List<PartyTaxScheme>();
        [XmlElement("PartyLegalEntity", Namespace = UblNs.Cac, Order = 6)] public List<PartyLegalEntity> PartyLegalEntities { get; } = new List<PartyLegalEntity>();
        [XmlElement("Contact", Namespace = UblNs.Cac, Order = 7)] public Contact? Contact { get; set; }
    }
}
