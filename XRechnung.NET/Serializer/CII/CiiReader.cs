#nullable enable
using System.Globalization;
using System.Xml;
using System.Xml.Serialization;
using XRechnung.NET.Cii.Ram;
using XRechnung.NET.Cii.Udt;
using XRechnung.NET.Model;
using XRechnung.NET.Serializer.CII;

namespace XRechnung.NET.Cii
{
    /// <summary>
    /// Reads UN/CEFACT CII (ZUGFeRD / Factur-X XML, profile EN 16931) into an <see cref="EInvoice"/>:
    /// the opposite direction of <see cref="CiiSerializer"/>. Nodes outside the profile are ignored.
    /// </summary>
    internal static class CiiReader
    {
        private static readonly XmlSerializer Serializer = new XmlSerializer(typeof(CrossIndustryInvoiceType));

        public static EInvoice Read(XmlReader reader) => FromCii((CrossIndustryInvoiceType)Serializer.Deserialize(reader)!);

        public static EInvoice FromCii(CrossIndustryInvoiceType cii)
        {
            var document = cii.ExchangedDocument;
            var transaction = cii.SupplyChainTradeTransaction;
            var settlement = transaction.ApplicableHeaderTradeSettlement;
            var currency = settlement.InvoiceCurrencyCode?.Value ?? "EUR";

            var e = new EInvoice
            {
                Id = Id(document.Id) ?? "",                                                 // BT-1
                InvoiceTypeCode = document.TypeCode?.Value ?? "",                           // BT-3
                DocumentCurrencyCode = currency                                             // BT-5
            };
            var guideline = cii.ExchangedDocumentContext?.GuidelineSpecifiedDocumentContextParameter?.Id?.Value;
            var process = cii.ExchangedDocumentContext?.BusinessProcessSpecifiedDocumentContextParameter?.Id?.Value;
            if (guideline != null) e.CustomizationId = guideline;                           // BT-24
            if (process != null) e.ProfileId = process;                                     // BT-23
            if (Day(document.IssueDateTime) is { } issueDate) e.IssueDate = issueDate;      // BT-2

            foreach (var note in document.IncludedNote)                                     // BG-1
                e.Notes.Add(note.SubjectCode == null ? note.Content?.Value ?? "" : $"#{note.SubjectCode.Value}#{note.Content?.Value}");

            ReadAgreement(e, transaction.ApplicableHeaderTradeAgreement);
            ReadDelivery(e, transaction.ApplicableHeaderTradeDelivery);
            ReadSettlement(e, settlement, currency);

            foreach (var line in transaction.IncludedSupplyChainTradeLineItem)              // BG-25
                e.InvoiceLines.Add(Line(line, currency));
            return e;
        }

        // ---------------------------------------------------------------------
        // Header: parties and references
        // ---------------------------------------------------------------------

        private static void ReadAgreement(EInvoice e, HeaderTradeAgreementType a)
        {
            e.BuyerReference = a.BuyerReference?.Value;                                                             // BT-10
            e.AccountingSupplierParty.Party = Party(a.SellerTradeParty, isLegalName: true) ?? new Party();          // BG-4
            e.AccountingCustomerParty.Party = Party(a.BuyerTradeParty, isLegalName: true) ?? new Party();           // BG-7
            e.TaxRepresentativeParty = Party(a.SellerTaxRepresentativeTradeParty, isLegalName: false);              // BG-11
            e.ContractDocumentReference = Reference(a.ContractReferencedDocument);                                  // BT-12

            var order = a.BuyerOrderReferencedDocument?.IssuerAssignedId?.Value;                                    // BT-13
            var salesOrder = a.SellerOrderReferencedDocument?.IssuerAssignedId?.Value;                              // BT-14
            if (order != null || salesOrder != null)
                e.OrderReference = new OrderReference { Id = order ?? "", SalesOrderId = salesOrder };

            if (a.SpecifiedProcuringProject?.Id != null)                                                            // BT-11
                e.ProjectReference = new ProjectReference { Id = Id(a.SpecifiedProcuringProject.Id)! };

            foreach (var d in a.AdditionalReferencedDocument)
            {
                if (d.TypeCode?.Value == "50")
                    e.OriginatorDocumentReference = Reference(d);                                                   // BT-17
                else
                    e.AdditionalDocumentReferences.Add(SupportingDocument(d));                                      // BG-24 / BT-18
            }
        }

        private static DocumentReference SupportingDocument(ReferencedDocumentType d)
        {
            var file = d.AttachmentBinaryObject;
            var uri = d.Uriid?.Value;
            return new DocumentReference
            {
                Id = new Identifier(d.IssuerAssignedId?.Value ?? "", d.ReferenceTypeCode?.Value),
                DocumentTypeCode = d.TypeCode?.Value == "130" ? "130" : null,
                DocumentDescription = d.Name?.Value,
                Attachment = file == null && uri == null
                    ? null
                    : new Attachment
                    {
                        EmbeddedDocumentBinaryObject = file == null
                            ? null
                            : new BinaryObject { Value = file.Value, MimeCode = file.MimeCode, FileName = file.Filename },
                        ExternalReference = uri == null ? null : new ExternalReference { Uri = uri }
                    }
            };
        }

        /// <param name="p">The CII party.</param>
        /// <param name="isLegalName">True for seller and buyer: UBL has their name in PartyLegalEntity, for all others in PartyName.</param>
        private static Party? Party(TradePartyType? p, bool isLegalName)
        {
            if (p == null) return null;

            var party = new Party
            {
                EndpointId = Id(p.UriUniversalCommunication?.Uriid),
                PostalAddress = Address(p.PostalTradeAddress),
                Contact = p.DefinedTradeContact == null
                    ? null
                    : new Contact
                    {
                        Name = p.DefinedTradeContact.PersonName?.Value ?? p.DefinedTradeContact.DepartmentName?.Value,
                        Telephone = p.DefinedTradeContact.TelephoneUniversalCommunication?.CompleteNumber?.Value,
                        ElectronicMail = p.DefinedTradeContact.EmailUriUniversalCommunication?.Uriid?.Value
                    }
            };

            foreach (var id in p.Id.Concat(p.GlobalId))
                party.PartyIdentifications.Add(new PartyIdentification { Id = Id(id)! });

            var tradingName = p.SpecifiedLegalOrganization?.TradingBusinessName?.Value;
            var partyName = isLegalName ? tradingName : p.Name?.Value;
            if (partyName != null) party.PartyNames.Add(new PartyName { Name = partyName });

            var companyId = Id(p.SpecifiedLegalOrganization?.Id);
            if (isLegalName || companyId != null)
                party.PartyLegalEntities.Add(new PartyLegalEntity
                {
                    RegistrationName = isLegalName ? p.Name?.Value : null,
                    CompanyId = companyId,
                    CompanyLegalForm = p.Description?.Value
                });

            foreach (var tax in p.SpecifiedTaxRegistration.Where(t => t.Id != null))
                party.PartyTaxSchemes.Add(new PartyTaxScheme
                {
                    CompanyId = tax.Id.Value,
                    TaxScheme = new TaxScheme { Id = tax.Id.SchemeId == "VA" ? "VAT" : "FC" }
                });
            return party;
        }

        private static Address? Address(TradeAddressType? a)
        {
            if (a == null) return null;
            var address = new Address
            {
                StreetName = a.LineOne?.Value,
                AdditionalStreetName = a.LineTwo?.Value,
                CityName = a.CityName?.Value,
                PostalZone = a.PostcodeCode?.Value,
                CountrySubentity = a.CountrySubDivisionName?.Value,
                Country = a.CountryId == null ? null : new Country { IdentificationCode = a.CountryId.Value }
            };
            if (a.LineThree != null) address.AddressLines.Add(new AddressLine { Line = a.LineThree.Value });
            return address;
        }

        // ---------------------------------------------------------------------
        // Header: delivery
        // ---------------------------------------------------------------------

        private static void ReadDelivery(EInvoice e, HeaderTradeDeliveryType? d)
        {
            if (d == null) return;
            e.DespatchDocumentReference = Reference(d.DespatchAdviceReferencedDocument);        // BT-16
            e.ReceiptDocumentReference = Reference(d.ReceivingAdviceReferencedDocument);        // BT-15

            var shipTo = d.ShipToTradeParty;
            var date = Day(d.ActualDeliverySupplyChainEvent?.OccurrenceDateTime);               // BT-72
            if (shipTo == null && date == null) return;

            var id = Id(shipTo?.Id.Concat(shipTo.GlobalId).FirstOrDefault());                   // BT-71
            var address = Address(shipTo?.PostalTradeAddress);                                  // BG-15
            e.Delivery = new Delivery
            {
                ActualDeliveryDate = date,
                DeliveryLocation = id == null && address == null ? null : new DeliveryLocation { Id = id, Address = address }
            };
            if (shipTo?.Name != null)                                                           // BT-70
            {
                e.Delivery.DeliveryParty = new Party();
                e.Delivery.DeliveryParty.PartyNames.Add(new PartyName { Name = shipTo.Name.Value });
            }
        }

        // ---------------------------------------------------------------------
        // Header: payment, VAT and totals
        // ---------------------------------------------------------------------

        private static void ReadSettlement(EInvoice e, HeaderTradeSettlementType s, string currency)
        {
            e.TaxCurrencyCode = s.TaxCurrencyCode?.Value;                                       // BT-6
            e.PayeeParty = Party(s.PayeeTradeParty, isLegalName: false);                        // BG-10
            e.InvoicePeriod = Period(s.BillingSpecifiedPeriod);                                 // BG-14
            e.AccountingCost = s.ReceivableSpecifiedTradeAccountingAccount?.Id?.Value;          // BT-19

            if (s.CreditorReferenceId != null)                                                  // BT-90
                e.AccountingSupplierParty.Party.PartyIdentifications.Add(
                    new PartyIdentification { Id = new Identifier(s.CreditorReferenceId.Value, "SEPA") });

            foreach (var p in s.SpecifiedTradeSettlementPaymentMeans)                           // BG-16
                e.PaymentMeans.Add(PaymentMeans(p, s.PaymentReference?.Value));

            var terms = s.SpecifiedTradePaymentTerms;
            e.DueDate = Day(terms?.DueDateDateTime);                                            // BT-9
            if (terms?.Description != null)                                                     // BT-20
                e.PaymentTerms.Add(new PaymentTerms { Note = terms.Description.Value });
            if (terms?.DirectDebitMandateId != null)                                            // BT-89
            {
                var debit = e.PaymentMeans.FirstOrDefault(p => p.PaymentMandate != null) ?? e.PaymentMeans.FirstOrDefault();
                if (debit != null)
                {
                    debit.PaymentMandate ??= new PaymentMandate();
                    debit.PaymentMandate.Id = Id(terms.DirectDebitMandateId);
                }
            }

            ReadTax(e, s, currency);

            foreach (var a in s.SpecifiedTradeAllowanceCharge)                                  // BG-20 / BG-21
                e.AllowanceCharges.Add(AllowanceCharge(a, currency));

            foreach (var d in s.InvoiceReferencedDocument)                                      // BG-3
                e.BillingReferences.Add(new BillingReference
                {
                    InvoiceDocumentReference = new DocumentReference
                    {
                        Id = Id(d.IssuerAssignedId) ?? "",
                        IssueDate = Day(d.FormattedIssueDateTime?.DateTimeString?.Value)
                    }
                });

            var t = s.SpecifiedTradeSettlementHeaderMonetarySummation;                          // BG-22
            e.LegalMonetaryTotal = new MonetaryTotal
            {
                LineExtensionAmount = Amount(t.LineTotalAmount, currency) ?? new Amount(0m, currency),
                TaxExclusiveAmount = Amount(t.TaxBasisTotalAmount, currency) ?? new Amount(0m, currency),
                TaxInclusiveAmount = Amount(t.GrandTotalAmount, currency) ?? new Amount(0m, currency),
                AllowanceTotalAmount = Amount(t.AllowanceTotalAmount, currency),
                ChargeTotalAmount = Amount(t.ChargeTotalAmount, currency),
                PrepaidAmount = Amount(t.TotalPrepaidAmount, currency),
                PayableRoundingAmount = Amount(t.RoundingAmount, currency),
                PayableAmount = Amount(t.DuePayableAmount, currency) ?? new Amount(0m, currency)
            };
        }

        private static void ReadTax(EInvoice e, HeaderTradeSettlementType s, string currency)
        {
            foreach (var amount in s.SpecifiedTradeSettlementHeaderMonetarySummation.TaxTotalAmount)    // BT-110 / BT-111
                e.TaxTotals.Add(new TaxTotal { TaxAmount = new Amount(amount.Value, amount.CurrencyId ?? currency) });

            if (s.ApplicableTradeTax.Count == 0) return;

            var total = e.TaxTotals.FirstOrDefault(t => t.TaxAmount.CurrencyId == currency);
            if (total == null)
            {
                // BT-110 is optional in CII but needed in UBL; it is defined as this sum (BR-CO-14).
                total = new TaxTotal { TaxAmount = new Amount(s.ApplicableTradeTax.Sum(t => t.CalculatedAmount?.Value ?? 0m), currency) };
                e.TaxTotals.Insert(0, total);
            }

            foreach (var t in s.ApplicableTradeTax)                                                     // BG-23
            {
                var category = TaxCategory(t);
                category.TaxExemptionReason = t.ExemptionReason?.Value;
                category.TaxExemptionReasonCode = t.ExemptionReasonCode?.Value;
                total.TaxSubtotals.Add(new TaxSubtotal
                {
                    TaxableAmount = Amount(t.BasisAmount, currency) ?? new Amount(0m, currency),
                    TaxAmount = Amount(t.CalculatedAmount, currency) ?? new Amount(0m, currency),
                    TaxCategory = category
                });

                e.TaxPointDate ??= Day(t.TaxPointDate?.DateString?.Value);                              // BT-7
                if (t.DueDateTypeCode != null)                                                          // BT-8
                {
                    e.InvoicePeriod ??= new Period();
                    e.InvoicePeriod.DescriptionCode = TaxPointCode(t.DueDateTypeCode.Value);
                }
            }
        }

        private static PaymentMeans PaymentMeans(TradeSettlementPaymentMeansType p, string? paymentReference)
        {
            var account = p.PayeePartyCreditorFinancialAccount;
            var card = p.ApplicableTradeSettlementFinancialCard;
            var payer = p.PayerPartyDebtorFinancialAccount?.Ibanid?.Value;
            var bic = p.PayeeSpecifiedCreditorFinancialInstitution?.Bicid?.Value;

            return new PaymentMeans
            {
                PaymentMeansCode = new Code(p.TypeCode?.Value ?? "") { Name = p.Information?.Value },
                PaymentId = paymentReference,                                                           // BT-83
                CardAccount = card == null
                    ? null
                    : new CardAccount { PrimaryAccountNumberId = card.Id?.Value ?? "", HolderName = card.CardholderName?.Value },
                PayeeFinancialAccount = account == null
                    ? null
                    : new FinancialAccount
                    {
                        Id = account.Ibanid?.Value ?? account.ProprietaryId?.Value ?? "",
                        Name = account.AccountName?.Value,
                        FinancialInstitutionBranch = bic == null ? null : new FinancialInstitutionBranch { Id = bic }
                    },
                PaymentMandate = payer == null
                    ? null
                    : new PaymentMandate { PayerFinancialAccount = new FinancialAccount { Id = payer } }
            };
        }

        private static AllowanceCharge AllowanceCharge(TradeAllowanceChargeType a, string currency) => new AllowanceCharge
        {
            ChargeIndicator = a.ChargeIndicator?.Indicator == true,
            AllowanceChargeReasonCode = a.ReasonCode?.Value,
            AllowanceChargeReason = a.Reason?.Value,
            MultiplierFactorNumeric = Number(a.CalculationPercent),
            Amount = Amount(a.ActualAmount, currency) ?? new Amount(0m, currency),
            BaseAmount = Amount(a.BasisAmount, currency),
            TaxCategory = a.CategoryTradeTax == null ? null : TaxCategory(a.CategoryTradeTax)
        };

        // ---------------------------------------------------------------------
        // Lines
        // ---------------------------------------------------------------------

        private static InvoiceLine Line(SupplyChainTradeLineItemType l, string currency)
        {
            var agreement = l.SpecifiedLineTradeAgreement;
            var settlement = l.SpecifiedLineTradeSettlement;
            var net = agreement?.NetPriceProductTradePrice;
            var gross = agreement?.GrossPriceProductTradePrice;
            var orderLine = agreement?.BuyerOrderReferencedDocument?.LineId?.Value;
            var objectReference = settlement?.AdditionalReferencedDocument;

            var line = new InvoiceLine
            {
                Id = l.AssociatedDocumentLineDocument?.LineId?.Value ?? "",                             // BT-126
                Note = l.AssociatedDocumentLineDocument?.IncludedNote?.Content?.Value,                  // BT-127
                InvoicedQuantity = Quantity(l.SpecifiedLineTradeDelivery?.BilledQuantity) ?? new Quantity(),    // BT-129 / BT-130
                LineExtensionAmount = Amount(settlement?.SpecifiedTradeSettlementLineMonetarySummation?.LineTotalAmount, currency)
                    ?? new Amount(0m, currency),                                                        // BT-131
                AccountingCost = settlement?.ReceivableSpecifiedTradeAccountingAccount?.Id?.Value,      // BT-133
                InvoicePeriod = Period(settlement?.BillingSpecifiedPeriod),                             // BG-26
                OrderLineReference = orderLine == null ? null : new OrderLineReference { LineId = orderLine },  // BT-132
                DocumentReference = objectReference == null ? null : SupportingDocument(objectReference),       // BT-128
                Item = Item(l.SpecifiedTradeProduct),
                Price = new Price
                {
                    PriceAmount = Amount(net?.ChargeAmount, currency) ?? new Amount(0m, currency),      // BT-146
                    BaseQuantity = Quantity(net?.BasisQuantity ?? gross?.BasisQuantity)                 // BT-149 / BT-150
                }
            };

            if (gross != null)                                                                          // BT-148 / BT-147
                line.Price.AllowanceCharges.Add(new AllowanceCharge
                {
                    Amount = Amount(gross.AppliedTradeAllowanceCharge?.ActualAmount, currency) ?? new Amount(0m, currency),
                    BaseAmount = Amount(gross.ChargeAmount, currency)
                });
            if (settlement?.ApplicableTradeTax != null)                                                 // BG-30
                line.Item.ClassifiedTaxCategory = TaxCategory(settlement.ApplicableTradeTax);
            if (settlement != null)
                foreach (var a in settlement.SpecifiedTradeAllowanceCharge)                             // BG-27 / BG-28
                    line.AllowanceCharges.Add(AllowanceCharge(a, currency));
            return line;
        }

        private static Item Item(TradeProductType p)
        {
            var item = new Item
            {
                Name = p.Name?.Value ?? "",                                                             // BT-153
                Description = p.Description?.Value,                                                     // BT-154
                SellersItemIdentification = ItemId(p.SellerAssignedId),                                 // BT-155
                BuyersItemIdentification = ItemId(p.BuyerAssignedId),                                   // BT-156
                StandardItemIdentification = ItemId(p.GlobalId),                                        // BT-157
                OriginCountry = p.OriginTradeCountry?.Id == null
                    ? null : new ItemCountry { IdentificationCode = p.OriginTradeCountry.Id.Value }     // BT-159
            };
            foreach (var c in p.DesignatedProductClassification.Where(c => c.ClassCode != null))        // BT-158
                item.CommodityClassifications.Add(new CommodityClassification
                {
                    ItemClassificationCode = new Code(c.ClassCode.Value) { ListId = c.ClassCode.ListId, ListVersionId = c.ClassCode.ListVersionId }
                });
            foreach (var c in p.ApplicableProductCharacteristic)                                        // BG-32
                item.AdditionalItemProperties.Add(new ItemProperty { Name = c.Description?.Value ?? "", Value = c.Value?.Value ?? "" });
            return item;
        }

        // ---------------------------------------------------------------------
        // Small helpers
        // ---------------------------------------------------------------------

        private static Identifier? Id(IdType? id) => id == null ? null : new Identifier(id.Value, id.SchemeId);

        private static ItemIdentification? ItemId(IdType? id) => id == null ? null : new ItemIdentification { Id = Id(id)! };

        private static DocumentReference? Reference(ReferencedDocumentType? d) =>
            d?.IssuerAssignedId == null ? null : new DocumentReference { Id = Id(d.IssuerAssignedId)! };

        private static Amount? Amount(AmountType? a, string currency) => a == null ? null : new Amount(a.Value, a.CurrencyId ?? currency);

        private static Quantity? Quantity(QuantityType? q) => q == null ? null : new Quantity(q.Value, q.UnitCode);

        private static Number? Number(PercentType? p) => p == null ? null : new Number(p.Value);

        private static TaxCategory TaxCategory(TradeTaxType t) =>
            new TaxCategory { Id = t.CategoryCode?.Value ?? "", Percent = Number(t.RateApplicablePercent) };

        private static Period? Period(SpecifiedPeriodType? p) =>
            p == null ? null : new Period { StartDate = Day(p.StartDateTime), EndDate = Day(p.EndDateTime) };

        private static Date? Day(DateTimeType? d) => Day(d?.DateTimeString?.Value);

        /// <summary>Format 102 (yyyyMMdd) is the only one allowed in the profile EN 16931.</summary>
        private static Date? Day(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : new Date(DateTime.ParseExact(value.Trim(), "yyyyMMdd", CultureInfo.InvariantCulture));

        /// <summary>BT-8: CII code to UBL code.</summary>
        private static string TaxPointCode(string cii) => cii switch
        {
            "5" => "3",      // invoice date
            "29" => "35",    // delivery date
            "72" => "432",   // payment date
            _ => cii
        };
    }
}