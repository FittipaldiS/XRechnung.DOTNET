#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class DeliveryLocation
    {
        /// <summary>BT-71 Deliver to location identifier.</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier? Id { get; set; }
        /// <summary>BG-15 DELIVER TO ADDRESS.</summary>
        [XmlElement("Address", Namespace = UblNs.Cac, Order = 2)] public Address? Address { get; set; }
    }
}
