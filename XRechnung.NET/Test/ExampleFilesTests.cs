using Xunit;
using XRechnung.NET.Model;

namespace XRechnung.NET.Tests
{
    /// <summary>
    /// Writes example invoices to disk. The GitHub workflow "kosit-validation" sets XRECHNUNG_EXAMPLES_DIR
    /// and then runs the official KoSIT validator on every XML file written here.
    /// Locally the files go to "examples-generated" next to the test assembly.
    /// </summary>
    public class ExampleFilesTests
    {
        private static string OutputDirectory
        {
            get
            {
                var dir = Environment.GetEnvironmentVariable("XRECHNUNG_EXAMPLES_DIR");
                if (string.IsNullOrWhiteSpace(dir)) dir = Path.Combine(AppContext.BaseDirectory, "examples-generated");
                Directory.CreateDirectory(dir);
                return dir;
            }
        }

        /// <summary>Saves the invoice, checks that the file is there and that it can be read back.</summary>
        private static void Write(string fileName, EInvoice invoice)
        {
            var path = Path.Combine(OutputDirectory, fileName);
            invoice.Save(path);

            Assert.True(File.Exists(path));
            Assert.True(new FileInfo(path).Length > 0);

            var again = EInvoice.FromXml(File.ReadAllText(path));
            Assert.Equal(invoice.Id.Value, again.Id.Value);
            Assert.Equal(invoice.InvoiceTypeCode, again.InvoiceTypeCode);
            Assert.Equal(invoice.InvoiceLines.Count, again.InvoiceLines.Count);
        }

        /// <summary>Header of the examples. The invoicing period (BG-14) answers the KoSIT warning BR-DE-TMP-32 (date of delivery or service).</summary>
        private static FluentInvoice ExampleHeader(string number) =>
            TestInvoices.Header(number).InvoicePeriod(new DateTime(2026, 12, 1), new DateTime(2026, 12, 31));

        /// <summary>One invoice line with the given BT-3 type code. Only the code differs between these examples.</summary>
        private static FluentInvoice TypedExample(string number, InvoiceType type) =>
            ExampleHeader(number)
                .InvoiceTypeCode(type)
                .AddInvoiceLine(TestInvoices.Line());

        /// <summary>BG-3 reference to the invoice that is corrected or continued.</summary>
        private static BillingReference[] PrecedingInvoice() => new[]
        {
            new BillingReference
            {
                InvoiceDocumentReference = new DocumentReference { Id = "2026-0001", IssueDate = new DateTime(2026, 12, 10) }
            }
        };

        [Fact]
        public void Example_simple_invoice()
        {
            var e = ExampleHeader("2026-0001")
                .AddInvoiceLine(TestInvoices.Line())
                .Build();
            TestInvoices.AddTotals(e);
            Write("simple-invoice.xml", e);
        }

        [Fact]
        public void Example_two_vat_rates()
        {
            var e = ExampleHeader("2026-0002")
                .AddInvoiceLine(TestInvoices.Line())
                .AddInvoiceLine(TestInvoices.Line("Fachbuch", 2m, 24.90m, 7m))
                .Build();
            TestInvoices.AddTotals(e);
            Write("two-vat-rates.xml", e);
        }

        [Fact]
        public void Example_early_payment_discount()
        {
            // BR-DE-18: every complete Skonto statement ends with a line break
            var e = ExampleHeader("2026-0003")
                .PaymentTerms("#SKONTO#TAGE=14#PROZENT=2.00#\n")
                .AddInvoiceLine(TestInvoices.Line())
                .Build();
            TestInvoices.AddTotals(e);
            Write("early-payment-discount.xml", e);
        }

        [Fact]
        public void Example_credit_note()
        {
            // A credit note (381) is written as a CreditNote document and refers to the invoice it corrects (BG-3).
            var e = TypedExample("2026-0004", InvoiceType.CreditNote)
                .BillingReference(PrecedingInvoice())
                .Build();
            TestInvoices.AddTotals(e);
            Write("credit-note.xml", e);
        }

        // ---------------------------------------------------------------------
        // The other type codes of BR-DE-17. They stay a UBL Invoice; only BT-3 changes.
        // ---------------------------------------------------------------------

        [Fact]
        public void Example_corrected_invoice_384()
        {
            // 384 needs the preceding invoice reference (BG-3)
            var e = TypedExample("2026-0005", InvoiceType.CorrectedInvoice)
                .BillingReference(PrecedingInvoice())
                .Build();
            TestInvoices.AddTotals(e);
            Assert.Equal("384", e.InvoiceTypeCode);
            Write("type-384-corrected-invoice.xml", e);
        }

        [Fact]
        public void Example_self_billed_invoice_389()
        {
            var e = TypedExample("2026-0006", InvoiceType.SelfBilledInvoice).Build();
            TestInvoices.AddTotals(e);
            Assert.Equal("389", e.InvoiceTypeCode);
            Write("type-389-self-billed-invoice.xml", e);
        }

        [Fact]
        public void Example_partial_invoice_326()
        {
            var e = TypedExample("2026-0007", InvoiceType.PartialInvoice).Build();
            TestInvoices.AddTotals(e);
            Assert.Equal("326", e.InvoiceTypeCode);
            Write("type-326-partial-invoice.xml", e);
        }

        [Fact]
        public void Example_partial_construction_invoice_875()
        {
            var e = TypedExample("2026-0008", InvoiceType.PartialConstructionInvoice).Build();
            TestInvoices.AddTotals(e);
            Assert.Equal("875", e.InvoiceTypeCode);
            Write("type-875-partial-construction-invoice.xml", e);
        }

        [Fact]
        public void Example_partial_final_construction_invoice_876()
        {
            var e = TypedExample("2026-0009", InvoiceType.PartialFinalConstructionInvoice).Build();
            TestInvoices.AddTotals(e);
            Assert.Equal("876", e.InvoiceTypeCode);
            Write("type-876-partial-final-construction-invoice.xml", e);
        }

        [Fact]
        public void Example_final_construction_invoice_877()
        {
            var e = TypedExample("2026-0010", InvoiceType.FinalConstructionInvoice).Build();
            TestInvoices.AddTotals(e);
            Assert.Equal("877", e.InvoiceTypeCode);
            Write("type-877-final-construction-invoice.xml", e);
        }
    }
}