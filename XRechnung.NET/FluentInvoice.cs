using Oasis.Names.Specification.Ubl.Schema.Xsd.CommonBasicComponents._2;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;
using XRechnung.NET.Model;

namespace XRechnung.NET
{
    public class FluentInvoice
    {
        EInvoice eInvoice = new EInvoice();

        /// <summary>
        /// Sets the invoice number.
        /// </summary>
        /// <param name="invoiceNumber">The invoice number to assign.</param>
        /// <returns>The current <see cref="FluentInvoice"/> instance.</returns>
        public FluentInvoice InvoiceNumber(string invoiceNumber)
        {
            eInvoice.Id = invoiceNumber;
            return this;
        }

        /// <summary>
        /// Sets the invoice issue date.
        /// </summary>
        /// <param name="issueDate">The date the invoice was issued.</param>
        /// <returns>The current invoice builder.</returns>
        public FluentInvoice IssueDate(DateTime issueDate)
        {
            eInvoice.IssueDate = issueDate;
            return this;
        }

        /// <summary>
        /// Sets the invoice due date.
        /// </summary>
        /// <param name="dueDate">The invoice due date.</param>
        /// <returns>The current invoice instance.</returns>
        public FluentInvoice DueDate(DateTime dueDate)
        {
            eInvoice.DueDate = dueDate;
            return this;
        }

        /// <summary>
        /// Sets the invoice type code.
        /// <list type="bullet">
        ///   <item><description><c>380</c> Commercial invoice (Rechnung), the default.</description></item>
        ///   <item><description><c>381</c> Credit note (kaufmännische Gutschrift). Amounts stay positive; no reference to an earlier invoice required.</description></item>
        ///   <item><description><c>384</c> Corrected invoice (Rechnungsberichtigung). Requires the preceding invoice reference (BG-3, <see cref="BillingReferences"/>).</description></item>
        ///   <item><description><c>389</c> Self-billed invoice (Gutschrift according to § 14 (2) sentence 2 UStG), issued by the buyer.</description></item>
        ///   <item><description><c>326</c> Partial invoice; <c>875</c>, <c>876</c>, <c>877</c> partial and final construction invoices.</description></item>
        /// </list>
        /// </summary>
        /// <param name="invoiceTypeCode">The invoice type code. The default is <c>380</c>.</param>
        /// <returns>The current <see cref="FluentInvoice"/> instance.</returns>
        public FluentInvoice InvoiceTypeCode(string invoiceTypeCode = "380")
        {
            eInvoice.InvoiceTypeCode = invoiceTypeCode;
            return this;
        }

        /// <summary>
        /// Adds one or more notes to the invoice.
        /// </summary>
        /// <param name="notes">The notes to add.</param>
        /// <returns>The current invoice fluent builder.</returns>
        public FluentInvoice Note(IEnumerable<string> notes)
        {
            foreach (var note in notes)
            {
                eInvoice.Notes.Add(note);
            }
            return this;
        }

        /// <summary>
        /// BT-7 Value added tax point date: the date on which VAT becomes chargeable for the seller,
        /// if it differs from the invoice issue date (<see cref="IssueDate"/>). Optional.
        /// Mutually exclusive with BT-8 (value added tax point date code, rule BR-CO-3): use only one of the two.
        /// To state the date of delivery or service, use the delivery date (BT-72) or the invoice period (BG-14) instead.
        /// </summary>
        public FluentInvoice TaxPointDate(DateTime taxPointDate)
        {
            eInvoice.TaxPointDate = taxPointDate;     // DateTime -> Date? (conversione implicita)
            return this;
        }

        /// <summary>BT-5 Invoice currency code (ISO 4217), e.g. "EUR". Default: "EUR".</summary>
        public FluentInvoice Currency(string currencyCode)
        {
            eInvoice.DocumentCurrencyCode = currencyCode;
            return this;
        }

        /// <summary>BT-6 VAT accounting currency code (ISO 4217). Only if VAT must be stated in a currency different from BT-5.</summary>
        public FluentInvoice TaxCurrency(string currencyCode)
        {
            eInvoice.TaxCurrencyCode = currencyCode;
            return this;
        }

        /// <summary>BT-19 Buyer accounting reference (e.g. cost centre or account number of the buyer).</summary>
        public FluentInvoice AccountingCost(string accountingCost)
        {
            eInvoice.AccountingCost = accountingCost;
            return this;
        }

        /// <summary>
        /// Sets the buyer reference. "LeitwegId"
        /// </summary>
        /// <param name="buyerReference">The buyer reference .</param>
        /// <returns>The current invoice builder.</returns>
        public FluentInvoice BuyerReference(string buyerReference)
        {
            eInvoice.BuyerReference = buyerReference;
            return this;
        }

        public FluentInvoice InvoicePeriod(Date startDate , Date endDate)
        {
            eInvoice.InvoicePeriod = new Period { StartDate = startDate, EndDate = endDate };
            return this;
        }

        public FluentInvoice OrderReference(string id, string salesOrderId)
        {
            eInvoice.OrderReference = new OrderReference { Id = id, SalesOrderId = salesOrderId };
            return this;
        }

        public FluentInvoice BillingReference(IEnumerable<BillingReference> lines)
        {
            foreach (var line in lines)
            {
                eInvoice.BillingReferences.Add(line);
            }
            return this;
        }

        /// <summary>
        /// Adds invoice lines to the invoice.
        /// </summary>
        /// <remarks>Each invoice line receives a sequential ID based on the invoice's current line
        /// count.</remarks>
        /// <param name="lines">The invoice lines to add.</param>
        /// <returns>The current FluentInvoice instance.</returns>
        public FluentInvoice AddInvoiceLines(IEnumerable<InvoiceLine> lines)
        {
            foreach (var line in lines)
            {
                eInvoice.InvoiceLines.Add(line);
            }
            return this;
        }

        /// <summary>
        /// Returns the configured electronic invoice.
        /// </summary>
        /// <returns>The completed <see cref="EInvoice"/> instance.</returns>
        public EInvoice Build()
        {
            return eInvoice;
        }

    }
}
