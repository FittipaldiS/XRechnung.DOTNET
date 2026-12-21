#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>Quantity with unit of measure: &lt;cbc:InvoicedQuantity unitCode="C62"&gt;2&lt;/cbc:InvoicedQuantity&gt;.</summary>
    public class Quantity
    {
        public Quantity() { }
        public Quantity(decimal value, string unitCode) { Value = value; UnitCode = unitCode; }

        [XmlText] public decimal Value { get; set; }
        [XmlAttribute("unitCode")] public string UnitCode { get; set; } = "C62";
    }
}
