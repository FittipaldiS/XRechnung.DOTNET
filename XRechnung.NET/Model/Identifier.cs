#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    // ------------------------------------------------------------------
    // Basic types: a value plus attributes (cbc elements that are not plain text)
    // ------------------------------------------------------------------

    /// <summary>Identifier with optional scheme: &lt;cbc:ID schemeID="..."&gt;value&lt;/cbc:ID&gt;.</summary>
    public class Identifier
    {
        public Identifier() { }
        public Identifier(string value, string? schemeId = null) { Value = value; SchemeId = schemeId; }

        [XmlText] public string Value { get; set; } = "";
        [XmlAttribute("schemeID")] public string? SchemeId { get; set; }

        /// <summary>Lets you write <c>Id = "2026-0001"</c> where an identifier without scheme is enough.</summary>
        public static implicit operator Identifier(string value) => new Identifier(value);
        public override string ToString() => Value;
    }
}
