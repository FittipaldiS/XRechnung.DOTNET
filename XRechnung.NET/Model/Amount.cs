#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>Amount with currency: &lt;cbc:PayableAmount currencyID="EUR"&gt;119.00&lt;/cbc:PayableAmount&gt;.</summary>
    public class Amount
    {
        public Amount() { }
        public Amount(decimal value, string currencyId) { Value = value; CurrencyId = currencyId; }

        [XmlText] public decimal Value { get; set; }
        [XmlAttribute("currencyID")] public string CurrencyId { get; set; } = "EUR";
    }
}
