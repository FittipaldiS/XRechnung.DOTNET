#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>
    /// Generic reference to a document: despatch advice (BT-16), receiving advice (BT-15), contract (BT-12),
    /// tender or lot (BT-17), additional supporting documents (BG-24), preceding invoice (BG-3).
    /// </summary>
    public class DocumentReference
    {
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = new Identifier();
        [XmlElement("IssueDate", Namespace = UblNs.Cbc, Order = 2)] public Date? IssueDate { get; set; }
        [XmlElement("DocumentTypeCode", Namespace = UblNs.Cbc, Order = 3)] public string? DocumentTypeCode { get; set; }
        [XmlElement("DocumentDescription", Namespace = UblNs.Cbc, Order = 4)] public string? DocumentDescription { get; set; }
        [XmlElement("Attachment", Namespace = UblNs.Cac, Order = 5)] public Attachment? Attachment { get; set; }
    }
}
