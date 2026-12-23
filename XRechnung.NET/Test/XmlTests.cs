using System.Xml.Linq;
using XRechnung.NET.Model;
using Xunit;

namespace XRechnung.NET.Tests;

public class XmlTests
{
    private static readonly XNamespace InvoiceNs = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2";
    private static readonly XNamespace Cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
    private static readonly XNamespace Cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";

    [Fact]
    public void To_xml_writes_ubl_invoice_root_and_namespaces()
    {
        var document = XDocument.Parse(TestInvoices.CreateInvoice().ToXml());

        Assert.Equal(InvoiceNs + "Invoice", document.Root!.Name);
        Assert.NotNull(document.Root.Element(Cbc + "ID"));
        Assert.NotNull(document.Root.Element(Cac + "AccountingSupplierParty"));
    }

    [Fact]
    public void To_xml_writes_header_fields()
    {
        var document = XDocument.Parse(TestInvoices.CreateInvoice().ToXml());

        Assert.Equal("INV-TEST-1", document.Root!.Element(Cbc + "ID")!.Value);
        Assert.Equal("2026-12-01", document.Root.Element(Cbc + "IssueDate")!.Value);
        Assert.Equal("BUYER-1", document.Root.Element(Cbc + "BuyerReference")!.Value);
        Assert.Equal("EUR", document.Root.Element(Cbc + "DocumentCurrencyCode")!.Value);
    }

    [Fact]
    public void To_xml_writes_seller_and_buyer_names()
    {
        var document = XDocument.Parse(TestInvoices.CreateInvoice().ToXml());
        var sellerName = document.Root!.Element(Cac + "AccountingSupplierParty")!
            .Descendants(Cbc + "RegistrationName").Single().Value;
        var buyerName = document.Root.Element(Cac + "AccountingCustomerParty")!
            .Descendants(Cbc + "RegistrationName").Single().Value;

        Assert.Equal("Seller GmbH", sellerName);
        Assert.Equal("Buyer GmbH", buyerName);
    }

    [Fact]
    public void To_xml_writes_invoice_line_values()
    {
        var line = XDocument.Parse(TestInvoices.CreateInvoice().ToXml()).Root!
            .Element(Cac + "InvoiceLine")!;

        Assert.Equal("1", line.Element(Cbc + "ID")!.Value);
        Assert.Equal("2", line.Element(Cbc + "InvoicedQuantity")!.Value);
        Assert.Equal("100", line.Element(Cbc + "LineExtensionAmount")!.Value);
        Assert.Equal("Consulting", line.Element(Cac + "Item")!.Element(Cbc + "Name")!.Value);
    }

    [Fact]
    public void To_xml_writes_payment_instructions()
    {
        var payment = XDocument.Parse(TestInvoices.CreateInvoice().ToXml()).Root!
            .Element(Cac + "PaymentMeans")!;

        Assert.Equal("58", payment.Element(Cbc + "PaymentMeansCode")!.Value);
        Assert.Equal("DE02120300000000202051", payment.Element(Cac + "PayeeFinancialAccount")!
            .Element(Cbc + "ID")!.Value);
    }

    [Fact]
    public void To_xml_writes_document_totals()
    {
        var totals = XDocument.Parse(TestInvoices.CreateInvoice().ToXml()).Root!
            .Element(Cac + "LegalMonetaryTotal")!;

        Assert.Equal("100", totals.Element(Cbc + "LineExtensionAmount")!.Value);
        Assert.Equal("100", totals.Element(Cbc + "PayableAmount")!.Value);
    }

    [Fact]
    public void From_xml_round_trips_invoice_data()
    {
        var original = TestInvoices.CreateInvoice();
        var restored = EInvoice.FromXml(original.ToXml());

        Assert.Equal(original.Id.Value, restored.Id.Value);
        Assert.Equal(original.IssueDate.Value, restored.IssueDate.Value);
        Assert.Equal(original.InvoiceLines[0].Item.Name, restored.InvoiceLines[0].Item.Name);
        Assert.Equal(original.LegalMonetaryTotal.PayableAmount.Value, restored.LegalMonetaryTotal.PayableAmount.Value);
    }

    [Fact]
    public void Save_to_stream_keeps_stream_open_and_writes_readable_xml()
    {
        using var stream = new MemoryStream();
        TestInvoices.CreateInvoice().Save(stream);

        Assert.True(stream.CanWrite);
        stream.Position = 0;
        var document = XDocument.Load(stream);
        Assert.Equal("INV-TEST-1", document.Root!.Element(Cbc + "ID")!.Value);
    }
}
