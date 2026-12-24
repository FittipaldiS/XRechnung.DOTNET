#nullable enable
using XRechnung.NET.Model;

namespace XRechnung.NET.Validation
{

    public static partial class EInvoiceValidator
    {
        private sealed class Context
        {
            public Context(EInvoice invoice, List<ValidationIssue> issues)
            {
                Invoice = invoice; Issues = issues;
                // BT-110: the TaxTotal in document currency (the one with a breakdown); BT-111: the one in VAT accounting currency
                DocumentTaxTotal = invoice.TaxTotals.FirstOrDefault(t => t.TaxSubtotals.Count > 0) ?? invoice.TaxTotals.FirstOrDefault();
                AccountingTaxTotal = invoice.TaxTotals.FirstOrDefault(t => t != DocumentTaxTotal && t.TaxSubtotals.Count == 0);
            }

            public EInvoice Invoice { get; }
            public List<ValidationIssue> Issues { get; }
            public Party Seller => Invoice.AccountingSupplierParty.Party;
            public Party Buyer => Invoice.AccountingCustomerParty.Party;
            public TaxTotal? DocumentTaxTotal { get; }
            public TaxTotal? AccountingTaxTotal { get; }

            public void Error(string id, string message, string? location = null) =>
                Issues.Add(new ValidationIssue(id, IssueSeverity.Error, message, location));
            public void Warning(string id, string message, string? location = null) =>
                Issues.Add(new ValidationIssue(id, IssueSeverity.Warning, message, location));
        }
    }
}
