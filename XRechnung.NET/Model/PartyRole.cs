#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>cac:AccountingSupplierParty (BG-4) and cac:AccountingCustomerParty (BG-7).</summary>
    public class PartyRole
    {
        [XmlElement("Party", Namespace = UblNs.Cac, Order = 1)] public Party Party { get; set; } = new Party();
    }
}
