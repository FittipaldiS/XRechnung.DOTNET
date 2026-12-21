#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>cac:Price (BG-29 PRICE DETAILS).</summary>
    public class Price
    {
        /// <summary>BT-146 Item net price.</summary>
        [XmlElement("PriceAmount", Namespace = UblNs.Cbc, Order = 1)] public Amount PriceAmount { get; set; } = new Amount();
        /// <summary>BT-149 Item price base quantity (unit = BT-150).</summary>
        [XmlElement("BaseQuantity", Namespace = UblNs.Cbc, Order = 2)] public Quantity? BaseQuantity { get; set; }
        /// <summary>BT-147 Item price discount (with BT-148 gross price as BaseAmount).</summary>
        [XmlElement("AllowanceCharge", Namespace = UblNs.Cac, Order = 3)] public List<AllowanceCharge> AllowanceCharges { get; } = new List<AllowanceCharge>();
    }
}
