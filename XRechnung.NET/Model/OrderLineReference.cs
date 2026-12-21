#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class OrderLineReference
    {
        /// <summary>BT-132 Referenced purchase order line reference.</summary>
        [XmlElement("LineID", Namespace = UblNs.Cbc, Order = 1)] public string LineId { get; set; } = "";
    }
}
