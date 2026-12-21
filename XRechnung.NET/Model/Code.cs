#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>Code with optional attributes: name (payment means text), listID / listVersionID (classification).</summary>
    public class Code
    {
        public Code() { }
        public Code(string value) { Value = value; }

        [XmlText] public string Value { get; set; } = "";
        [XmlAttribute("name")] public string? Name { get; set; }
        [XmlAttribute("listID")] public string? ListId { get; set; }
        [XmlAttribute("listVersionID")] public string? ListVersionId { get; set; }
    }
}
