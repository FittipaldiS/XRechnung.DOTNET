#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>Plain number element (VAT rate, multiplier). A class and not decimal? because XmlSerializer writes xsi:nil for a null decimal?.</summary>
    public class Number
    {
        public Number() { }
        public Number(decimal value) { Value = value; }

        [XmlText] public decimal Value { get; set; }

        public static implicit operator Number(decimal value) => new Number(value);
        public override string ToString() => Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}
