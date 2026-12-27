using System.Xml.Linq;
using Xunit;
using XRechnung.NET.Model;

namespace XRechnung.NET.Tests
{
    /// <summary>A credit note (BT-3 = 381) is written as a CreditNote document, not as an Invoice.</summary>
    public class CreditNoteTests
    {
        private static readonly XNamespace Cac = UblNs.Cac;
        private static readonly XNamespace Cbc = UblNs.Cbc;
        private static readonly DateTime Due = new DateTime(2027, 1, 22);

        private static BillingReference Original(string number) => new BillingReference
        {
            InvoiceDocumentReference = new DocumentReference { Id = number, IssueDate = new DateTime(2026, 12, 10) }
        };

        private static EInvoice CreditNote()
        {
            var e = TestInvoices.Header("2026-0004")
                .InvoiceTypeCode(InvoiceType.CreditNote)
                .DueDate(Due)
                .ProjectReference("PRJ-7")
                .ContractReference("CONTRACT-1")
                .TenderOrLot("LOT-1")
                .BillingReference(new[] { Original("2026-0001") })
                .AddInvoiceLine(TestInvoices.Line())
                .Build();
            TestInvoices.AddTotals(e);
            return e;
        }

        private static EInvoice Invoice()
        {
            var e = TestInvoices.Header("2026-0001")
                .DueDate(Due)
                .ProjectReference("PRJ-7")
                .AddInvoiceLine(TestInvoices.Line())
                .Build();
            TestInvoices.AddTotals(e);
            return e;
        }

        private static string[] ChildNames(XElement parent) =>
            parent.Elements().Select(x => x.Name.LocalName).ToArray();

        [Fact]
        public void Credit_note_has_the_CreditNote_root_and_its_own_element_names()
        {
            var root = XDocument.Parse(CreditNote().ToXml()).Root!;

            Assert.Equal("CreditNote", root.Name.LocalName);
            Assert.Equal(UblNs.CreditNote, root.Name.NamespaceName);
            Assert.Equal("381", root.Element(Cbc + "CreditNoteTypeCode")!.Value);
            Assert.Null(root.Element(Cbc + "InvoiceTypeCode"));
            Assert.NotNull(root.Element(Cac + "CreditNoteLine"));
            Assert.Null(root.Element(Cac + "InvoiceLine"));
            Assert.NotNull(root.Element(Cac + "CreditNoteLine")!.Element(Cbc + "CreditedQuantity"));
            Assert.Null(root.Element(Cac + "CreditNoteLine")!.Element(Cbc + "InvoicedQuantity"));
        }

        [Fact]
        public void Due_date_is_written_in_PaymentMeans_not_in_the_header()
        {
            var root = XDocument.Parse(CreditNote().ToXml()).Root!;

            Assert.Null(root.Element(Cbc + "DueDate"));
            Assert.Equal("2027-01-22", root.Element(Cac + "PaymentMeans")!.Element(Cbc + "PaymentDueDate")!.Value);
        }

        [Fact]
        public void Project_reference_becomes_a_supporting_document_of_type_50()
        {
            var root = XDocument.Parse(CreditNote().ToXml()).Root!;

            Assert.Null(root.Element(Cac + "ProjectReference"));
            var doc = root.Elements(Cac + "AdditionalDocumentReference").Single();
            Assert.Equal("PRJ-7", doc.Element(Cbc + "ID")!.Value);
            Assert.Equal("50", doc.Element(Cbc + "DocumentTypeCode")!.Value);
        }

        [Fact]
        public void Originator_reference_comes_after_the_supporting_documents()
        {
            var names = ChildNames(XDocument.Parse(CreditNote().ToXml()).Root!);

            Assert.True(Array.IndexOf(names, "ContractDocumentReference") < Array.IndexOf(names, "AdditionalDocumentReference"));
            Assert.True(Array.IndexOf(names, "AdditionalDocumentReference") < Array.IndexOf(names, "OriginatorDocumentReference"));
        }

        [Fact]
        public void Invoice_is_still_written_as_Invoice()
        {
            var root = XDocument.Parse(Invoice().ToXml()).Root!;

            Assert.Equal("Invoice", root.Name.LocalName);
            Assert.Equal("380", root.Element(Cbc + "InvoiceTypeCode")!.Value);
            Assert.Equal("2027-01-22", root.Element(Cbc + "DueDate")!.Value);
            Assert.Equal("PRJ-7", root.Element(Cac + "ProjectReference")!.Element(Cbc + "ID")!.Value);
            Assert.NotNull(root.Element(Cac + "InvoiceLine"));
        }

        [Fact]
        public void Writing_does_not_change_the_object()
        {
            var e = CreditNote();
            e.ToXml();

            Assert.Equal(Due, e.DueDate!.Value);
            Assert.Equal("PRJ-7", e.ProjectReference!.Id.Value);
            Assert.Null(e.PaymentMeans[0].PaymentDueDate);
            Assert.Empty(e.AdditionalDocumentReferences);
        }

        [Fact]
        public void Credit_note_can_be_read_back()
        {
            var original = CreditNote();
            var again = EInvoice.FromXml(original.ToXml());

            Assert.Equal("381", again.InvoiceTypeCode);
            Assert.Equal("2026-0004", again.Id.Value);
            Assert.Equal(Due, again.DueDate!.Value);
            Assert.Equal("PRJ-7", again.ProjectReference!.Id.Value);
            Assert.Empty(again.AdditionalDocumentReferences);
            Assert.Equal("2026-0001", again.BillingReferences.Single().InvoiceDocumentReference.Id.Value);
            Assert.Equal(original.InvoiceLines.Count, again.InvoiceLines.Count);
            Assert.Equal(original.InvoiceLines[0].InvoicedQuantity.Value, again.InvoiceLines[0].InvoicedQuantity.Value);
            Assert.Equal(original.LegalMonetaryTotal.PayableAmount.Value, again.LegalMonetaryTotal.PayableAmount.Value);
        }
    }
}