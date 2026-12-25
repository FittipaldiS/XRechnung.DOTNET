# XRechnung.NET

Create German **XRechnung** e-invoices (UBL 2.1, EN 16931, CIUS XRechnung 3.0) in .NET with a readable fluent API.

- Builds the XML for you: the right namespaces, element order and codes.
- Fluent API with helpful XML documentation (every method names the EN 16931 field it sets, e.g. BT-3, BG-4).
- Enums for the code lists you need most (invoice type code, payment means code).
- Reads existing XRechnung (UBL Invoice) XML back into the model.
- No dependencies. Targets .NET 8 and .NET 10.

> **Status: early preview** (not on NuGet yet; automated tests run on every push). The XML is valid against the official UBL 2.1 schema. Before you send invoices to a real recipient, check them with the official KoSIT validator, see [Validate your invoice](#validate-your-invoice).

## What this package does NOT do

- **It does not calculate anything.** Line amounts, the VAT breakdown and the document totals are yours to provide. This keeps the result under your control, and the numbers in the XML are exactly the numbers you gave.
- **It does not validate.** Check your XML with the official KoSIT validator, see [Validate your invoice](#validate-your-invoice).
- No credit note document yet (`CreditNote` root element). Only `Invoice` is written.
- No ZUGFeRD / Factur-X (CII + PDF/A-3), no Peppol BIS or other countries. These are on the roadmap.
- XRechnung 4.0 and ZUGFeRD are planned. `Build(...)` with those schemas throws `NotSupportedException` for now.

## Install

> The package is not published on NuGet yet. Until then, clone the repository and reference the project.

## Quick start

```csharp
using XRechnung.NET;
using XRechnung.NET.Model;

// Your own data: here a simple list of (description, quantity, unit price)
var rows = new[]
{
    (Name: "Consulting",     Quantity: 10m, Price: 95.50m),
    (Name: "Software licence", Quantity: 2m, Price: 149.00m),
};

var fluent = new FluentInvoice()
    .InvoiceNumber("2026-0001")
    .IssueDate(new DateTime(2026, 12, 23))
    .DueDate(new DateTime(2027, 1, 22))
    .BuyerReference("04011000-1234512345-35")      // Leitweg-ID (BT-10)
    .Seller(s =>
    {
        s.EndpointId = new Identifier("billing@example.com", "EM");
        s.PostalAddress = new Address
        {
            StreetName = "Musterstrasse 1", CityName = "Berlin", PostalZone = "10115",
            Country = new Country { IdentificationCode = "DE" }
        };
        s.PartyTaxSchemes.Add(new PartyTaxScheme { CompanyId = "DE123456789" });
        s.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Example GmbH" });
        s.Contact = new Contact { Name = "Max Mustermann", Telephone = "+49 30 1234567", ElectronicMail = "max@example.com" };
    })
    .Buyer(b =>
    {
        b.EndpointId = new Identifier("04011000-1234512345-35", "0204");
        b.PostalAddress = new Address
        {
            CityName = "Beispielhausen", PostalZone = "12345",
            Country = new Country { IdentificationCode = "DE" }
        };
        b.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "City of Beispielhausen" });
    })
    .PayByTransfer("DE02120300000000202051")
    .PaymentTerms("Payable within 30 days");

// One invoice line per row. Ids are numbered 1, 2, 3... if you leave them empty.
fluent.AddInvoiceLines(rows, (line, row) =>
{
    line.Item.Name = row.Name;
    line.InvoicedQuantity = new Quantity(row.Quantity, "C62");
    line.Price.PriceAmount = new Amount(row.Price, "EUR");
    line.Item.ClassifiedTaxCategory.Percent = 19m;
    line.LineExtensionAmount = new Amount(Math.Round(row.Quantity * row.Price, 2), "EUR");
});

EInvoice invoice = fluent.Build();

// The package does not calculate: you provide the VAT breakdown and the totals.
decimal net = invoice.InvoiceLines.Sum(l => l.LineExtensionAmount.Value);
decimal vat = Math.Round(net * 0.19m, 2);

invoice.TaxTotals.Add(new TaxTotal
{
    TaxAmount = new Amount(vat, "EUR"),
    TaxSubtotals =
    {
        new TaxSubtotal
        {
            TaxableAmount = new Amount(net, "EUR"),
            TaxAmount = new Amount(vat, "EUR"),
            TaxCategory = new TaxCategory { Id = "S", Percent = 19m }
        }
    }
});
invoice.LegalMonetaryTotal = new MonetaryTotal
{
    LineExtensionAmount = new Amount(net, "EUR"),
    TaxExclusiveAmount = new Amount(net, "EUR"),
    TaxInclusiveAmount = new Amount(net + vat, "EUR"),
    PayableAmount = new Amount(net + vat, "EUR")
};

invoice.Save("invoice.xml");
Console.WriteLine("invoice.xml written");
```

`Save` also accepts a `Stream`, and `invoice.ToXml()` returns the XML as a string. Then [validate the file](#validate-your-invoice) before you send it.

## How it works

You create a `FluentInvoice`, call the methods you need, and finish with `Build()`, which returns an `EInvoice`. The `EInvoice` is the complete model: you can read and change every field directly, or call `ToXml()` or `Save(...)`.

| Area | Methods |
|---|---|
| Header | `InvoiceNumber`, `IssueDate`, `DueDate`, `InvoiceTypeCode`, `Note`, `TaxPointDate`, `Currency`, `TaxCurrency`, `AccountingCost`, `BuyerReference` |
| References | `InvoicePeriod`, `OrderReference`, `BillingReference`, `DespatchAdvice`, `ReceivingAdvice`, `TenderOrLot`, `ContractReference`, `ProjectReference`, `AddSupportingDocument` |
| Parties | `Seller`, `Buyer`, `Payee`, `TaxRepresentative`, `Delivery` |
| Payment | `PayByTransfer`, `AddPaymentMeans`, `PaymentTerms` |
| Lines and totals | `AddInvoiceLine`, `AddInvoiceLines`, `AddAllowanceCharge`, `AddTaxTotal`, `Totals` |
| Result | `Build` (optional schema argument, default XRechnung 3.0) |

### Parties

`Seller`, `Buyer`, `Payee` and `TaxRepresentative` take a small function that receives the party to fill in:

```csharp
.Seller(s =>
{
    s.PartyLegalEntities.Add(new PartyLegalEntity { RegistrationName = "Example GmbH" });
    // ...
})
```

### Invoice lines

Add lines one by one, from a list, or straight from your own data:

```csharp
fluent.AddInvoiceLine(line);                       // one line
fluent.AddInvoiceLines(listOfInvoiceLines);        // many lines
fluent.AddInvoiceLines(myRows, (line, row) => { ... });  // convert your own rows
```

A line without an `Id` is numbered 1, 2, 3... automatically. If you set the `Id` yourself, it is kept (ids must be unique, rule BR-21).

### Code lists

```csharp
.InvoiceTypeCode(InvoiceType.CommercialInvoice)                      // 380 (default)
.PayByTransfer("DE02...", type: PaymentMeansType.SepaCreditTransfer) // 58 (default)
```

`InvoiceType` contains the codes allowed by XRechnung. `PaymentMeansType` contains the full UNTDID 4461 list; `MutuallyDefined` is written as `ZZZ`.

### Validate your invoice

This package does not validate. The official check is the **KoSIT validator** with the XRechnung configuration. It needs Java and runs from the command line:

1. Download the [validator](https://github.com/itplr-kosit/validator/releases) (`validator-<version>-distribution.zip`, it contains `validationtool-<version>-standalone.jar`) and the [XRechnung configuration](https://github.com/itplr-kosit/validator-configuration-xrechnung/releases) for XRechnung 3.0.2 (`validator-configuration-xrechnung_3.0.2_<date>.zip`). Unzip both.
2. From the folder of the configuration (the one with `scenarios.xml`), run:

```
java -jar validationtool-<version>-standalone.jar -s scenarios.xml -r . -h -o report invoice.xml
```

3. Open `report/invoice-report.html`. The invoice is either accepted or rejected, with the broken rules listed (for example `BR-DE-15`).

If a command-line option is not recognised, `java -jar validationtool-<version>-standalone.jar --help` lists the current ones.

### Reading XML

```csharp
EInvoice invoice = EInvoice.FromXml(xmlString);
```

Elements that the model does not cover are ignored when reading.

## Limits

- XRechnung 3.0 (UBL Invoice) only.
- Some fields are not in the model yet (for example BT-90).
- Only the elements that XRechnung needs are in the model.

## Contributing

Issues and pull requests are welcome. Please read [CONTRIBUTING.md](CONTRIBUTING.md) first.

## License

[MIT](LICENSE.txt) © 2026 Simone Fittipaldi