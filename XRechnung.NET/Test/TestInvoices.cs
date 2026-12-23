using XRechnung.NET.Model;

namespace XRechnung.NET.Tests;

internal static class TestInvoices
{
    internal static EInvoice CreateInvoice()
    {
        var line = new InvoiceLine
        {
            Id = "1",
            InvoicedQuantity = new Quantity(2, "C62"),
            LineExtensionAmount = new Amount(100m, "EUR"),
            Item = new Item { Name = "Consulting" },
            Price = new Price { PriceAmount = new Amount(50m, "EUR") }
        };

        return new FluentInvoice()
            .InvoiceNumber("INV-TEST-1")
            .IssueDate(new DateTime(2026, 12, 1))
            .DueDate(new DateTime(2026, 12, 31))
            .BuyerReference("BUYER-1")
            .Seller(s =>
            {
                s.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Seller GmbH" });
                s.PostalAddress = new Address { Country = new Country { IdentificationCode = "DE" } };
            })
            .Buyer(b =>
            {
                b.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Buyer GmbH" });
                b.PostalAddress = new Address { Country = new Country { IdentificationCode = "DE" } };
            })
            .PayByTransfer("DE02120300000000202051")
            .PaymentTerms("Pay within 30 days")
            .AddInvoiceLine(line)
            .Totals(new MonetaryTotal
            {
                LineExtensionAmount = new Amount(100m, "EUR"),
                TaxExclusiveAmount = new Amount(100m, "EUR"),
                TaxInclusiveAmount = new Amount(100m, "EUR"),
                PayableAmount = new Amount(100m, "EUR")
            })
            .Build();
    }
}
