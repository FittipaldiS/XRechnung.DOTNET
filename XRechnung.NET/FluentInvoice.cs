#nullable enable
using XRechnung.NET.Model;
using XRechnung.NET.Model.Enum;

namespace XRechnung.NET
{
    public class FluentInvoice
    {
        private readonly EInvoice eInvoice = new EInvoice();

        // =====================================================================
        // Header
        // =====================================================================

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
        /// BT-3 Invoice type code. Default: <see cref="InvoiceType.CommercialInvoice"/> (380).
        /// Use <see cref="InvoiceType.CorrectedInvoice"/> (384) together with <see cref="BillingReference"/> (BG-3).
        /// </summary>
        /// <param name="type">The document type.</param>
        /// <returns>The current <see cref="FluentInvoice"/> instance.</returns>
        public FluentInvoice InvoiceTypeCode(InvoiceType type = InvoiceType.CommercialInvoice)
        {
            eInvoice.InvoiceTypeCode = type.ToCode();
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
            eInvoice.TaxPointDate = taxPointDate;     // DateTime -> Date? (implicit conversion)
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

        // =====================================================================
        // References
        // =====================================================================

        /// <summary>BG-14 Invoicing period: first and last day of the service (BT-73, BT-74).</summary>
        public FluentInvoice InvoicePeriod(DateTime startDate, DateTime endDate)
        {
            eInvoice.InvoicePeriod = new Period { StartDate = startDate, EndDate = endDate };
            return this;
        }

        /// <summary>BT-13 Purchase order reference, BT-14 sales order reference (optional).</summary>
        public FluentInvoice OrderReference(string id, string? salesOrderId = null)
        {
            eInvoice.OrderReference = new OrderReference { Id = id, SalesOrderId = salesOrderId };
            return this;
        }

        /// <summary>BG-3 Preceding invoice references, prepared by the caller. Required for type code 384.</summary>
        public FluentInvoice BillingReference(IEnumerable<BillingReference> lines)
        {
            foreach (var line in lines)
            {
                eInvoice.BillingReferences.Add(line);
            }
            return this;
        }

        /// <summary>BT-16 Despatch advice reference.</summary>
        public FluentInvoice DespatchAdvice(string id)
        {
            eInvoice.DespatchDocumentReference = new DocumentReference { Id = id };
            return this;
        }

        /// <summary>BT-15 Receiving advice reference.</summary>
        public FluentInvoice ReceivingAdvice(string id)
        {
            eInvoice.ReceiptDocumentReference = new DocumentReference { Id = id };
            return this;
        }

        /// <summary>BT-17 Tender or lot reference.</summary>
        public FluentInvoice TenderOrLot(string id)
        {
            eInvoice.OriginatorDocumentReference = new DocumentReference { Id = id };
            return this;
        }

        /// <summary>BT-12 Contract reference.</summary>
        public FluentInvoice ContractReference(string id)
        {
            eInvoice.ContractDocumentReference = new DocumentReference { Id = id };
            return this;
        }

        /// <summary>BT-11 Project reference.</summary>
        public FluentInvoice ProjectReference(string id)
        {
            eInvoice.ProjectReference = new ProjectReference { Id = id };
            return this;
        }

        /// <summary>BG-24 Additional supporting documents (attachment or link), prepared by the caller.</summary>
        public FluentInvoice AddSupportingDocument(DocumentReference document)
        {
            eInvoice.AdditionalDocumentReferences.Add(document);
            return this;
        }

        // =====================================================================
        // Parties and delivery
        // =====================================================================

        /// <summary>BG-4 Seller. The action receives the seller party to fill in.</summary>
        public FluentInvoice Seller(Action<Party> configure)
        {
            configure(eInvoice.AccountingSupplierParty.Party);
            return this;
        }

        /// <summary>BG-7 Buyer. The action receives the buyer party to fill in.</summary>
        public FluentInvoice Buyer(Action<Party> configure)
        {
            configure(eInvoice.AccountingCustomerParty.Party);
            return this;
        }

        /// <summary>BG-10 Payee, only if different from the seller.</summary>
        public FluentInvoice Payee(Action<Party> configure)
        {
            var party = new Party();
            configure(party);
            eInvoice.PayeeParty = party;
            return this;
        }

        /// <summary>BG-11 Seller tax representative.</summary>
        public FluentInvoice TaxRepresentative(Action<Party> configure)
        {
            var party = new Party();
            configure(party);
            eInvoice.TaxRepresentativeParty = party;
            return this;
        }

        /// <summary>BG-13 Delivery information (date, location, party).</summary>
        public FluentInvoice Delivery(Action<Delivery> configure)
        {
            var delivery = new Delivery();
            configure(delivery);
            eInvoice.Delivery = delivery;
            return this;
        }

        // =====================================================================
        // Payment
        // =====================================================================

        /// <summary>BG-16 Payment instructions: bank transfer to the given IBAN.</summary>
        /// <param name="iban">Payment account identifier (BT-84).</param>
        /// <param name="accountName">Payment account name (BT-85), optional.</param>
        /// <param name="type">Payment means type code (BT-81). Default: SEPA credit transfer (58); use <see cref="PaymentMeansType.CreditTransfer"/> (30) outside SEPA.</param>
        public FluentInvoice PayByTransfer(string iban, string? accountName = null, PaymentMeansType type = PaymentMeansType.SepaCreditTransfer)
        {
            eInvoice.PaymentMeans.Add(new PaymentMeans
            {
                PaymentMeansCode = new Code(type.ToCode()),
                PayeeFinancialAccount = new FinancialAccount { Id = iban, Name = accountName }
            });
            return this;
        }

        /// <summary>BG-16 Payment instructions for any other means (card, direct debit...), prepared by the caller.</summary>
        public FluentInvoice AddPaymentMeans(PaymentMeans paymentMeans)
        {
            eInvoice.PaymentMeans.Add(paymentMeans);
            return this;
        }

        /// <summary>BT-20 Payment terms, free text.</summary>
        public FluentInvoice PaymentTerms(string text)
        {
            eInvoice.PaymentTerms.Add(new PaymentTerms { Note = text });
            return this;
        }

        // =====================================================================
        // Lines, allowances/charges, VAT breakdown and totals (all calculated by the caller)
        // =====================================================================

        /// <summary>
        /// Adds several invoice lines. Each line without an <c>Id</c> is numbered 1, 2, 3...
        /// (continuing after the lines already added), like <see cref="AddInvoiceLine"/>.
        /// Ids must be unique within the invoice (BR-21).
        /// </summary>
        /// <param name="lines">The invoice lines to add.</param>
        /// <returns>The current FluentInvoice instance.</returns>
        public FluentInvoice AddInvoiceLines(IEnumerable<InvoiceLine> lines)
        {
            foreach (var line in lines)
                AddInvoiceLine(line);   // numbering happens there

            return this;
        }

        /// <summary>
        /// Adds one invoice line. If the line has no <c>Id</c>, it is numbered 1, 2, 3... (continuing after the lines already added).
        /// Ids must be unique within the invoice (BR-21).
        /// </summary>
        public FluentInvoice AddInvoiceLine(InvoiceLine line)
        {
            if (string.IsNullOrWhiteSpace(line.Id.Value))
                line.Id = (eInvoice.InvoiceLines.Count + 1).ToString();
            eInvoice.InvoiceLines.Add(line);
            return this;
        }

        /// <summary>
        /// Adds one invoice line for every element of <paramref name="items"/>, e.g. the detail rows of your own invoice class.
        /// The line is created here; <paramref name="configure"/> receives the new line and the current element to fill it in.
        /// If <paramref name="configure"/> sets no <c>Id</c>, the line is numbered 1, 2, 3... (continuing after the lines already added).
        /// Ids must be unique within the invoice (BR-21); do not mix your own ids with automatic ones.
        /// </summary>
        /// <typeparam name="T">The type of your own detail row.</typeparam>
        /// <param name="items">Your detail rows.</param>
        /// <param name="configure">Copies the data of one element into the new invoice line.</param>
        public FluentInvoice AddInvoiceLines<T>(IEnumerable<T> items, Action<InvoiceLine, T> configure)
        {
            foreach (var item in items)
            {
                var line = new InvoiceLine();
                configure(line, item);
                if (string.IsNullOrWhiteSpace(line.Id.Value))
                    line.Id = (eInvoice.InvoiceLines.Count + 1).ToString();   // only if the caller did not set an Id
                eInvoice.InvoiceLines.Add(line);
            }
            return this;
        }

        /// <summary>BG-20 / BG-21 Document level allowance or charge, prepared by the caller.</summary>
        public FluentInvoice AddAllowanceCharge(AllowanceCharge allowanceCharge)
        {
            eInvoice.AllowanceCharges.Add(allowanceCharge);
            return this;
        }

        /// <summary>BG-23 VAT breakdown (BT-110, BT-116...), calculated by the caller.</summary>
        public FluentInvoice AddTaxTotal(TaxTotal taxTotal)
        {
            eInvoice.TaxTotals.Add(taxTotal);
            return this;
        }

        /// <summary>BG-22 Document totals, calculated by the caller.</summary>
        public FluentInvoice Totals(MonetaryTotal totals)
        {
            eInvoice.LegalMonetaryTotal = totals;
            return this;
        }

        /// <summary>
        /// Returns the invoice, configured for the given e-invoice format.
        /// If no format is specified, an XRechnung 3.0 (UBL) is produced.
        /// </summary>
        /// <param name="eRechnungSchemaType">The e-invoice schema to apply.</param>
        /// <returns>The configured e-invoice.</returns>
        /// <exception cref="NotSupportedException">The specified schema is not supported.</exception>
        public EInvoice Build(ERechnungSchemaType eRechnungSchemaType = ERechnungSchemaType.Xrechnung3_0)
        {
            eInvoice.SchemaType = eRechnungSchemaType;

            switch (eRechnungSchemaType)
            {
                case ERechnungSchemaType.Xrechnung3_0:
                    eInvoice.CustomizationId = EInvoice.XRechnung3CustomizationId;
                    return eInvoice;

                //case ERechnungSchemaType.XRechnung4_0:
                //    eInvoice.CustomizationId = EInvoice.XRechnung4CustomizationId;
                //    return eInvoice;

                case ERechnungSchemaType.ZugferdEN16931:
                    eInvoice.CustomizationId = EInvoice.ZugferdEN16931CustomizationId;
                    return eInvoice;

                default:
                    throw new NotSupportedException($"Schema {eRechnungSchemaType} is not supported yet.");
            }
        }
    }
}