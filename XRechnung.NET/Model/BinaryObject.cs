#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>Attached file (base64): &lt;cbc:EmbeddedDocumentBinaryObject mimeCode="..." filename="..."&gt;.</summary>
    public class BinaryObject
    {
        [XmlText(DataType = "base64Binary")] public byte[] Value { get; set; } = Array.Empty<byte>();
        [XmlAttribute("mimeCode")] public string? MimeCode { get; set; }
        [XmlAttribute("filename")] public string? FileName { get; set; }
    }
}
