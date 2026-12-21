#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>cac:InvoiceLine (BG-25).</summary>
    public class InvoiceLine
    {
        /// <summary>BT-126 Invoice line identifier.</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = "";
        /// <summary>BT-127 Invoice line note.</summary>
        [XmlElement("Note", Namespace = UblNs.Cbc, Order = 2)] public string? Note { get; set; }
        /// <summary>BT-129 Invoiced quantity (unit = BT-130).</summary>
        [XmlElement("InvoicedQuantity", Namespace = UblNs.Cbc, Order = 3)] public Quantity InvoicedQuantity { get; set; } = new Quantity();
        /// <summary>BT-131 Invoice line net amount.</summary>
        [XmlElement("LineExtensionAmount", Namespace = UblNs.Cbc, Order = 4)] public Amount LineExtensionAmount { get; set; } = new Amount();
        /// <summary>BT-133 Invoice line Buyer accounting reference.</summary>
        [XmlElement("AccountingCost", Namespace = UblNs.Cbc, Order = 5)] public string? AccountingCost { get; set; }
        [XmlElement("InvoicePeriod", Namespace = UblNs.Cac, Order = 6)] public Period? InvoicePeriod { get; set; }
        [XmlElement("OrderLineReference", Namespace = UblNs.Cac, Order = 7)] public OrderLineReference? OrderLineReference { get; set; }
        /// <summary>BT-128 Invoice line object identifier (DocumentTypeCode 130).</summary>
        [XmlElement("DocumentReference", Namespace = UblNs.Cac, Order = 8)] public DocumentReference? DocumentReference { get; set; }
        [XmlElement("AllowanceCharge", Namespace = UblNs.Cac, Order = 9)] public List<AllowanceCharge> AllowanceCharges { get; } = new List<AllowanceCharge>();
        [XmlElement("Item", Namespace = UblNs.Cac, Order = 10)] public Item Item { get; set; } = new Item();
        [XmlElement("Price", Namespace = UblNs.Cac, Order = 11)] public Price Price { get; set; } = new Price();
    }
}
