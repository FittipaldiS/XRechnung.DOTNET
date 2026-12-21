#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>cac:Item (BG-31 ITEM INFORMATION).</summary>
    public class Item
    {
        /// <summary>BT-154 Item description.</summary>
        [XmlElement("Description", Namespace = UblNs.Cbc, Order = 1)] public string? Description { get; set; }
        /// <summary>BT-153 Item name.</summary>
        [XmlElement("Name", Namespace = UblNs.Cbc, Order = 2)] public string Name { get; set; } = "";
        [XmlElement("BuyersItemIdentification", Namespace = UblNs.Cac, Order = 3)] public ItemIdentification? BuyersItemIdentification { get; set; }
        [XmlElement("SellersItemIdentification", Namespace = UblNs.Cac, Order = 4)] public ItemIdentification? SellersItemIdentification { get; set; }
        [XmlElement("StandardItemIdentification", Namespace = UblNs.Cac, Order = 5)] public ItemIdentification? StandardItemIdentification { get; set; }
        [XmlElement("OriginCountry", Namespace = UblNs.Cac, Order = 6)] public ItemCountry? OriginCountry { get; set; }
        [XmlElement("CommodityClassification", Namespace = UblNs.Cac, Order = 7)] public List<CommodityClassification> CommodityClassifications { get; } = new List<CommodityClassification>();
        /// <summary>BG-30 LINE VAT INFORMATION.</summary>
        [XmlElement("ClassifiedTaxCategory", Namespace = UblNs.Cac, Order = 8)] public TaxCategory ClassifiedTaxCategory { get; set; } = new TaxCategory();
        [XmlElement("AdditionalItemProperty", Namespace = UblNs.Cac, Order = 9)] public List<ItemProperty> AdditionalItemProperties { get; } = new List<ItemProperty>();
    }
}
