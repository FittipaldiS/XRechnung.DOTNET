using XRechnung.NET.Model;
using Xunit;

namespace XRechnung.NET.Tests;

public class FluentInvoiceTests
{
    [Fact]
    public void Build_returns_invoice_with_configured_header()
    {
        var issueDate = new DateTime(2026, 12, 1);
        var dueDate = new DateTime(2026, 12, 31);
        var invoice = new FluentInvoice()
            .InvoiceNumber("INV-1")
            .IssueDate(issueDate)
            .DueDate(dueDate)
            .BuyerReference("BUYER-1")
            .Currency("USD")
            .Build();

        Assert.Equal("INV-1", invoice.Id.Value);
        Assert.Equal(issueDate, invoice.IssueDate.Value);
        Assert.Equal(dueDate, invoice.DueDate!.Value);
        Assert.Equal("BUYER-1", invoice.BuyerReference);
        Assert.Equal("USD", invoice.DocumentCurrencyCode);
    }

    [Fact]
    public void Invoice_type_defaults_to_commercial_invoice()
    {
        Assert.Equal("380", new FluentInvoice().Build().InvoiceTypeCode);
    }

    [Fact]
    public void Invoice_type_code_can_be_set()
    {
        var invoice = new FluentInvoice().InvoiceTypeCode(InvoiceType.CreditNote).Build();

        Assert.Equal("381", invoice.InvoiceTypeCode);
    }

    [Fact]
    public void Notes_are_added_in_order()
    {
        var invoice = new FluentInvoice().Note(new[] { "First", "Second" }).Build();

        Assert.Equal(new[] { "First", "Second" }, invoice.Notes);
    }

    [Fact]
    public void Tax_currency_and_accounting_cost_are_set()
    {
        var invoice = new FluentInvoice().TaxCurrency("USD").AccountingCost("COST-1").Build();

        Assert.Equal("USD", invoice.TaxCurrencyCode);
        Assert.Equal("COST-1", invoice.AccountingCost);
    }

    [Fact]
    public void Order_reference_is_set()
    {
        var invoice = new FluentInvoice().OrderReference("PO-1").Build();

        Assert.Equal("PO-1", invoice.OrderReference!.Id.Value);
    }

    [Fact]
    public void Billing_references_are_added()
    {
        var reference = new BillingReference();
        var invoice = new FluentInvoice().BillingReference(new[] { reference }).Build();

        Assert.Same(reference, Assert.Single(invoice.BillingReferences));
    }

    [Fact]
    public void Document_references_are_set()
    {
        var invoice = new FluentInvoice()
            .DespatchAdvice("DESPATCH-1")
            .ReceivingAdvice("RECEIPT-1")
            .TenderOrLot("TENDER-1")
            .ContractReference("CONTRACT-1")
            .ProjectReference("PROJECT-1")
            .Build();

        Assert.Equal("DESPATCH-1", invoice.DespatchDocumentReference!.Id.Value);
        Assert.Equal("RECEIPT-1", invoice.ReceiptDocumentReference!.Id.Value);
        Assert.Equal("TENDER-1", invoice.OriginatorDocumentReference!.Id.Value);
        Assert.Equal("CONTRACT-1", invoice.ContractDocumentReference!.Id.Value);
        Assert.Equal("PROJECT-1", invoice.ProjectReference!.Id.Value);
    }

    [Fact]
    public void Supporting_document_is_added()
    {
        var document = new DocumentReference { Id = "DOC-1" };
        var invoice = new FluentInvoice().AddSupportingDocument(document).Build();

        Assert.Same(document, Assert.Single(invoice.AdditionalDocumentReferences));
    }

    [Fact]
    public void Seller_and_buyer_callbacks_configure_parties()
    {
        var invoice = new FluentInvoice()
            .Seller(s => s.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Seller" }))
            .Buyer(b => b.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Buyer" }))
            .Build();

        Assert.Equal("Seller", invoice.AccountingSupplierParty.Party.PartyLegalEntities[0].RegistrationName);
        Assert.Equal("Buyer", invoice.AccountingCustomerParty.Party.PartyLegalEntities[0].RegistrationName);
    }

    [Fact]
    public void Payee_and_tax_representative_are_configured()
    {
        var invoice = new FluentInvoice()
            .Payee(p => p.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Payee" }))
            .TaxRepresentative(p => p.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Representative" }))
            .Build();

        Assert.Equal("Payee", invoice.PayeeParty!.PartyLegalEntities[0].RegistrationName);
        Assert.Equal("Representative", invoice.TaxRepresentativeParty!.PartyLegalEntities[0].RegistrationName);
    }

    [Fact]
    public void Delivery_callback_is_invoked_and_delivery_is_set()
    {
        var invoked = false;
        var invoice = new FluentInvoice().Delivery(_ => invoked = true).Build();

        Assert.True(invoked);
        Assert.NotNull(invoice.Delivery);
    }

    [Fact]
    public void Pay_by_transfer_uses_sepa_default_and_account()
    {
        var invoice = new FluentInvoice().PayByTransfer("DE02120300000000202051", "Account").Build();
        var payment = Assert.Single(invoice.PaymentMeans);

        Assert.Equal("58", payment.PaymentMeansCode.Value);
        Assert.Equal("DE02120300000000202051", payment.PayeeFinancialAccount!.Id.Value);
        Assert.Equal("Account", payment.PayeeFinancialAccount.Name);
    }

    [Fact]
    public void Pay_by_transfer_accepts_another_payment_type()
    {
        var payment = Assert.Single(new FluentInvoice()
            .PayByTransfer("ACCOUNT-1", type: PaymentMeansType.CreditTransfer)
            .Build().PaymentMeans);

        Assert.Equal("30", payment.PaymentMeansCode.Value);
    }

    [Fact]
    public void Payment_means_and_terms_can_be_added()
    {
        var payment = new PaymentMeans();
        var invoice = new FluentInvoice().AddPaymentMeans(payment).PaymentTerms("Net 30").Build();

        Assert.Same(payment, Assert.Single(invoice.PaymentMeans));
        Assert.Equal("Net 30", Assert.Single(invoice.PaymentTerms).Note);
    }

    [Fact]
    public void Add_invoice_line_assigns_next_id_when_missing()
    {
        var first = new InvoiceLine();
        var second = new InvoiceLine();
        var invoice = new FluentInvoice().AddInvoiceLine(first).AddInvoiceLine(second).Build();

        Assert.Equal(new[] { "1", "2" }, invoice.InvoiceLines.Select(line => line.Id.Value));
    }

    [Fact]
    public void Generic_add_invoice_lines_configures_and_numbers_lines()
    {
        var invoice = new FluentInvoice()
            .AddInvoiceLines(new[] { "First", "Second" }, (line, name) => line.Item.Name = name)
            .Build();

        Assert.Equal(new[] { "1", "2" }, invoice.InvoiceLines.Select(line => line.Id.Value));
        Assert.Equal(new[] { "First", "Second" }, invoice.InvoiceLines.Select(line => line.Item.Name));
    }

    [Fact]
    public void Allowances_tax_totals_and_totals_are_added_or_set()
    {
        var allowance = new AllowanceCharge();
        var tax = new TaxTotal();
        var totals = new MonetaryTotal();
        var invoice = new FluentInvoice()
            .AddAllowanceCharge(allowance)
            .AddTaxTotal(tax)
            .Totals(totals)
            .Build();

        Assert.Same(allowance, Assert.Single(invoice.AllowanceCharges));
        Assert.Same(tax, Assert.Single(invoice.TaxTotals));
        Assert.Same(totals, invoice.LegalMonetaryTotal);
    }
}
