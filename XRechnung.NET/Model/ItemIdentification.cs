#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>Item identification: buyer's (BT-156), seller's (BT-155), standard (BT-157, with scheme).</summary>
    public class ItemIdentification
    {
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = new Identifier();
    }
}
