using XRechnung.NET.Interface;
using XRechnung.NET.Model;
using XRechnung.NET.Validation;

namespace XRechnung.NET
{
    public class Invoice : IInvoiceGenerateXRechnung
    {
        /// <summary>Gets the invoice data.</summary>
        public EInvoice InvoiceData { get; }

        public Invoice(string id, DateTime issueDate, DateTime dueDate, string buyerReference)
        {
            InvoiceData = new EInvoice
            {
                Id = id,
                IssueDate = issueDate,
                DueDate = dueDate,
                BuyerReference = buyerReference
            };
        }

        public IReadOnlyList<ValidationIssue> Validate() => EInvoiceValidator.Validate(InvoiceData);

        public string GenerateInvoice() => GenerateInvoice(InvoiceData);

        public string GenerateInvoice(EInvoice invoice)
        {
            EInvoiceValidator.ThrowIfInvalid(invoice);
            return invoice.ToXml();
        }

        public void GenerateInvoice(EInvoice invoice, Stream output)
        {
            EInvoiceValidator.ThrowIfInvalid(invoice);
            invoice.Save(output);
        }
    }
}