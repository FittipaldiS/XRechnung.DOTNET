#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>cac:Delivery (BG-13).</summary>
    public class Delivery
    {
        /// <summary>BT-72 Actual delivery date.</summary>
        [XmlElement("ActualDeliveryDate", Namespace = UblNs.Cbc, Order = 1)] public Date? ActualDeliveryDate { get; set; }
        [XmlElement("DeliveryLocation", Namespace = UblNs.Cac, Order = 2)] public DeliveryLocation? DeliveryLocation { get; set; }
        /// <summary>BT-70 Deliver to party name.</summary>
        [XmlElement("DeliveryParty", Namespace = UblNs.Cac, Order = 3)] public Party? DeliveryParty { get; set; }
    }
}
