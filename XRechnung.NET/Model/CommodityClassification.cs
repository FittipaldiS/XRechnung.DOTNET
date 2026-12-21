#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>BT-158 Item classification identifier.</summary>
    public class CommodityClassification
    {
        [XmlElement("ItemClassificationCode", Namespace = UblNs.Cbc, Order = 1)] public Code ItemClassificationCode { get; set; } = new Code();
    }
}
