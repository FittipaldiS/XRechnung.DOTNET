using XRechnung.NET.Model;
using XRechnung.NET.Model.Enum;
using Xunit;

namespace XRechnung.NET.Tests
{
 /// <summary>
 /// 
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
        /// <param name="fileName">Name of the XML file.</param>
        /// <param name="invoice">The invoice to write.</param>
        /// <param name="subfolder">Empty for UBL, "cii" for ZUGFeRD.</param>
        private static void Write(string fileName, EInvoice invoice, string subfolder = "")
        {
            var dir = Path.Combine(OutputDirectory, subfolder);
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, fileName);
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

        // ---------------------------------------------------------------------
        // ZUGFeRD (CII), profile EN 16931
        // ---------------------------------------------------------------------

        /// <summary>Builds the invoice as ZUGFeRD, checks that it really is CII and writes it to the subfolder "cii".</summary>
        private static void WriteCii(string fileName, FluentInvoice fluent)
        {
            var e = fluent.Build(ERechnungSchemaType.ZugferdEN16931);
            TestInvoices.AddTotals(e);

            // FromXml reads both formats, so Write alone would not notice a UBL file here
            var xml = e.ToXml();
            Assert.Contains("<rsm:CrossIndustryInvoice", xml);
            Assert.Contains("<ram:ID>" + EInvoice.ZugferdEN16931CustomizationId + "</ram:ID>", xml);
            Assert.Equal(xml, EInvoice.FromXml(xml).ToXml());   // nothing is lost when reading it back
            Assert.Contains("<ram:ApplicableHeaderTradeDelivery", xml);   // mandatory in CII D16B (KoSIT)

            Write(fileName, e, "cii");
        }

        /// <summary>All type codes: in CII the root element stays the same, only the code (BT-3) changes.</summary>
        [Theory]
        [InlineData(InvoiceType.CommercialInvoice, "380")]
        [InlineData(InvoiceType.CreditNote, "381")]
        [InlineData(InvoiceType.CorrectedInvoice, "384")]
        [InlineData(InvoiceType.SelfBilledInvoice, "389")]
        [InlineData(InvoiceType.PartialInvoice, "326")]
        [InlineData(InvoiceType.PartialConstructionInvoice, "875")]
        [InlineData(InvoiceType.PartialFinalConstructionInvoice, "876")]
        [InlineData(InvoiceType.FinalConstructionInvoice, "877")]
        public void Example_Cii_type_codes(InvoiceType type, string code)
        {
            var fluent = TypedExample("2026-0" + code, type).BillingReference(PrecedingInvoice());

            WriteCii($"type-{code}.xml", fluent);

            Assert.Contains($"<ram:TypeCode>{code}</ram:TypeCode>", fluent.Build(ERechnungSchemaType.ZugferdEN16931).ToXml());
        }

        [Fact]
        public void Example_Cii_two_vat_rates()
        {
            WriteCii("two-vat-rates.xml", ExampleHeader("2026-1002")
                .AddInvoiceLine(TestInvoices.Line())
                .AddInvoiceLine(TestInvoices.Line("Fachbuch", 2m, 24.90m, 7m)));
        }

        /// <summary>Switching to ZUGFeRD and back must not change the XRechnung.</summary>
        [Fact]
        public void Build_switches_between_UBL_and_CII()
        {
            var fluent = ExampleHeader("2026-1003").AddInvoiceLine(TestInvoices.Line());
            TestInvoices.AddTotals(fluent.Build());

            var ubl = fluent.Build().ToXml();
            var cii = fluent.Build(ERechnungSchemaType.ZugferdEN16931).ToXml();
            var ublAgain = fluent.Build().ToXml();

            Assert.Contains("<Invoice", ubl);
            Assert.Contains("<rsm:CrossIndustryInvoice", cii);
            Assert.Equal(ubl, ublAgain);
        }
    }
}