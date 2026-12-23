#nullable enable
using System;

namespace XRechnung.NET.Model
{
    /// <summary>
    /// BT-3 Invoice type code (UNTDID 1001). Each member has the same number as its code.
    /// These are the eight codes that XRechnung accepts (rule BR-DE-17); use <see cref="InvoiceTypeExtensions.ToCode"/>
    /// to get the text written in the XML.
    /// </summary>
    public enum InvoiceType
    {
        /// <summary>380 Commercial invoice (Rechnung). The default.</summary>
        CommercialInvoice = 380,

        /// <summary>326 Partial invoice.</summary>
        PartialInvoice = 326,

        /// <summary>384 Corrected invoice (Rechnungsberichtigung). Requires the preceding invoice reference (BG-3).</summary>
        CorrectedInvoice = 384,

        /// <summary>389 Self-billed invoice (Gutschrift according to § 14 (2) sentence 2 UStG), issued by the buyer.</summary>
        SelfBilledInvoice = 389,

        /// <summary>
        /// 381 Credit note (kaufmännische Gutschrift). Amounts stay positive.
        /// Note: in UBL a credit note is normally its own document type (root element CreditNote);
        /// this library writes the root element Invoice, so check the result with the official validator.
        /// </summary>
        CreditNote = 381,

        /// <summary>875 Partial construction invoice.</summary>
        PartialConstructionInvoice = 875,

        /// <summary>876 Partial final construction invoice.</summary>
        PartialFinalConstructionInvoice = 876,

        /// <summary>877 Final construction invoice.</summary>
        FinalConstructionInvoice = 877
    }

    public static class InvoiceTypeExtensions
    {
        /// <summary>The code as written in the XML, e.g. "380".</summary>
        public static string ToCode(this InvoiceType type) => ((int)type).ToString();
    }
}