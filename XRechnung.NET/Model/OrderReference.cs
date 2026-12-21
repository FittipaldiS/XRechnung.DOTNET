#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class OrderReference
    {
        /// <summary>BT-13 Purchase order reference.</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = "";
        /// <summary>BT-14 Sales order reference.</summary>
        [XmlElement("SalesOrderID", Namespace = UblNs.Cbc, Order = 2)] public string? SalesOrderId { get; set; }
    }
}
