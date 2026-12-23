# XRechnung.NET

> **Work in progress.** This is a temporary README. The API may still change and the package is not published on NuGet yet.

A small, dependency-free .NET library to create German **XRechnung** e-invoices
(UBL 2.1, EN 16931, CIUS XRechnung 3.0).

## Goals

- Build an XRechnung XML file from C# without writing XML by hand.
- Keep the model close to the standard: class and property names follow the UBL elements, comments carry the BT/BG numbers of EN 16931.
- Stay out of your way: **the library does not calculate anything and does not validate unless you ask it to.**

## Not (yet) included

- ZUGFeRD / Factur-X (CII + PDF/A-3)
- Peppol BIS Billing 3.0 profile, other countries, format conversion
- UBL `CreditNote` as document root (a credit note can be written as an `Invoice` with type code `381`)
- Calculation of line amounts, VAT breakdown and totals (you provide them)

## Quick start

```csharp
using XRechnung.NET;
using XRechnung.NET.Model;
using XRechnung.NET.Validation;

// 1. your lines (amounts are yours: quantity x price, rounded as you need)
var line = new InvoiceLine();
line.Item.Name = "Beratung";
line.InvoicedQuantity = new Quantity(10, "HUR");
line.Price.PriceAmount = new Amount(95.50m, "EUR");
line.Item.ClassifiedTaxCategory.Percent = 19;
line.LineExtensionAmount = new Amount(955.00m, "EUR");

// 2. your VAT breakdown and totals
var tax = new TaxTotal { TaxAmount = new Amount(181.45m, "EUR") };
tax.TaxSubtotals.Add(new TaxSubtotal
{
    TaxableAmount = new Amount(955.00m, "EUR"),
    TaxAmount = new Amount(181.45m, "EUR"),
    TaxCategory = new TaxCategory { Id = "S", Percent = 19 }
});
var totals = new MonetaryTotal
{
    LineExtensionAmount = new Amount(955.00m, "EUR"),
    TaxExclusiveAmount = new Amount(955.00m, "EUR"),
    TaxInclusiveAmount = new Amount(1136.45m, "EUR"),
    PayableAmount = new Amount(1136.45m, "EUR")
};

// 3. the invoice
EInvoice invoice = new FluentInvoice()
    .InvoiceNumber("2026-0001")
    .IssueDate(new DateTime(2026, 12, 22))
    .DueDate(new DateTime(2027, 1, 21))
    .BuyerReference("04011000-1234512345-35")          // Leitweg-ID for public buyers
    .Seller(s =>
    {
        s.EndpointId = new Identifier("rechnung@muster.example", "EM");
        s.PostalAddress = new Address { StreetName = "Musterstraße 1", CityName = "Berlin", PostalZone = "10115",
                                        Country = new Country { IdentificationCode = "DE" } };
        s.PartyTaxSchemes.Add(new PartyTaxScheme { CompanyId = "DE123456789" });
        s.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Muster GmbH" });
        s.Contact = new Contact { Name = "Max Mustermann", Telephone = "+49 30 1234567", ElectronicMail = "max@muster.example" };
    })
    .Buyer(b =>
    {
        b.EndpointId = new Identifier("04011000-1234512345-35", "0204");
        b.PostalAddress = new Address { CityName = "Beispielhausen", PostalZone = "12345",
                                        Country = new Country { IdentificationCode = "DE" } };
        b.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Stadt Beispielhausen" });
    })
    .PayByTransfer("DE02120300000000202051")
    .PaymentTerms("Zahlbar innerhalb von 30 Tagen netto.")
    .AddInvoiceLines(new[] { line })
    .AddTaxTotal(tax)
    .Totals(totals)
    .Build();

// 4. optional: check the invoice against the rules
var issues = EInvoiceValidator.Validate(invoice);
foreach (var issue in issues) Console.WriteLine(issue);

// 5. write the XML
invoice.Save("rechnung.xml");          // or: string xml = invoice.ToXml();
```

## Main types

| Type | Purpose |
|---|---|
| `FluentInvoice` | Fluent builder: sets header fields, parties, payment, lines, VAT breakdown, totals |
| `EInvoice` | The invoice itself (UBL `Invoice`), with `ToXml()`, `Save(...)` and `FromXml(...)` |
| `InvoiceLine`, `Party`, `Address`, `TaxCategory`, `MonetaryTotal`, ... | Model classes, one per UBL aggregate |
| `EInvoiceValidator` | Optional rule checks (EN 16931, Peppol, XRechnung BR-DE) |

## Validation

Validation is **optional** and separate from creating the XML. `EInvoiceValidator` checks business rules
(mandatory fields, VAT categories, BR-DE rules, consistency of amounts) and reports each problem with its rule id.
It is a first filter and is **not** a replacement for the official validator.

Before sending an invoice, validate the XML with the official KoSIT validator and the
XRechnung configuration (XSD + Schematron).

## Status and limits

- Only the elements used by XRechnung are in the model; other UBL elements are ignored when reading XML.
- VAT categories and codes are plain strings (for example `"S"`, `"E"`, `"380"`).
- Tested on sample invoices (XML round trip and XSD validation). Not yet checked against the official KoSIT Schematron.

## License

MIT. See `LICENSE`.