using XRechnung.NET.Model;
using Xunit;

namespace XRechnung.NET.Tests
{
    public class FluentInvoiceTests
    {
        // ---------- header ----------

        [Fact]
        public void Header_values_end_up_in_the_invoice()
        {
            var e = new FluentInvoice()
                .InvoiceNumber("2026-0042")
                .IssueDate(new DateTime(2026, 12, 23))
                .DueDate(new DateTime(2027, 1, 22))
                .BuyerReference("04011000-1234512345-35")
                .Currency("EUR")
                .Build();

            Assert.Equal("2026-0042", e.Id.Value);
            Assert.Equal(new DateTime(2026, 12, 23), e.IssueDate.Value);
            Assert.Equal(new DateTime(2027, 1, 22), e.DueDate!.Value);
            Assert.Equal("04011000-1234512345-35", e.BuyerReference);
            Assert.Equal("EUR", e.DocumentCurrencyCode);
        }

        [Fact]
        public void Every_method_returns_the_same_builder_so_calls_can_be_chained()
        {
            var fluent = new FluentInvoice();
            Assert.Same(fluent, fluent.InvoiceNumber("1"));
            Assert.Same(fluent, fluent.IssueDate(DateTime.Today));
            Assert.Same(fluent, fluent.DueDate(DateTime.Today));
            Assert.Same(fluent, fluent.BuyerReference("x"));
            Assert.Same(fluent, fluent.PayByTransfer("DE02120300000000202051"));
            Assert.Same(fluent, fluent.AddInvoiceLine(TestInvoices.Line()));
        }

        [Fact]
        public void Build_returns_the_same_invoice_each_time()
        {
            var fluent = new FluentInvoice().InvoiceNumber("1");
            Assert.Same(fluent.Build(), fluent.Build());
        }

        // ---------- type code ----------

        [Fact]
        public void Type_code_is_380_by_default()
        {
            Assert.Equal("380", new FluentInvoice().Build().InvoiceTypeCode);
        }

        [Fact]
        public void Type_code_follows_the_enum()
        {
            Assert.Equal("384", new FluentInvoice().InvoiceTypeCode(InvoiceType.CorrectedInvoice).Build().InvoiceTypeCode);
            Assert.Equal("381", new FluentInvoice().InvoiceTypeCode(InvoiceType.CreditNote).Build().InvoiceTypeCode);
        }

        // ---------- payment ----------

        [Fact]
        public void PayByTransfer_uses_the_SEPA_code_58_by_default()
        {
            var e = new FluentInvoice().PayByTransfer("DE02120300000000202051", "Muster GmbH").Build();

            var payment = Assert.Single(e.PaymentMeans);
            Assert.Equal("58", payment.PaymentMeansCode.Value);
            Assert.Equal("DE02120300000000202051", payment.PayeeFinancialAccount!.Id.Value);
            Assert.Equal("Muster GmbH", payment.PayeeFinancialAccount.Name);
        }

        [Fact]
        public void PayByTransfer_accepts_another_payment_means_type()
        {
            var e = new FluentInvoice().PayByTransfer("CH9300762011623852957", type: PaymentMeansType.CreditTransfer).Build();
            Assert.Equal("30", e.PaymentMeans[0].PaymentMeansCode.Value);
        }

        // ---------- parties ----------

        [Fact]
        public void Seller_and_Buyer_receive_the_right_party()
        {
            var e = new FluentInvoice()
                .Seller(s => s.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Verkäufer" }))
                .Buyer(b => b.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Käufer" }))
                .Build();

            Assert.Equal("Verkäufer", e.AccountingSupplierParty.Party.PartyLegalEntities[0].RegistrationName);
            Assert.Equal("Käufer", e.AccountingCustomerParty.Party.PartyLegalEntities[0].RegistrationName);
        }

        // ---------- lines ----------

        [Fact]
        public void AddInvoiceLine_numbers_the_lines_1_2_3()
        {
            var e = new FluentInvoice()
                .AddInvoiceLine(TestInvoices.Line("A"))
                .AddInvoiceLine(TestInvoices.Line("B"))
                .AddInvoiceLine(TestInvoices.Line("C"))
                .Build();

            Assert.Equal(new[] { "1", "2", "3" }, e.InvoiceLines.Select(l => l.Id.Value).ToArray());
            Assert.Equal(new[] { "A", "B", "C" }, e.InvoiceLines.Select(l => l.Item.Name).ToArray());
        }

        [Fact]
        public void AddInvoiceLine_keeps_an_id_set_by_the_caller()
        {
            var line = TestInvoices.Line();
            line.Id = "POS-10";

            var e = new FluentInvoice().AddInvoiceLine(line).Build();

            Assert.Equal("POS-10", e.InvoiceLines[0].Id.Value);
        }

        [Fact]
        public void AddInvoiceLines_adds_a_whole_list()
        {
            var lines = new List<InvoiceLine> { TestInvoices.Line("A"), TestInvoices.Line("B") };

            var e = new FluentInvoice().AddInvoiceLines(lines).Build();

            Assert.Equal(2, e.InvoiceLines.Count);
            Assert.Equal("1", e.InvoiceLines[0].Id.Value);
            Assert.Equal("2", e.InvoiceLines[1].Id.Value);
        }

        [Fact]
        public void Generic_AddInvoiceLines_creates_one_line_per_element_of_your_own_list()
        {
            var mine = new List<(string Name, decimal Quantity, decimal Price)> { ("A", 1m, 10m), ("B", 2m, 5m), ("C", 3m, 1m) };

            var e = new FluentInvoice()
                .AddInvoiceLines(mine, (line, d) =>
                {
                    line.Item.Name = d.Name;
                    line.InvoicedQuantity = new Quantity(d.Quantity, "C62");
                    line.Price.PriceAmount = new Amount(d.Price, "EUR");
                })
                .Build();

            Assert.Equal(3, e.InvoiceLines.Count);
            Assert.Equal(new[] { "A", "B", "C" }, e.InvoiceLines.Select(l => l.Item.Name).ToArray());
            Assert.Equal(new[] { "1", "2", "3" }, e.InvoiceLines.Select(l => l.Id.Value).ToArray());
            Assert.Equal(2m, e.InvoiceLines[1].InvoicedQuantity.Value);
        }

        [Fact]
        public void Generic_AddInvoiceLines_keeps_ids_set_inside_the_lambda()
        {
            var mine = new[] { "x", "y" };

            var e = new FluentInvoice()
                .AddInvoiceLines(mine, (line, d) => { line.Id = "P-" + d; line.Item.Name = d; })
                .Build();

            Assert.Equal(new[] { "P-x", "P-y" }, e.InvoiceLines.Select(l => l.Id.Value).ToArray());
        }

        [Fact]
        public void Lines_added_in_several_calls_keep_counting()
        {
            var e = new FluentInvoice()
                .AddInvoiceLines(new[] { TestInvoices.Line("A"), TestInvoices.Line("B") })
                .AddInvoiceLine(TestInvoices.Line("C"))
                .Build();

            Assert.Equal(new[] { "1", "2", "3" }, e.InvoiceLines.Select(l => l.Id.Value).ToArray());
        }

        // ---------- the package does not calculate ----------

        [Fact]
        public void The_package_does_not_calculate_totals()
        {
            var e = new FluentInvoice().AddInvoiceLine(TestInvoices.Line()).Build();

            Assert.Empty(e.TaxTotals);
            Assert.Equal(0m, e.LegalMonetaryTotal.PayableAmount.Value);
        }
    }
}
