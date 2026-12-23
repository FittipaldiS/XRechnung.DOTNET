using XRechnung.NET.Model;
using XRechnung.NET.Validation;
using Xunit;

namespace XRechnung.NET.Tests
{
    public class ValidatorTests
    {
        private static bool HasError(EInvoice e, string ruleId) =>
            EInvoiceValidator.Validate(e).Any(i => i.RuleId == ruleId && i.Severity == IssueSeverity.Error);

        [Fact]
        public void A_complete_invoice_has_no_errors()
        {
            var errors = EInvoiceValidator.Validate(TestInvoices.Valid()).Where(i => i.Severity == IssueSeverity.Error).ToList();

            Assert.Empty(errors);
            Assert.True(EInvoiceValidator.IsValid(TestInvoices.Valid()));
        }

        [Fact]
        public void ThrowIfInvalid_does_not_throw_for_a_valid_invoice()
        {
            EInvoiceValidator.ThrowIfInvalid(TestInvoices.Valid());
        }

        [Fact]
        public void ThrowIfInvalid_throws_with_the_issues()
        {
            var e = new FluentInvoice().Build();

            var ex = Assert.Throws<InvoiceValidationException>(() => EInvoiceValidator.ThrowIfInvalid(e));

            Assert.NotEmpty(ex.Issues);
        }

        [Fact]
        public void Missing_invoice_number_is_BR_02()
        {
            var e = TestInvoices.Valid();
            e.Id = "";
            Assert.True(HasError(e, "BR-02"));
        }

        [Fact]
        public void Missing_seller_name_is_BR_06()
        {
            var e = TestInvoices.Valid();
            e.AccountingSupplierParty.Party.PartyLegalEntities.Clear();
            Assert.True(HasError(e, "BR-06"));
        }

        [Fact]
        public void Missing_buyer_name_is_BR_07()
        {
            var e = TestInvoices.Valid();
            e.AccountingCustomerParty.Party.PartyLegalEntities.Clear();
            Assert.True(HasError(e, "BR-07"));
        }

        [Fact]
        public void No_lines_is_BR_16()
        {
            var e = TestInvoices.Valid();
            e.InvoiceLines.Clear();
            Assert.True(HasError(e, "BR-16"));
        }

        [Fact]
        public void A_line_without_id_is_BR_21()
        {
            var e = TestInvoices.Valid();
            e.InvoiceLines[0].Id = "";
            Assert.True(HasError(e, "BR-21"));
        }

        [Fact]
        public void No_payment_instructions_is_BR_DE_1()
        {
            var e = TestInvoices.Header().AddInvoiceLine(TestInvoices.Line()).Build();
            e.PaymentMeans.Clear();
            TestInvoices.AddTotals(e);
            Assert.True(HasError(e, "BR-DE-1"));
        }

        [Fact]
        public void Missing_buyer_reference_is_BR_DE_15()
        {
            var e = TestInvoices.Valid();
            e.BuyerReference = null;
            Assert.True(HasError(e, "BR-DE-15"));
        }

        [Fact]
        public void Lines_that_do_not_add_up_to_the_total_are_BR_CO_10()
        {
            var e = TestInvoices.Valid();
            e.LegalMonetaryTotal.LineExtensionAmount = new Amount(1.00m, "EUR");
            Assert.True(HasError(e, "BR-CO-10"));
        }

        [Fact]
        public void Wrong_total_with_VAT_is_BR_CO_15()
        {
            var e = TestInvoices.Valid();
            e.LegalMonetaryTotal.TaxInclusiveAmount = new Amount(1.00m, "EUR");
            Assert.True(HasError(e, "BR-CO-15"));
        }

        [Fact]
        public void Unknown_invoice_type_code_is_only_a_warning_BR_DE_17()
        {
            var e = TestInvoices.Valid();
            e.InvoiceTypeCode = "999";

            var issue = Assert.Single(EInvoiceValidator.Validate(e), i => i.RuleId == "BR-DE-17");
            Assert.Equal(IssueSeverity.Warning, issue.Severity);
        }

        [Fact]
        public void Corrected_invoice_without_preceding_invoice_reference_is_reported()
        {
            var e = TestInvoices.Valid();
            e.InvoiceTypeCode = InvoiceType.CorrectedInvoice.ToCode();

            Assert.NotEmpty(EInvoiceValidator.Validate(e).Where(i => i.Message.Contains("BG-3") || i.Message.Contains("Preceding")));
        }

        [Fact]
        public void Iban_check_accepts_a_valid_iban_and_rejects_a_wrong_one()
        {
            Assert.True(Iban.IsValid("DE02120300000000202051"));
            Assert.False(Iban.IsValid("DE02120300000000202052"));
        }

        [Fact]
        public void Validation_is_not_run_when_nobody_asks_for_it()
        {
            // an invalid invoice is still written: validation is the caller's choice
            string xml = new FluentInvoice().InvoiceNumber("X").Build().ToXml();
            Assert.Contains("<cbc:ID>X</cbc:ID>", xml);
        }
    }
}
