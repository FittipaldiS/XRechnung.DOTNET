#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class Attachment
    {
        [XmlElement("EmbeddedDocumentBinaryObject", Namespace = UblNs.Cbc, Order = 1)] public BinaryObject? EmbeddedDocumentBinaryObject { get; set; }
        [XmlElement("ExternalReference", Namespace = UblNs.Cac, Order = 2)] public ExternalReference? ExternalReference { get; set; }
    }
}
