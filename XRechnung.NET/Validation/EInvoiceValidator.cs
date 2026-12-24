#nullable enable
using System.Text.RegularExpressions;
using XRechnung.NET.Model;

namespace XRechnung.NET.Validation
{

    /// <summary>One broken rule.</summary>
    public sealed class ValidationIssue
    {
        public ValidationIssue(string ruleId, IssueSeverity severity, string message, string? location = null)
        {
            RuleId = ruleId; Severity = severity; Message = message; Location = location;
        }

        /// <summary>Rule identifier as in the specifications, e.g. BR-DE-15, BR-CO-15, PEPPOL-EN16931-R010.</summary>
        public string RuleId { get; }
        public IssueSeverity Severity { get; }
        public string Message { get; }
        /// <summary>Where it was found, e.g. "InvoiceLine 2". Null for the invoice as a whole.</summary>
        public string? Location { get; }

        public override string ToString() =>
            "[" + RuleId + "] (" + Severity + ") " + Message + (Location == null ? "" : " @ " + Location);
    }

    /// <summary>
    /// Checks an <see cref="EInvoice"/> against rules of EN 16931, Peppol BIS Billing 3.0 and the German CIUS XRechnung 3.0.
    /// Written from the published rule descriptions (Spezifikation XRechnung 3.0.2); it is a first filter with readable messages,
    /// not a replacement for the official KoSIT validator with its Schematron. See the list of implemented rules in the summary of each method.
    /// </summary>
    public static partial class EInvoiceValidator
    {
        private static readonly string[] AllowedTypeCodes = { "326", "380", "384", "389", "381", "875", "876", "877" };
        private static readonly string[] CategoriesNeedingSellerTaxId = { "S", "Z", "E", "AE", "K", "G", "L", "M" };
        private static readonly string[] CreditTransfer = { "30", "58" };
        private static readonly string[] CardPayment = { "48", "54", "55" };
        private static readonly string[] DirectDebit = { "59" };

        // category code -> prefix of its EN 16931 rules
        private static readonly Dictionary<string, string> CategoryPrefix = new Dictionary<string, string>
        {
            ["S"] = "BR-S",
            ["Z"] = "BR-Z",
            ["E"] = "BR-E",
            ["AE"] = "BR-AE",
            ["K"] = "BR-IC",
            ["G"] = "BR-G",
            ["O"] = "BR-O",
            ["L"] = "BR-IG",
            ["M"] = "BR-IP"
        };

        /// <summary>Returns every broken rule (empty list: nothing found).</summary>
        public static IReadOnlyList<ValidationIssue> Validate(EInvoice invoice, RuleSets rules = RuleSets.All)
        {
            if (invoice == null) throw new ArgumentNullException(nameof(invoice));
            var issues = new List<ValidationIssue>();
            var c = new Context(invoice, issues);
            if (rules.HasFlag(RuleSets.En16931)) CheckEn16931(c);
            if (rules.HasFlag(RuleSets.Peppol)) CheckPeppol(c);
            if (rules.HasFlag(RuleSets.XRechnung)) CheckXRechnung(c);
            return issues;
        }

        public static bool IsValid(EInvoice invoice, RuleSets rules = RuleSets.All) =>
            Validate(invoice, rules).All(i => i.Severity != IssueSeverity.Error);

        /// <summary>Throws <see cref="InvoiceValidationException"/> if a rule of severity Error is broken.</summary>
        public static void ThrowIfInvalid(EInvoice invoice, RuleSets rules = RuleSets.All)
        {
            var errors = Validate(invoice, rules).Where(i => i.Severity == IssueSeverity.Error).ToList();
            if (errors.Count > 0) throw new InvoiceValidationException(errors);
        }

        // =====================================================================
        // EN 16931
        // =====================================================================

        private static void CheckEn16931(Context c)
        {
            var inv = c.Invoice;
            var seller = c.Seller;
            var buyer = c.Buyer;

            if (Blank(inv.Id.Value)) c.Error("BR-02", "An Invoice shall have an Invoice number (BT-1).");
            if (inv.IssueDate.Value == default) c.Error("BR-03", "An Invoice shall have an Invoice issue date (BT-2).");
            if (Blank(inv.InvoiceTypeCode)) c.Error("BR-04", "An Invoice shall have an Invoice type code (BT-3).");
            if (Blank(inv.DocumentCurrencyCode)) c.Error("BR-05", "An Invoice shall have an Invoice currency code (BT-5).");

            if (Blank(seller.PartyLegalEntities.FirstOrDefault()?.RegistrationName)) c.Error("BR-06", "An Invoice shall contain the Seller name (BT-27).");
            if (Blank(buyer.PartyLegalEntities.FirstOrDefault()?.RegistrationName)) c.Error("BR-07", "An Invoice shall contain the Buyer name (BT-44).");
            if (seller.PostalAddress == null) c.Error("BR-08", "An Invoice shall contain the Seller postal address (BG-5).");
            else if (Blank(seller.PostalAddress.Country?.IdentificationCode)) c.Error("BR-09", "The Seller postal address shall contain a Seller country code (BT-40).");
            if (buyer.PostalAddress == null) c.Error("BR-10", "An Invoice shall contain the Buyer postal address (BG-8).");
            else if (Blank(buyer.PostalAddress.Country?.IdentificationCode)) c.Error("BR-11", "The Buyer postal address shall contain a Buyer country code (BT-55).");

            if (inv.InvoiceLines.Count == 0) c.Error("BR-16", "An Invoice shall have at least one Invoice line (BG-25).");

            var totals = inv.LegalMonetaryTotal;
            var cur = inv.DocumentCurrencyCode;

            // ---- lines
            for (var i = 0; i < inv.InvoiceLines.Count; i++)
            {
                var l = inv.InvoiceLines[i];
                var loc = "InvoiceLine " + (Blank(l.Id.Value) ? (i + 1).ToString() : l.Id.Value);
                if (Blank(l.Id.Value)) c.Error("BR-21", "Each Invoice line shall have an Invoice line identifier (BT-126).", loc);
                if (Blank(l.InvoicedQuantity.UnitCode)) c.Error("BR-23", "An Invoiced quantity shall have a unit of measure code (BT-130).", loc);
                if (Blank(l.Item.Name)) c.Error("BR-25", "Each Invoice line shall contain the Item name (BT-153).", loc);
                if (l.Price.PriceAmount.Value < 0) c.Error("BR-27", "The Item net price (BT-146) shall NOT be negative.", loc);
                foreach (var d in l.Price.AllowanceCharges)
                    if (d.BaseAmount != null && d.BaseAmount.Value < 0) c.Error("BR-28", "The Item gross price (BT-148) shall NOT be negative.", loc);
                if (Blank(l.Item.ClassifiedTaxCategory.Id.Value)) c.Error("BR-CO-4", "Each Invoice line shall be categorized with an Invoiced item VAT category code (BT-151).", loc);
                if (l.Item.StandardItemIdentification != null && !Blank(l.Item.StandardItemIdentification.Id.Value) && Blank(l.Item.StandardItemIdentification.Id.SchemeId))
                    c.Error("BR-64", "The Item standard identifier (BT-157) shall have a Scheme identifier.", loc);
                foreach (var k in l.Item.CommodityClassifications)
                    if (!Blank(k.ItemClassificationCode.Value) && Blank(k.ItemClassificationCode.ListId))
                        c.Error("BR-65", "The Item classification identifier (BT-158) shall have a Scheme identifier.", loc);
            }

            foreach (var doc in inv.AdditionalDocumentReferences)
                if (Blank(doc.Id.Value)) c.Error("BR-52", "Each Additional supporting document (BG-24) shall contain a Supporting document reference (BT-122).");

            foreach (var pm in inv.PaymentMeans)
                if (CreditTransfer.Contains(pm.PaymentMeansCode.Value) && pm.PayeeFinancialAccount != null && Blank(pm.PayeeFinancialAccount.Id.Value))
                    c.Error("BR-50", "A Payment account identifier (BT-84) shall be present if CREDIT TRANSFER (BG-17) information is provided.");

            if (c.Seller.EndpointId != null && !Blank(c.Seller.EndpointId.Value) && Blank(c.Seller.EndpointId.SchemeId))
                c.Error("BR-62", "The Seller electronic address (BT-34) shall have a Scheme identifier.");
            if (c.Buyer.EndpointId != null && !Blank(c.Buyer.EndpointId.Value) && Blank(c.Buyer.EndpointId.SchemeId))
                c.Error("BR-63", "The Buyer electronic address (BT-49) shall have a Scheme identifier.");

            // ---- document level allowances / charges
            foreach (var ac in inv.AllowanceCharges)
            {
                var kind = ac.ChargeIndicator ? "charge" : "allowance";
                var code = ac.ChargeIndicator ? "BR-CO-" : "BR-CO-";
                if (ac.TaxCategory == null || Blank(ac.TaxCategory.Id.Value))
                    c.Error(ac.ChargeIndicator ? "BR-37" : "BR-32", "Each document level " + kind + " shall have a VAT category code.");
                if (Blank(ac.AllowanceChargeReason) && Blank(ac.AllowanceChargeReasonCode))
                    c.Error(ac.ChargeIndicator ? "BR-CO-22" : "BR-CO-21", "Each document level " + kind + " shall have a reason or a reason code.");
                _ = code;
            }
            foreach (var l in inv.InvoiceLines)
                foreach (var ac in l.AllowanceCharges)
                    if (Blank(ac.AllowanceChargeReason) && Blank(ac.AllowanceChargeReasonCode))
                        c.Error(ac.ChargeIndicator ? "BR-CO-24" : "BR-CO-23", "Each invoice line " + (ac.ChargeIndicator ? "charge" : "allowance") + " shall have a reason or a reason code.", "InvoiceLine " + l.Id.Value);

            if (inv.TaxPointDate != null && inv.InvoicePeriod != null && !Blank(inv.InvoicePeriod.DescriptionCode))
                c.Error("BR-CO-3", "Value added tax point date (BT-7) and Value added tax point date code (BT-8) are mutually exclusive.");

            // ---- totals
            var sumLines = inv.InvoiceLines.Sum(l => l.LineExtensionAmount.Value);
            var sumAllow = inv.AllowanceCharges.Where(a => !a.ChargeIndicator).Sum(a => a.Amount.Value);
            var sumCharge = inv.AllowanceCharges.Where(a => a.ChargeIndicator).Sum(a => a.Amount.Value);
            var prepaid = totals.PrepaidAmount?.Value ?? 0m;
            var rounding = totals.PayableRoundingAmount?.Value ?? 0m;

            if (!Close(totals.LineExtensionAmount.Value, sumLines))
                c.Error("BR-CO-10", "Sum of Invoice line net amount (BT-106) = Σ Invoice line net amount (BT-131). Found " + Fmt(totals.LineExtensionAmount.Value) + ", lines add up to " + Fmt(sumLines) + ".");
            if (!Close(totals.AllowanceTotalAmount?.Value ?? 0m, sumAllow))
                c.Error("BR-CO-11", "Sum of allowances on document level (BT-107) = Σ Document level allowance amount (BT-92). Found " + Fmt(totals.AllowanceTotalAmount?.Value ?? 0m) + ", allowances add up to " + Fmt(sumAllow) + ".");
            if (!Close(totals.ChargeTotalAmount?.Value ?? 0m, sumCharge))
                c.Error("BR-CO-12", "Sum of charges on document level (BT-108) = Σ Document level charge amount (BT-99). Found " + Fmt(totals.ChargeTotalAmount?.Value ?? 0m) + ", charges add up to " + Fmt(sumCharge) + ".");
            var expectedNet = totals.LineExtensionAmount.Value - (totals.AllowanceTotalAmount?.Value ?? 0m) + (totals.ChargeTotalAmount?.Value ?? 0m);
            if (!Close(totals.TaxExclusiveAmount.Value, expectedNet))
                c.Error("BR-CO-13", "Invoice total amount without VAT (BT-109) = BT-106 - BT-107 + BT-108. Found " + Fmt(totals.TaxExclusiveAmount.Value) + ", expected " + Fmt(expectedNet) + ".");

            var vatTotal = c.DocumentTaxTotal;
            var vatAmount = vatTotal?.TaxAmount.Value ?? 0m;
            if (vatTotal != null && vatTotal.TaxSubtotals.Count > 0 && !Close(vatAmount, vatTotal.TaxSubtotals.Sum(s => s.TaxAmount.Value)))
                c.Error("BR-CO-14", "Invoice total VAT amount (BT-110) = Σ VAT category tax amount (BT-117). Found " + Fmt(vatAmount) + ", breakdown adds up to " + Fmt(vatTotal.TaxSubtotals.Sum(s => s.TaxAmount.Value)) + ".");
            if (!Close(totals.TaxInclusiveAmount.Value, totals.TaxExclusiveAmount.Value + vatAmount))
                c.Error("BR-CO-15", "Invoice total amount with VAT (BT-112) = BT-109 + BT-110. Found " + Fmt(totals.TaxInclusiveAmount.Value) + ", expected " + Fmt(totals.TaxExclusiveAmount.Value + vatAmount) + ".");
            var expectedPayable = totals.TaxInclusiveAmount.Value - prepaid + rounding;
            if (!Close(totals.PayableAmount.Value, expectedPayable))
                c.Error("BR-CO-16", "Amount due for payment (BT-115) = BT-112 - BT-113 + BT-114. Found " + Fmt(totals.PayableAmount.Value) + ", expected " + Fmt(expectedPayable) + ".");

            if (inv.InvoiceLines.Count > 0 && (vatTotal == null || vatTotal.TaxSubtotals.Count == 0))
                c.Error("BR-CO-18", "An Invoice shall at least have one VAT breakdown group (BG-23).");

            if (totals.PayableAmount.Value > 0 && inv.DueDate == null && inv.PaymentTerms.Count == 0)
                c.Error("BR-CO-25", "In case the Amount due for payment (BT-115) is positive, either the Payment due date (BT-9) or the Payment terms (BT-20) shall be present.");

            if (seller.PartyIdentifications.Count == 0
                && seller.PartyLegalEntities.All(p => p.CompanyId == null || Blank(p.CompanyId.Value))
                && !seller.PartyTaxSchemes.Any(t => t.TaxScheme.Id.Value == "VAT"))
                c.Error("BR-CO-26", "The Seller shall have a Seller identifier (BT-29), a Seller legal registration identifier (BT-30) or a Seller VAT identifier (BT-31).");

            if (vatTotal != null)
                foreach (var s in vatTotal.TaxSubtotals)
                {
                    if (s.TaxCategory.Percent != null
                        && !Close(s.TaxAmount.Value, Math.Round(s.TaxableAmount.Value * s.TaxCategory.Percent.Value / 100m, 2, MidpointRounding.AwayFromZero)))
                        c.Error("BR-CO-17", "VAT category tax amount (BT-117) = BT-116 x BT-119 / 100, rounded to two decimals. Category " + s.TaxCategory.Id.Value + ": found " + Fmt(s.TaxAmount.Value) + ".");
                }

            CheckVatCategories(c, cur);
        }

        private static void CheckVatCategories(Context c, string currency)
        {
            var inv = c.Invoice;
            var subtotals = c.DocumentTaxTotal?.TaxSubtotals ?? new List<TaxSubtotal>();

            foreach (var pair in CategoryPrefix)
            {
                var cat = pair.Key;
                var p = pair.Value;
                var lines = inv.InvoiceLines.Where(l => l.Item.ClassifiedTaxCategory.Id.Value == cat).ToList();
                var docAllow = inv.AllowanceCharges.Where(a => !a.ChargeIndicator && a.TaxCategory?.Id.Value == cat).ToList();
                var docCharge = inv.AllowanceCharges.Where(a => a.ChargeIndicator && a.TaxCategory?.Id.Value == cat).ToList();
                var used = lines.Count > 0 || docAllow.Count > 0 || docCharge.Count > 0;
                var subs = subtotals.Where(s => s.TaxCategory.Id.Value == cat).ToList();

                if (used && subs.Count == 0)
                    c.Error(p + "-1", "An Invoice that contains a line, allowance or charge with VAT category code " + cat + " shall contain a VAT breakdown group (BG-23) with that category code.");
                if (subs.Count > 1 && cat != "S" && cat != "L" && cat != "M")
                    c.Error(p + "-" + (cat == "O" ? "9" : "6"), "An Invoice shall contain only one VAT breakdown group with VAT category code " + cat + ".");

                // rate of lines, document allowances/charges
                foreach (var l in lines)
                    CheckRate(c, p, cat, l.Item.ClassifiedTaxCategory.Percent, "InvoiceLine " + l.Id.Value);
                foreach (var a in docAllow.Concat(docCharge))
                    CheckRate(c, p, cat, a.TaxCategory!.Percent, "document level " + (a.ChargeIndicator ? "charge" : "allowance"));

                foreach (var s in subs)
                {
                    var rate = s.TaxCategory.Percent?.Value;
                    CheckRate(c, p, cat, s.TaxCategory.Percent, "VAT breakdown");

                    // BR-x-8: taxable amount of a breakdown = Σ line nets + Σ charges - Σ allowances of that category and rate
                    var sameRate = new Func<Number?, bool>(n => (n?.Value) == rate);
                    var taxable = lines.Where(l => sameRate(l.Item.ClassifiedTaxCategory.Percent)).Sum(l => l.LineExtensionAmount.Value)
                                  + docCharge.Where(a => sameRate(a.TaxCategory!.Percent)).Sum(a => a.Amount.Value)
                                  - docAllow.Where(a => sameRate(a.TaxCategory!.Percent)).Sum(a => a.Amount.Value);
                    if (!Close(s.TaxableAmount.Value, taxable))
                        c.Error(p + "-8", "For each " + cat + " rate" + (rate.HasValue ? " (" + Fmt(rate.Value) + "%)" : "") + ", the VAT category taxable amount (BT-116) shall equal the sum of the line net amounts plus charges minus allowances. Found " + Fmt(s.TaxableAmount.Value) + ", expected " + Fmt(taxable) + ".");

                    if (cat != "S" && cat != "L" && cat != "M" && s.TaxAmount.Value != 0m)
                        c.Error(p + "-9", "The VAT category tax amount (BT-117) shall be 0 for VAT category code " + cat + ".");

                    if ((cat == "E" || cat == "AE" || cat == "K" || cat == "G" || cat == "O")
                        && Blank(s.TaxCategory.TaxExemptionReason) && Blank(s.TaxCategory.TaxExemptionReasonCode))
                        c.Error(p + "-10", "A VAT breakdown with VAT category code " + cat + " shall have a VAT exemption reason code (BT-121) or a VAT exemption reason text (BT-120).");
                }

                if (cat == "K" && used)
                {
                    if (inv.Delivery?.ActualDeliveryDate == null && inv.InvoicePeriod == null && !inv.InvoiceLines.Any(l => l.InvoicePeriod != null))
                        c.Error("BR-IC-11", "With VAT category code K (intra-community supply) the Actual delivery date (BT-72) or the Invoicing period (BG-14) shall not be blank.");
                    if (Blank(inv.Delivery?.DeliveryLocation?.Address?.Country?.IdentificationCode))
                        c.Error("BR-IC-12", "With VAT category code K (intra-community supply) the Deliver to country code (BT-80) shall not be blank.");
                }
            }
        }

        private static void CheckRate(Context c, string prefix, string cat, Number? percent, string where)
        {
            var id = prefix + "-5";
            switch (cat)
            {
                case "S":
                    if (percent == null || percent.Value <= 0m) c.Error(id, "With VAT category code S the VAT rate shall be greater than 0.", where);
                    break;
                case "Z":
                case "E":
                case "AE":
                case "K":
                case "G":
                    if (percent == null || percent.Value != 0m) c.Error(id, "With VAT category code " + cat + " the VAT rate shall be 0.", where);
                    break;
                case "O":
                    if (percent != null) c.Error("BR-O-5", "With VAT category code O no VAT rate shall be present.", where);
                    break;
            }
        }

        // =====================================================================
        // Peppol BIS Billing 3.0 rules adopted by XRechnung 3.0 (chapter 12.5)
        // =====================================================================

        private static void CheckPeppol(Context c)
        {
            var inv = c.Invoice;

            if (Blank(inv.ProfileId)) c.Error("PEPPOL-EN16931-R001", "Business process type (BT-23) must be provided.");
            if (!Blank(inv.TaxCurrencyCode) && string.Equals(inv.TaxCurrencyCode, inv.DocumentCurrencyCode, StringComparison.OrdinalIgnoreCase))
                c.Error("PEPPOL-EN16931-R005", "VAT accounting currency code (BT-6) MUST be different from invoice currency code (BT-5).");
            if (c.Buyer.EndpointId == null || Blank(c.Buyer.EndpointId.Value)) c.Error("PEPPOL-EN16931-R010", "Buyer electronic address (BT-49) MUST be provided.");
            if (c.Seller.EndpointId == null || Blank(c.Seller.EndpointId.Value)) c.Error("PEPPOL-EN16931-R020", "Seller electronic address (BT-34) MUST be provided.");

            foreach (var ac in inv.AllowanceCharges) CheckAllowanceCharge(c, ac, "document level");
            foreach (var l in inv.InvoiceLines)
                foreach (var ac in l.AllowanceCharges) CheckAllowanceCharge(c, ac, "InvoiceLine " + l.Id.Value);

            // R055: both VAT totals have the same sign
            if (c.DocumentTaxTotal != null && c.AccountingTaxTotal != null
                && Math.Sign(c.DocumentTaxTotal.TaxAmount.Value) * Math.Sign(c.AccountingTaxTotal.TaxAmount.Value) < 0)
                c.Error("PEPPOL-EN16931-R055", "Invoice total VAT amount (BT-110) and Invoice total VAT amount in accounting currency (BT-111) must have the same operational sign.");

            foreach (var pm in inv.PaymentMeans)
                if (pm.PaymentMandate != null && Blank(pm.PaymentMandate.Id?.Value))
                    c.Error("PEPPOL-EN16931-R061", "Mandate reference identifier (BT-89) must be provided for direct debit.");

            foreach (var l in inv.InvoiceLines)
            {
                var loc = "InvoiceLine " + l.Id.Value;
                var price = l.Price;

                if (price.BaseQuantity != null)
                {
                    if (price.BaseQuantity.Value <= 0m)
                        c.Error("PEPPOL-EN16931-R121", "Item price base quantity (BT-149) must be a positive number above zero.", loc);
                    if (!string.IsNullOrEmpty(price.BaseQuantity.UnitCode)
                        && !string.Equals(price.BaseQuantity.UnitCode, l.InvoicedQuantity.UnitCode, StringComparison.Ordinal))
                        c.Error("PEPPOL-EN16931-R130", "Unit code of price base quantity (BT-150) must be same as invoiced quantity (BT-130).", loc);
                }

                // R046: net price = gross price - price discount
                var discount = price.AllowanceCharges.FirstOrDefault(a => !a.ChargeIndicator);
                if (discount?.BaseAmount != null && !Close(price.PriceAmount.Value, discount.BaseAmount.Value - discount.Amount.Value, 0.000001m))
                    c.Error("PEPPOL-EN16931-R046", "Item net price (BT-146) must equal Item gross price (BT-148) minus Item price discount (BT-147).", loc);

                // R120: line net amount
                if (price.BaseQuantity == null || price.BaseQuantity.Value > 0m)
                {
                    var baseQty = price.BaseQuantity?.Value ?? 1m;
                    var expected = l.InvoicedQuantity.Value * (price.PriceAmount.Value / baseQty)
                                   + l.AllowanceCharges.Where(a => a.ChargeIndicator).Sum(a => a.Amount.Value)
                                   - l.AllowanceCharges.Where(a => !a.ChargeIndicator).Sum(a => a.Amount.Value);
                    if (!Close(l.LineExtensionAmount.Value, expected))
                        c.Error("PEPPOL-EN16931-R120", "Invoice line net amount (BT-131) must equal quantity x (net price / base quantity) + charges - allowances. Found " + Fmt(l.LineExtensionAmount.Value) + ", expected " + Fmt(expected) + ".", loc);
                }

                // R110 / R111: line period inside the invoice period
                var ip = inv.InvoicePeriod;
                if (ip != null && l.InvoicePeriod != null)
                {
                    if (ip.StartDate != null && l.InvoicePeriod.StartDate != null && l.InvoicePeriod.StartDate.Value < ip.StartDate.Value)
                        c.Error("PEPPOL-EN16931-R110", "Start date of line period (BT-134) must be within invoice period.", loc);
                    if (ip.EndDate != null && l.InvoicePeriod.EndDate != null && l.InvoicePeriod.EndDate.Value > ip.EndDate.Value)
                        c.Error("PEPPOL-EN16931-R111", "End date of line period (BT-135) must be within invoice period.", loc);
                }
            }
        }

        private static void CheckAllowanceCharge(Context c, AllowanceCharge ac, string where)
        {
            if (ac.BaseAmount != null && ac.MultiplierFactorNumeric != null)
            {
                var expected = ac.BaseAmount.Value * ac.MultiplierFactorNumeric.Value / 100m;
                if (!Close(ac.Amount.Value, expected))
                    c.Error("PEPPOL-EN16931-R040", "Allowance/charge amount must equal base amount * percentage/100 if base amount and percentage exists. Found " + Fmt(ac.Amount.Value) + ", expected " + Fmt(expected) + ".", where);
            }
            if (ac.MultiplierFactorNumeric != null && ac.BaseAmount == null)
                c.Error("PEPPOL-EN16931-R041", "Allowance/charge base amount MUST be provided when allowance/charge percentage is provided.", where);
            if (ac.BaseAmount != null && ac.MultiplierFactorNumeric == null)
                c.Error("PEPPOL-EN16931-R042", "Allowance/charge percentage MUST be provided when allowance/charge base amount is provided.", where);
        }

        // =====================================================================
        // German CIUS XRechnung 3.0 (BR-DE-xx)
        // =====================================================================

        private static void CheckXRechnung(Context c)
        {
            var inv = c.Invoice;
            var seller = c.Seller;
            var buyer = c.Buyer;

            if (inv.PaymentMeans.Count == 0) c.Error("BR-DE-1", "An Invoice must contain payment instructions (BG-16).");

            if (seller.Contact == null) c.Error("BR-DE-2", "The group Seller contact (BG-6) must be transmitted.");
            if (Blank(seller.PostalAddress?.CityName)) c.Error("BR-DE-3", "Seller city (BT-37) must be transmitted.");
            if (Blank(seller.PostalAddress?.PostalZone)) c.Error("BR-DE-4", "Seller post code (BT-38) must be transmitted.");
            if (seller.Contact != null)
            {
                if (Blank(seller.Contact.Name)) c.Error("BR-DE-5", "Seller contact point (BT-41) must be transmitted.");
                if (Blank(seller.Contact.Telephone)) c.Error("BR-DE-6", "Seller contact telephone number (BT-42) must be transmitted.");
                if (Blank(seller.Contact.ElectronicMail)) c.Error("BR-DE-7", "Seller contact email address (BT-43) must be transmitted.");
                if (!Blank(seller.Contact.Telephone) && seller.Contact.Telephone!.Count(char.IsDigit) < 3)
                    c.Warning("BR-DE-27", "A valid telephone number (BT-42) should contain at least three digits.");
                if (!Blank(seller.Contact.ElectronicMail) && !EmailPattern.IsMatch(seller.Contact.ElectronicMail!.Trim()))
                    c.Warning("BR-DE-28", "Seller contact email address (BT-43) should be a valid e-mail address.");
            }

            if (Blank(buyer.PostalAddress?.CityName)) c.Error("BR-DE-8", "Buyer city (BT-52) must be transmitted.");
            if (Blank(buyer.PostalAddress?.PostalZone)) c.Error("BR-DE-9", "Buyer post code (BT-53) must be transmitted.");

            var deliveryAddress = inv.Delivery?.DeliveryLocation?.Address;
            if (deliveryAddress != null)
            {
                if (Blank(deliveryAddress.CityName)) c.Error("BR-DE-10", "Deliver to city (BT-77) must be transmitted if a deliver to address (BG-15) is given.");
                if (Blank(deliveryAddress.PostalZone)) c.Error("BR-DE-11", "Deliver to post code (BT-78) must be transmitted if a deliver to address (BG-15) is given.");
            }

            // BR-DE-14: VAT rate on every breakdown (category O has no rate)
            foreach (var s in c.DocumentTaxTotal?.TaxSubtotals ?? new List<TaxSubtotal>())
                if (s.TaxCategory.Id.Value != "O" && s.TaxCategory.Percent == null)
                    c.Error("BR-DE-14", "VAT category rate (BT-119) must be transmitted.", "VAT breakdown " + s.TaxCategory.Id.Value);

            if (Blank(inv.BuyerReference)) c.Error("BR-DE-15", "Buyer reference (BT-10) must be transmitted (Leitweg-ID for public buyers).");

            var usedCategories = inv.InvoiceLines.Select(l => l.Item.ClassifiedTaxCategory.Id.Value)
                .Concat(inv.AllowanceCharges.Select(a => a.TaxCategory?.Id.Value ?? ""))
                .ToList();
            if (usedCategories.Any(u => CategoriesNeedingSellerTaxId.Contains(u))
                && !seller.PartyTaxSchemes.Any(t => (t.TaxScheme.Id.Value == "VAT" || t.TaxScheme.Id.Value == "FC") && !Blank(t.CompanyId.Value))
                && inv.TaxRepresentativeParty == null)
                c.Error("BR-DE-16", "With VAT categories S, Z, E, AE, K, G, L or M, the Seller VAT identifier (BT-31), tax registration identifier (BT-32) or Seller tax representative party (BG-11) must be transmitted.");

            if (!AllowedTypeCodes.Contains(inv.InvoiceTypeCode))
                c.Warning("BR-DE-17", "Invoice type code (BT-3) should be one of " + string.Join(", ", AllowedTypeCodes) + ". Found " + inv.InvoiceTypeCode + ".");

            foreach (var t in inv.PaymentTerms)
                foreach (var line in (t.Note ?? "").Split('\n').Select(x => x.Trim('\r')))
                    if (line.StartsWith("#SKONTO#", StringComparison.Ordinal) && !SkontoPattern.IsMatch(line))
                        c.Error("BR-DE-18", "Early payment information in Payment terms (BT-20) must follow #SKONTO#TAGE=n#PROZENT=n.nn#[BASISBETRAG=n.nn#]. Found: " + line);

            foreach (var pm in inv.PaymentMeans)
            {
                var code = pm.PaymentMeansCode.Value;
                if (code == "58" && pm.PayeeFinancialAccount != null && !Iban.IsValid(pm.PayeeFinancialAccount.Id.Value))
                    c.Warning("BR-DE-19", "Payment account identifier (BT-84) should be a valid IBAN with payment means 58. Found '" + pm.PayeeFinancialAccount.Id.Value + "'.");
                if (code == "59" && pm.PaymentMandate?.PayerFinancialAccount != null && !Iban.IsValid(pm.PaymentMandate.PayerFinancialAccount.Id.Value))
                    c.Warning("BR-DE-20", "Debited account identifier (BT-91) should be a valid IBAN with payment means 59. Found '" + pm.PaymentMandate.PayerFinancialAccount.Id.Value + "'.");

                var hasCredit = pm.PayeeFinancialAccount != null;
                var hasCard = pm.CardAccount != null;
                var hasDebit = pm.PaymentMandate != null;
                if (CreditTransfer.Contains(code) && (!hasCredit || hasCard || hasDebit))
                    c.Error("BR-DE-23", "With payment means " + code + " CREDIT TRANSFER (BG-17) must be transmitted and PAYMENT CARD INFORMATION (BG-18) and DIRECT DEBIT (BG-19) must not.");
                if (CardPayment.Contains(code) && (!hasCard || hasCredit || hasDebit))
                    c.Error("BR-DE-24", "With payment means " + code + " exactly PAYMENT CARD INFORMATION (BG-18) must be transmitted, not CREDIT TRANSFER (BG-17) or DIRECT DEBIT (BG-19).");
                if (DirectDebit.Contains(code) && (!hasDebit || hasCredit || hasCard))
                    c.Error("BR-DE-25", "With payment means 59 exactly DIRECT DEBIT (BG-19) must be transmitted, not CREDIT TRANSFER (BG-17) or PAYMENT CARD INFORMATION (BG-18).");

                if (pm.PaymentMandate != null)
                {
                    if (!seller.PartyIdentifications.Any(p => p.Id.SchemeId == "SEPA" && !Blank(p.Id.Value)))
                        c.Error("BR-DE-30", "Bank assigned creditor identifier (BT-90, scheme SEPA) must be transmitted with DIRECT DEBIT (BG-19).");
                    if (pm.PaymentMandate.PayerFinancialAccount == null || Blank(pm.PaymentMandate.PayerFinancialAccount.Id.Value))
                        c.Error("BR-DE-31", "Debited account identifier (BT-91) must be transmitted with DIRECT DEBIT (BG-19).");
                }
            }

            if (!SpecificationPattern.IsMatch(inv.CustomizationId ?? ""))
                c.Warning("BR-DE-21", "Specification identifier (BT-24) should match the XRechnung identifier (urn:cen.eu:en16931:2017#compliant#urn:xeinkauf.de:kosit:xrechnung_3.x).");

            var names = inv.AdditionalDocumentReferences
                .Where(d => d.Attachment?.EmbeddedDocumentBinaryObject != null && !Blank(d.Attachment.EmbeddedDocumentBinaryObject.FileName))
                .Select(d => d.Attachment!.EmbeddedDocumentBinaryObject!.FileName!)
                .GroupBy(n => n, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1);
            foreach (var g in names)
                c.Error("BR-DE-22", "Attachments must have a unique file name (BT-125-2). '" + g.Key + "' is used more than once.");

            if (inv.InvoiceTypeCode == "384" && inv.BillingReferences.Count == 0)
                c.Warning("BR-DE-26", "A corrected invoice (type code 384) should reference the invoice it corrects (BG-3).");
        }

        // =====================================================================
        // helpers
        // =====================================================================

        private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex SpecificationPattern = new Regex(
            @"^urn:cen\.eu:en16931:2017#compliant#urn:xeinkauf\.de:kosit:xrechnung_3\.\d+(#.*)?$", RegexOptions.Compiled);
        private static readonly Regex SkontoPattern = new Regex(
            @"^#SKONTO#TAGE=\d+#PROZENT=\d+\.\d{2}(#BASISBETRAG=-?\d+(\.\d{1,2})?)?#$", RegexOptions.Compiled);

        private static bool Blank(string? s) => string.IsNullOrWhiteSpace(s);

        private static bool Close(decimal a, decimal b, decimal tolerance = 0.011m) => Math.Abs(a - b) <= tolerance;

        private static string Fmt(decimal v) => v.ToString("0.00####", System.Globalization.CultureInfo.InvariantCulture);
    }
}
