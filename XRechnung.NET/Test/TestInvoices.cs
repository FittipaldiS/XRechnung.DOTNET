using XRechnung.NET.Model;

namespace XRechnung.NET.Tests
{
    /// <summary>Builds the invoices used by the tests.</summary>
    internal static class TestInvoices
    {
        /// <summary>Header, seller, buyer and payment, but no lines, no VAT breakdown and no totals.</summary>
        public static FluentInvoice Header(string number = "2026-0001")
        {
            return new FluentInvoice()
                .InvoiceNumber(number)
                .IssueDate(new DateTime(2026, 12, 23))
                .DueDate(new DateTime(2027, 1, 22))
                .BuyerReference("04011000-1234512345-35")
                .Seller(s =>
                {
                    s.EndpointId = new Identifier("rechnung@muster.example", "EM");
                    s.PostalAddress = new Address
                    {
                        StreetName = "Musterstraße 1",
                        CityName = "Berlin",
                        PostalZone = "10115",
                        Country = new Country { IdentificationCode = "DE" }
                    };
                    s.PartyTaxSchemes.Add(new PartyTaxScheme { CompanyId = "DE123456789" });
                    s.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Muster GmbH" });
                    s.Contact = new Contact { Name = "Max Mustermann", Telephone = "+49 30 1234567", ElectronicMail = "max@muster.example" };
                })
                .Buyer(b =>
                {
                    b.EndpointId = new Identifier("04011000-1234512345-35", "0204");
                    b.PostalAddress = new Address
                    {
                        CityName = "Beispielhausen",
                        PostalZone = "12345",
                        Country = new Country { IdentificationCode = "DE" }
                    };
                    b.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Stadt Beispielhausen" });
                })
                .PayByTransfer("DE02120300000000202051");
        }

        /// <summary>One line: 10 hours x 95.50 = 955.00, VAT 19 % = 181.45, total 1136.45.</summary>
        public static InvoiceLine Line(string name = "Beratung", decimal quantity = 10m, decimal price = 95.50m, decimal vat = 19m)
        {
            var line = new InvoiceLine();
            line.Item.Name = name;
            line.InvoicedQuantity = new Quantity(quantity, "HUR");
            line.Price.PriceAmount = new Amount(price, "EUR");
            line.Item.ClassifiedTaxCategory.Percent = vat;
            line.LineExtensionAmount = new Amount(Math.Round(quantity * price, 2, MidpointRounding.AwayFromZero), "EUR");
            return line;
        }

        /// <summary>A complete invoice that satisfies every rule.</summary>
        public static EInvoice Valid()
        {
            var e = Header().AddInvoiceLine(Line()).Build();
            AddTotals(e);
            return e;
        }

        /// <summary>Calculates VAT breakdown and totals from the lines, as the user of the package would.</summary>
        public static void AddTotals(EInvoice e)
        {
            var tax = new TaxTotal();
            decimal net = 0, taxSum = 0;
            foreach (var group in e.InvoiceLines.GroupBy(l => l.Item.ClassifiedTaxCategory.Percent!.Value))
            {
                decimal basis = group.Sum(l => l.LineExtensionAmount.Value);
                decimal amount = Math.Round(basis * group.Key / 100m, 2, MidpointRounding.AwayFromZero);
                net += basis; taxSum += amount;
                tax.TaxSubtotals.Add(new TaxSubtotal
                {
                    TaxableAmount = new Amount(basis, "EUR"),
                    TaxAmount = new Amount(amount, "EUR"),
                    TaxCategory = new TaxCategory { Id = "S", Percent = group.Key }
                });
            }
            tax.TaxAmount = new Amount(taxSum, "EUR");
            e.TaxTotals.Add(tax);
            e.LegalMonetaryTotal = new MonetaryTotal
            {
                LineExtensionAmount = new Amount(net, "EUR"),
                TaxExclusiveAmount = new Amount(net, "EUR"),
                TaxInclusiveAmount = new Amount(net + taxSum, "EUR"),
                PayableAmount = new Amount(net + taxSum, "EUR")
            };
        }
    }
}
