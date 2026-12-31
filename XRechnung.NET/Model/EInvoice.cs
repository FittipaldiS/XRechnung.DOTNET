#nullable enable
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using XRechnung.NET.Cii;
using XRechnung.NET.Model.Enum;
using XRechnung.NET.Serializer.CII;
using XRechnung.NET.Serializer.SerializerUBL;

namespace XRechnung.NET.Model
{
    /// <summary>
    /// Represents an electronic invoice for UBL and CII serialization.
    /// </summary>
    /// <remarks>Supports XRechnung, Peppol, and ZUGFeRD invoice formats.</remarks>
    [XmlRoot("Invoice", Namespace = UblNs.Invoice)]
    public class EInvoice
    {
        public const string ZugferdEN16931CustomizationId = "urn:cen.eu:en16931:2017";

        public const string XRechnung3CustomizationId = "urn:cen.eu:en16931:2017#compliant#urn:xeinkauf.de:kosit:xrechnung_3.0";
        public const string PeppolProfileId = "urn:fdc:peppol.eu:2017:poacc:billing:01:1.0";

        private static readonly XmlSerializer SerializerUbl = new XmlSerializer(typeof(EInvoice));

        internal bool IsCreditNoteUbl => InvoiceTypeCode == CreditNoteSerializerUBL.Code;

        /// <summary>The format that ToXml() and Save() write. Set by FluentInvoice.Build() or FromXml().</summary>
        [XmlIgnore]
        internal ERechnungSchemaType SchemaType { get; set; } = ERechnungSchemaType.Xrechnung3_0;

        /// <summary>
        /// Writes the invoice to the specified XML writer using the serializer for the configured schema type.
        /// </summary>
        /// <param name="xw">The XML writer to receive the serialized invoice.</param>
        private void Write(XmlWriter xw)
        {
            if (SchemaType == ERechnungSchemaType.ZugferdEN16931)
                CiiSerializer.Write(xw, this);
            else if (IsCreditNoteUbl)
                CreditNoteSerializerUBL.Instance.Serialize(xw, CreditNoteSerializerUBL.ToCreditNoteForm(this), Namespaces());
            else
                SerializerUbl.Serialize(xw, this, Namespaces());
        }

        private static XmlSerializerNamespaces Namespaces()
        {
            var ns = new XmlSerializerNamespaces();
            ns.Add("cac", UblNs.Cac);
            ns.Add("cbc", UblNs.Cbc);
            return ns;
        }

        /// <summary>Writes the invoice as UTF-8 XML (no BOM): UBL or CII, depending on the format given to FluentInvoice.Build().</summary>
        public string ToXml()
        {
            using (var sw = new Utf8StringWriter())
            {
                WriteTo(sw);
                return sw.ToString();
            }
        }

        /// <summary>Writes the XML to a stream; the stream stays open.</summary>
        public void Save(Stream stream)
        {
            using (var xw = XmlWriter.Create(stream, Settings()))
                Write(xw);
        }

        /// <summary>Writes the XML to a file.</summary>
        public void Save(string path)
        {
            using (var fs = File.Create(path)) Save(fs);
        }

        /// <summary>Reads an invoice as UBL (XRechnung) or CII (ZUGFeRD). Nodes that this model does not have are ignored.</summary>
        public static EInvoice FromXml(string xml)
        {
            using (var sr = new StringReader(xml))
            using (var xr = XmlReader.Create(sr))
            {
                xr.MoveToContent();

                // CII (ZUGFeRD)
                if (xr.LocalName == "CrossIndustryInvoice")
                {
                    var invoice = CiiReader.Read(xr);
                    invoice.SchemaType = ERechnungSchemaType.ZugferdEN16931;
                    return invoice;
                }

                // UBL credit note
                if (xr.LocalName == "CreditNote" && xr.NamespaceURI == UblNs.CreditNote)
                    return CreditNoteSerializerUBL.FromCreditNoteForm((EInvoice)CreditNoteSerializerUBL.Instance.Deserialize(xr)!);

                // UBL invoice
                return (EInvoice)SerializerUbl.Deserialize(xr)!;
            }
        }

        private void WriteTo(TextWriter writer)
        {
            using (var xw = XmlWriter.Create(writer, Settings()))
                Write(xw);
        }

        private static XmlWriterSettings Settings() =>
            new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(false) };

        private sealed class Utf8StringWriter : StringWriter
        {
            public override Encoding Encoding => new UTF8Encoding(false);
        }

        /// <summary>BT-24 Specification identifier.</summary>
        [XmlElement("CustomizationID", Namespace = UblNs.Cbc, Order = 1)]
        public string CustomizationId { get; set; } = XRechnung3CustomizationId;

        /// <summary>BT-23 Business process type.</summary>
        [XmlElement("ProfileID", Namespace = UblNs.Cbc, Order = 2)]
        public string ProfileId { get; set; } = PeppolProfileId;

        /// <summary>BT-1 Invoice number. Exactly one.</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 3)]
        public Identifier Id { get; set; } = "";

        /// <summary>BT-2 Invoice issue date.</summary>
        [XmlElement("IssueDate", Namespace = UblNs.Cbc, Order = 4)]
        public Date IssueDate { get; set; } = DateTime.Today;

        /// <summary>BT-9 Payment due date.</summary>
        [XmlElement("DueDate", Namespace = UblNs.Cbc, Order = 5)]
        public Date? DueDate { get; set; }

        /// <summary>
        /// BT-3 Invoice type code (UNTDID 1001): says what kind of document this is.
        /// <list type="bullet">
        ///   <item><description><c>380</c> Commercial invoice (Rechnung), the default.</description></item>
        ///   <item><description><c>381</c> Credit note (kaufmännische Gutschrift). Amounts stay positive; no reference to an earlier invoice required.</description></item>
        ///   <item><description><c>384</c> Corrected invoice (Rechnungsberichtigung). Requires the preceding invoice reference (BG-3, <see cref="BillingReferences"/>).</description></item>
        ///   <item><description><c>389</c> Self-billed invoice (Gutschrift according to § 14 (2) sentence 2 UStG), issued by the buyer.</description></item>
        ///   <item><description><c>326</c> Partial invoice; <c>875</c>, <c>876</c>, <c>877</c> partial and final construction invoices.</description></item>
        /// </list>
        /// Mandatory (BR-04). XRechnung accepts only the codes above (BR-DE-17).
        /// </summary>
        /// <example><code>invoice.InvoiceTypeCode = "381"; // credit note</code></example>
        [XmlElement("InvoiceTypeCode", Namespace = UblNs.Cbc, Order = 6)]
        public string InvoiceTypeCode { get; set; } = "380";

        /// <summary>BG-1 INVOICE NOTE: BT-22 text (the subject code BT-21 goes in front of it as "#CODE#").</summary>
        [XmlElement("Note", Namespace = UblNs.Cbc, Order = 7)]
        public List<string> Notes { get; } = new List<string>();

        /// <summary>BT-7 Value added tax point date.</summary>
        [XmlElement("TaxPointDate", Namespace = UblNs.Cbc, Order = 8)]
        public Date? TaxPointDate { get; set; }

        /// <summary>BT-5 Invoice currency code.</summary>
        [XmlElement("DocumentCurrencyCode", Namespace = UblNs.Cbc, Order = 9)]
        public string DocumentCurrencyCode { get; set; } = "EUR";

        /// <summary>BT-6 VAT accounting currency code.</summary>
        [XmlElement("TaxCurrencyCode", Namespace = UblNs.Cbc, Order = 10)]
        public string? TaxCurrencyCode { get; set; }

        /// <summary>BT-19 Buyer accounting reference.</summary>
        [XmlElement("AccountingCost", Namespace = UblNs.Cbc, Order = 11)]
        public string? AccountingCost { get; set; }

        /// <summary>BT-10 Buyer reference (Leitweg-ID for public buyers).</summary>
        [XmlElement("BuyerReference", Namespace = UblNs.Cbc, Order = 12)]
        public string? BuyerReference { get; set; }

        /// <summary>BG-14 INVOICING PERIOD.</summary>
        [XmlElement("InvoicePeriod", Namespace = UblNs.Cac, Order = 13)]
        public Period? InvoicePeriod { get; set; }

        /// <summary>BT-13 / BT-14 Purchase order and sales order reference.</summary>
        [XmlElement("OrderReference", Namespace = UblNs.Cac, Order = 14)]
        public OrderReference? OrderReference { get; set; }

        /// <summary>BG-3 PRECEDING INVOICE REFERENCE.</summary>
        [XmlElement("BillingReference", Namespace = UblNs.Cac, Order = 15)]
        public List<BillingReference> BillingReferences { get; } = new List<BillingReference>();

        /// <summary>BT-16 Despatch advice reference.</summary>
        [XmlElement("DespatchDocumentReference", Namespace = UblNs.Cac, Order = 16)]
        public DocumentReference? DespatchDocumentReference { get; set; }

        /// <summary>BT-15 Receiving advice reference.</summary>
        [XmlElement("ReceiptDocumentReference", Namespace = UblNs.Cac, Order = 17)]
        public DocumentReference? ReceiptDocumentReference { get; set; }

        /// <summary>BT-17 Tender or lot reference.</summary>
        [XmlElement("OriginatorDocumentReference", Namespace = UblNs.Cac, Order = 18)]
        public DocumentReference? OriginatorDocumentReference { get; set; }

        /// <summary>BT-12 Contract reference.</summary>
        [XmlElement("ContractDocumentReference", Namespace = UblNs.Cac, Order = 19)]
        public DocumentReference? ContractDocumentReference { get; set; }

        /// <summary>BG-24 ADDITIONAL SUPPORTING DOCUMENTS.</summary>
        [XmlElement("AdditionalDocumentReference", Namespace = UblNs.Cac, Order = 20)]
        public List<DocumentReference> AdditionalDocumentReferences { get; } = new List<DocumentReference>();

        /// <summary>BT-11 Project reference.</summary>
        [XmlElement("ProjectReference", Namespace = UblNs.Cac, Order = 21)]
        public ProjectReference? ProjectReference { get; set; }

        /// <summary>BG-4 SELLER.</summary>
        [XmlElement("AccountingSupplierParty", Namespace = UblNs.Cac, Order = 22)]
        public PartyRole AccountingSupplierParty { get; set; } = new PartyRole();

        /// <summary>BG-7 BUYER.</summary>
        [XmlElement("AccountingCustomerParty", Namespace = UblNs.Cac, Order = 23)]
        public PartyRole AccountingCustomerParty { get; set; } = new PartyRole();

        /// <summary>BG-10 PAYEE.</summary>
        [XmlElement("PayeeParty", Namespace = UblNs.Cac, Order = 24)]
        public Party? PayeeParty { get; set; }

        /// <summary>BG-11 SELLER TAX REPRESENTATIVE PARTY.</summary>
        [XmlElement("TaxRepresentativeParty", Namespace = UblNs.Cac, Order = 25)]
        public Party? TaxRepresentativeParty { get; set; }

        /// <summary>BG-13 DELIVERY INFORMATION.</summary>
        [XmlElement("Delivery", Namespace = UblNs.Cac, Order = 26)]
        public Delivery? Delivery { get; set; }

        /// <summary>BG-16 PAYMENT INSTRUCTIONS.</summary>
        [XmlElement("PaymentMeans", Namespace = UblNs.Cac, Order = 27)]
        public List<PaymentMeans> PaymentMeans { get; } = new List<PaymentMeans>();

        /// <summary>BT-20 Payment terms.</summary>
        [XmlElement("PaymentTerms", Namespace = UblNs.Cac, Order = 28)]
        public List<PaymentTerms> PaymentTerms { get; } = new List<PaymentTerms>();

        /// <summary>BG-20 DOCUMENT LEVEL ALLOWANCES / BG-21 DOCUMENT LEVEL CHARGES.</summary>
        [XmlElement("AllowanceCharge", Namespace = UblNs.Cac, Order = 29)]
        public List<AllowanceCharge> AllowanceCharges { get; } = new List<AllowanceCharge>();

        /// <summary>BT-110 Invoice total VAT amount with BG-23 VAT BREAKDOWN; a second item without breakdown holds BT-111.</summary>
        [XmlElement("TaxTotal", Namespace = UblNs.Cac, Order = 30)]
        public List<TaxTotal> TaxTotals { get; } = new List<TaxTotal>();

        /// <summary>BG-22 DOCUMENT TOTALS.</summary>
        [XmlElement("LegalMonetaryTotal", Namespace = UblNs.Cac, Order = 31)]
        public MonetaryTotal LegalMonetaryTotal { get; set; } = new MonetaryTotal();

        /// <summary>BG-25 INVOICE LINE.</summary>
        [XmlElement("InvoiceLine", Namespace = UblNs.Cac, Order = 32)]
        public List<InvoiceLine> InvoiceLines { get; } = new List<InvoiceLine>();
    }
}
