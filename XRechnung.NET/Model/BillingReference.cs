#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>cac:BillingReference (BG-3 PRECEDING INVOICE REFERENCE).</summary>
    public class BillingReference
    {
        [XmlElement("InvoiceDocumentReference", Namespace = UblNs.Cac, Order = 1)] public DocumentReference InvoiceDocumentReference { get; set; } = new DocumentReference();
    }
}
