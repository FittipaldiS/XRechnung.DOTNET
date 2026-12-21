#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>BG-18 PAYMENT CARD INFORMATION.</summary>
    public class CardAccount
    {
        [XmlElement("PrimaryAccountNumberID", Namespace = UblNs.Cbc, Order = 1)] public string PrimaryAccountNumberId { get; set; } = "";
        [XmlElement("NetworkID", Namespace = UblNs.Cbc, Order = 2)] public string NetworkId { get; set; } = "mapped";
        [XmlElement("HolderName", Namespace = UblNs.Cbc, Order = 3)] public string? HolderName { get; set; }
    }
}
