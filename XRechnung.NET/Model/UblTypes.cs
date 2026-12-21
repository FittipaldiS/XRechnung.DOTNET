#nullable enable
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>XML namespaces of UBL 2.1.</summary>
    public static class UblNs
    {
        public const string Invoice = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2";
        public const string Cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
        public const string Cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
    }

    // ------------------------------------------------------------------
    // Basic types: a value plus attributes (cbc elements that are not plain text)
    // ------------------------------------------------------------------

    /// <summary>Identifier with optional scheme: &lt;cbc:ID schemeID="..."&gt;value&lt;/cbc:ID&gt;.</summary>
    public class Identifier
    {
        public Identifier() { }
        public Identifier(string value, string? schemeId = null) { Value = value; SchemeId = schemeId; }

        [XmlText] public string Value { get; set; } = "";
        [XmlAttribute("schemeID")] public string? SchemeId { get; set; }

        /// <summary>Lets you write <c>Id = "2026-0001"</c> where an identifier without scheme is enough.</summary>
        public static implicit operator Identifier(string value) => new Identifier(value);
        public override string ToString() => Value;
    }

    /// <summary>Date without time: &lt;cbc:IssueDate&gt;2026-12-19&lt;/cbc:IssueDate&gt;. Write <c>IssueDate = new DateTime(2026, 12, 19)</c>.</summary>
    public class Date
    {
        public Date() { }
        public Date(DateTime value) { Value = value; }

        [XmlText(DataType = "date")] public DateTime Value { get; set; }

        public static implicit operator Date(DateTime value) => new Date(value);
        public override string ToString() => Value.ToString("yyyy-MM-dd");
    }

    /// <summary>Plain number element (VAT rate, multiplier). A class and not decimal? because XmlSerializer writes xsi:nil for a null decimal?.</summary>
    public class Number
    {
        public Number() { }
        public Number(decimal value) { Value = value; }

        [XmlText] public decimal Value { get; set; }

        public static implicit operator Number(decimal value) => new Number(value);
        public override string ToString() => Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Code with optional attributes: name (payment means text), listID / listVersionID (classification).</summary>
    public class Code
    {
        public Code() { }
        public Code(string value) { Value = value; }

        [XmlText] public string Value { get; set; } = "";
        [XmlAttribute("name")] public string? Name { get; set; }
        [XmlAttribute("listID")] public string? ListId { get; set; }
        [XmlAttribute("listVersionID")] public string? ListVersionId { get; set; }
    }

    /// <summary>Amount with currency: &lt;cbc:PayableAmount currencyID="EUR"&gt;119.00&lt;/cbc:PayableAmount&gt;.</summary>
    public class Amount
    {
        public Amount() { }
        public Amount(decimal value, string currencyId) { Value = value; CurrencyId = currencyId; }

        [XmlText] public decimal Value { get; set; }
        [XmlAttribute("currencyID")] public string CurrencyId { get; set; } = "EUR";
    }

    /// <summary>Quantity with unit of measure: &lt;cbc:InvoicedQuantity unitCode="C62"&gt;2&lt;/cbc:InvoicedQuantity&gt;.</summary>
    public class Quantity
    {
        public Quantity() { }
        public Quantity(decimal value, string unitCode) { Value = value; UnitCode = unitCode; }

        [XmlText] public decimal Value { get; set; }
        [XmlAttribute("unitCode")] public string UnitCode { get; set; } = "C62";
    }

    /// <summary>Attached file (base64): &lt;cbc:EmbeddedDocumentBinaryObject mimeCode="..." filename="..."&gt;.</summary>
    public class BinaryObject
    {
        [XmlText(DataType = "base64Binary")] public byte[] Value { get; set; } = Array.Empty<byte>();
        [XmlAttribute("mimeCode")] public string? MimeCode { get; set; }
        [XmlAttribute("filename")] public string? FileName { get; set; }
    }

    // ------------------------------------------------------------------
    // Aggregates (cac:)
    // ------------------------------------------------------------------

    /// <summary>cac:InvoicePeriod (BG-14) and the invoice line period (BG-26).</summary>
    public class Period
    {
        [XmlElement("StartDate", Namespace = UblNs.Cbc, Order = 1)] public Date? StartDate { get; set; }
        [XmlElement("EndDate", Namespace = UblNs.Cbc, Order = 2)] public Date? EndDate { get; set; }
        /// <summary>BT-8 Value added tax point date code.</summary>
        [XmlElement("DescriptionCode", Namespace = UblNs.Cbc, Order = 3)] public string? DescriptionCode { get; set; }
    }

    public class OrderReference
    {
        /// <summary>BT-13 Purchase order reference.</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = "";
        /// <summary>BT-14 Sales order reference.</summary>
        [XmlElement("SalesOrderID", Namespace = UblNs.Cbc, Order = 2)] public string? SalesOrderId { get; set; }
    }

    /// <summary>cac:BillingReference (BG-3 PRECEDING INVOICE REFERENCE).</summary>
    public class BillingReference
    {
        [XmlElement("InvoiceDocumentReference", Namespace = UblNs.Cac, Order = 1)] public DocumentReference InvoiceDocumentReference { get; set; } = new DocumentReference();
    }

    /// <summary>
    /// Generic reference to a document: despatch advice (BT-16), receiving advice (BT-15), contract (BT-12),
    /// tender or lot (BT-17), additional supporting documents (BG-24), preceding invoice (BG-3).
    /// </summary>
    public class DocumentReference
    {
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = new Identifier();
        [XmlElement("IssueDate", Namespace = UblNs.Cbc, Order = 2)] public Date? IssueDate { get; set; }
        [XmlElement("DocumentTypeCode", Namespace = UblNs.Cbc, Order = 3)] public string? DocumentTypeCode { get; set; }
        [XmlElement("DocumentDescription", Namespace = UblNs.Cbc, Order = 4)] public string? DocumentDescription { get; set; }
        [XmlElement("Attachment", Namespace = UblNs.Cac, Order = 5)] public Attachment? Attachment { get; set; }
    }

    public class Attachment
    {
        [XmlElement("EmbeddedDocumentBinaryObject", Namespace = UblNs.Cbc, Order = 1)] public BinaryObject? EmbeddedDocumentBinaryObject { get; set; }
        [XmlElement("ExternalReference", Namespace = UblNs.Cac, Order = 2)] public ExternalReference? ExternalReference { get; set; }
    }

    public class ExternalReference
    {
        [XmlElement("URI", Namespace = UblNs.Cbc, Order = 1)] public string Uri { get; set; } = "";
    }

    /// <summary>BT-11 Project reference.</summary>
    public class ProjectReference
    {
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = "";
    }

    public class Country
    {
        [XmlElement("IdentificationCode", Namespace = UblNs.Cbc, Order = 1)] public string IdentificationCode { get; set; } = "";
    }

    public class AddressLine
    {
        [XmlElement("Line", Namespace = UblNs.Cbc, Order = 1)] public string Line { get; set; } = "";
    }

    /// <summary>cac:PostalAddress (BG-5, BG-8, BG-12) and cac:Address (BG-15).</summary>
    public class Address
    {
        [XmlElement("StreetName", Namespace = UblNs.Cbc, Order = 1)] public string? StreetName { get; set; }
        [XmlElement("AdditionalStreetName", Namespace = UblNs.Cbc, Order = 2)] public string? AdditionalStreetName { get; set; }
        [XmlElement("CityName", Namespace = UblNs.Cbc, Order = 3)] public string? CityName { get; set; }
        [XmlElement("PostalZone", Namespace = UblNs.Cbc, Order = 4)] public string? PostalZone { get; set; }
        [XmlElement("CountrySubentity", Namespace = UblNs.Cbc, Order = 5)] public string? CountrySubentity { get; set; }
        [XmlElement("AddressLine", Namespace = UblNs.Cac, Order = 6)] public List<AddressLine> AddressLines { get; } = new List<AddressLine>();
        [XmlElement("Country", Namespace = UblNs.Cac, Order = 7)] public Country? Country { get; set; }
    }

    public class PartyIdentification
    {
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = new Identifier();
    }

    public class PartyName
    {
        [XmlElement("Name", Namespace = UblNs.Cbc, Order = 1)] public string Name { get; set; } = "";
    }

    public class TaxScheme
    {
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = "VAT";
    }

    /// <summary>VAT identifier (BT-31, BT-48, BT-63) with scheme VAT, or tax registration identifier (BT-32) with scheme FC.</summary>
    public class PartyTaxScheme
    {
        [XmlElement("CompanyID", Namespace = UblNs.Cbc, Order = 1)] public Identifier CompanyId { get; set; } = "";
        [XmlElement("TaxScheme", Namespace = UblNs.Cac, Order = 2)] public TaxScheme TaxScheme { get; set; } = new TaxScheme();
    }

    public class PartyLegalEntity
    {
        /// <summary>BT-27 / BT-44 Name.</summary>
        [XmlElement("RegistrationName", Namespace = UblNs.Cbc, Order = 1)] public string? RegistrationName { get; set; }
        /// <summary>BT-30 / BT-47 Legal registration identifier.</summary>
        [XmlElement("CompanyID", Namespace = UblNs.Cbc, Order = 2)] public Identifier? CompanyId { get; set; }
        /// <summary>BT-33 Seller additional legal information.</summary>
        [XmlElement("CompanyLegalForm", Namespace = UblNs.Cbc, Order = 3)] public string? CompanyLegalForm { get; set; }
    }

    public class Contact
    {
        /// <summary>BT-41 / BT-56 Contact point.</summary>
        [XmlElement("Name", Namespace = UblNs.Cbc, Order = 1)] public string? Name { get; set; }
        /// <summary>BT-42 / BT-57 Telephone.</summary>
        [XmlElement("Telephone", Namespace = UblNs.Cbc, Order = 2)] public string? Telephone { get; set; }
        /// <summary>BT-43 / BT-58 E-mail.</summary>
        [XmlElement("ElectronicMail", Namespace = UblNs.Cbc, Order = 3)] public string? ElectronicMail { get; set; }
    }

    /// <summary>cac:Party: seller, buyer, payee, tax representative.</summary>
    public class Party
    {
        /// <summary>BT-34 / BT-49 Electronic address.</summary>
        [XmlElement("EndpointID", Namespace = UblNs.Cbc, Order = 1)] public Identifier? EndpointId { get; set; }
        [XmlElement("PartyIdentification", Namespace = UblNs.Cac, Order = 2)] public List<PartyIdentification> PartyIdentifications { get; } = new List<PartyIdentification>();
        [XmlElement("PartyName", Namespace = UblNs.Cac, Order = 3)] public List<PartyName> PartyNames { get; } = new List<PartyName>();
        [XmlElement("PostalAddress", Namespace = UblNs.Cac, Order = 4)] public Address? PostalAddress { get; set; }
        [XmlElement("PartyTaxScheme", Namespace = UblNs.Cac, Order = 5)] public List<PartyTaxScheme> PartyTaxSchemes { get; } = new List<PartyTaxScheme>();
        [XmlElement("PartyLegalEntity", Namespace = UblNs.Cac, Order = 6)] public List<PartyLegalEntity> PartyLegalEntities { get; } = new List<PartyLegalEntity>();
        [XmlElement("Contact", Namespace = UblNs.Cac, Order = 7)] public Contact? Contact { get; set; }
    }

    /// <summary>cac:AccountingSupplierParty (BG-4) and cac:AccountingCustomerParty (BG-7).</summary>
    public class PartyRole
    {
        [XmlElement("Party", Namespace = UblNs.Cac, Order = 1)] public Party Party { get; set; } = new Party();
    }

    public class DeliveryLocation
    {
        /// <summary>BT-71 Deliver to location identifier.</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier? Id { get; set; }
        /// <summary>BG-15 DELIVER TO ADDRESS.</summary>
        [XmlElement("Address", Namespace = UblNs.Cac, Order = 2)] public Address? Address { get; set; }
    }

    /// <summary>cac:Delivery (BG-13).</summary>
    public class Delivery
    {
        /// <summary>BT-72 Actual delivery date.</summary>
        [XmlElement("ActualDeliveryDate", Namespace = UblNs.Cbc, Order = 1)] public Date? ActualDeliveryDate { get; set; }
        [XmlElement("DeliveryLocation", Namespace = UblNs.Cac, Order = 2)] public DeliveryLocation? DeliveryLocation { get; set; }
        /// <summary>BT-70 Deliver to party name.</summary>
        [XmlElement("DeliveryParty", Namespace = UblNs.Cac, Order = 3)] public Party? DeliveryParty { get; set; }
    }

    public class FinancialInstitutionBranch
    {
        /// <summary>BT-86 Payment service provider identifier (BIC).</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = "";
    }

    /// <summary>Bank account: payee account (BT-84/85/86), debited account (BT-91).</summary>
    public class FinancialAccount
    {
        /// <summary>BT-84 IBAN / BT-91 debited account.</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = "";
        /// <summary>BT-85 Account name.</summary>
        [XmlElement("Name", Namespace = UblNs.Cbc, Order = 2)] public string? Name { get; set; }
        [XmlElement("FinancialInstitutionBranch", Namespace = UblNs.Cac, Order = 3)] public FinancialInstitutionBranch? FinancialInstitutionBranch { get; set; }
    }

    /// <summary>BG-18 PAYMENT CARD INFORMATION.</summary>
    public class CardAccount
    {
        [XmlElement("PrimaryAccountNumberID", Namespace = UblNs.Cbc, Order = 1)] public string PrimaryAccountNumberId { get; set; } = "";
        [XmlElement("NetworkID", Namespace = UblNs.Cbc, Order = 2)] public string NetworkId { get; set; } = "mapped";
        [XmlElement("HolderName", Namespace = UblNs.Cbc, Order = 3)] public string? HolderName { get; set; }
    }

    /// <summary>BG-19 DIRECT DEBIT.</summary>
    public class PaymentMandate
    {
        /// <summary>BT-89 Mandate reference identifier.</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier? Id { get; set; }
        [XmlElement("PayerFinancialAccount", Namespace = UblNs.Cac, Order = 2)] public FinancialAccount? PayerFinancialAccount { get; set; }
    }

    /// <summary>cac:PaymentMeans (BG-16 PAYMENT INSTRUCTIONS).</summary>
    public class PaymentMeans
    {
        /// <summary>BT-81 Payment means type code (name = BT-82 text).</summary>
        [XmlElement("PaymentMeansCode", Namespace = UblNs.Cbc, Order = 1)] public Code PaymentMeansCode { get; set; } = new Code("58");
        [XmlElement("PaymentDueDate", Namespace = UblNs.Cbc, Order = 2)] public Date? PaymentDueDate { get; set; }
        /// <summary>BT-83 Remittance information.</summary>
        [XmlElement("PaymentID", Namespace = UblNs.Cbc, Order = 3)] public string? PaymentId { get; set; }
        [XmlElement("CardAccount", Namespace = UblNs.Cac, Order = 4)] public CardAccount? CardAccount { get; set; }
        [XmlElement("PayeeFinancialAccount", Namespace = UblNs.Cac, Order = 5)] public FinancialAccount? PayeeFinancialAccount { get; set; }
        [XmlElement("PaymentMandate", Namespace = UblNs.Cac, Order = 6)] public PaymentMandate? PaymentMandate { get; set; }
    }

    /// <summary>cac:PaymentTerms (BT-20).</summary>
    public class PaymentTerms
    {
        [XmlElement("Note", Namespace = UblNs.Cbc, Order = 1)] public string Note { get; set; } = "";
    }

    /// <summary>VAT category: document level allowance/charge, VAT breakdown (BG-23) and line VAT (BG-30).</summary>
    public class TaxCategory
    {
        /// <summary>BT-95 / BT-102 / BT-118 / BT-151 VAT category code (S, Z, E, AE, K, G, O, L, M).</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = "S";
        /// <summary>BT-96 / BT-103 / BT-119 / BT-152 VAT rate. Not present for category O.</summary>
        [XmlElement("Percent", Namespace = UblNs.Cbc, Order = 2)] public Number? Percent { get; set; }
        /// <summary>BT-121 VAT exemption reason code.</summary>
        [XmlElement("TaxExemptionReasonCode", Namespace = UblNs.Cbc, Order = 3)] public string? TaxExemptionReasonCode { get; set; }
        /// <summary>BT-120 VAT exemption reason text.</summary>
        [XmlElement("TaxExemptionReason", Namespace = UblNs.Cbc, Order = 4)] public string? TaxExemptionReason { get; set; }
        [XmlElement("TaxScheme", Namespace = UblNs.Cac, Order = 5)] public TaxScheme TaxScheme { get; set; } = new TaxScheme();
    }

    /// <summary>
    /// cac:AllowanceCharge: document level allowance (BG-20) / charge (BG-21), line level (BG-27/28) and price discount (BT-147).
    /// </summary>
    public class AllowanceCharge
    {
        /// <summary>true = charge, false = allowance.</summary>
        [XmlElement("ChargeIndicator", Namespace = UblNs.Cbc, Order = 1)] public bool ChargeIndicator { get; set; }
        [XmlElement("AllowanceChargeReasonCode", Namespace = UblNs.Cbc, Order = 2)] public string? AllowanceChargeReasonCode { get; set; }
        [XmlElement("AllowanceChargeReason", Namespace = UblNs.Cbc, Order = 3)] public string? AllowanceChargeReason { get; set; }
        [XmlElement("MultiplierFactorNumeric", Namespace = UblNs.Cbc, Order = 4)] public Number? MultiplierFactorNumeric { get; set; }
        [XmlElement("Amount", Namespace = UblNs.Cbc, Order = 5)] public Amount Amount { get; set; } = new Amount();
        [XmlElement("BaseAmount", Namespace = UblNs.Cbc, Order = 6)] public Amount? BaseAmount { get; set; }
        /// <summary>Document level only.</summary>
        [XmlElement("TaxCategory", Namespace = UblNs.Cac, Order = 7)] public TaxCategory? TaxCategory { get; set; }
    }

    public class TaxSubtotal
    {
        /// <summary>BT-116 VAT category taxable amount.</summary>
        [XmlElement("TaxableAmount", Namespace = UblNs.Cbc, Order = 1)] public Amount TaxableAmount { get; set; } = new Amount();
        /// <summary>BT-117 VAT category tax amount.</summary>
        [XmlElement("TaxAmount", Namespace = UblNs.Cbc, Order = 2)] public Amount TaxAmount { get; set; } = new Amount();
        [XmlElement("TaxCategory", Namespace = UblNs.Cac, Order = 3)] public TaxCategory TaxCategory { get; set; } = new TaxCategory();
    }

    /// <summary>cac:TaxTotal: BT-110 Invoice total VAT amount, with BG-23 VAT BREAKDOWN; a second one without subtotals holds BT-111.</summary>
    public class TaxTotal
    {
        [XmlElement("TaxAmount", Namespace = UblNs.Cbc, Order = 1)] public Amount TaxAmount { get; set; } = new Amount();
        [XmlElement("TaxSubtotal", Namespace = UblNs.Cac, Order = 2)] public List<TaxSubtotal> TaxSubtotals { get; } = new List<TaxSubtotal>();
    }

    /// <summary>cac:LegalMonetaryTotal (BG-22 DOCUMENT TOTALS).</summary>
    public class MonetaryTotal
    {
        /// <summary>BT-106 Sum of Invoice line net amount.</summary>
        [XmlElement("LineExtensionAmount", Namespace = UblNs.Cbc, Order = 1)] public Amount LineExtensionAmount { get; set; } = new Amount();
        /// <summary>BT-109 Invoice total amount without VAT.</summary>
        [XmlElement("TaxExclusiveAmount", Namespace = UblNs.Cbc, Order = 2)] public Amount TaxExclusiveAmount { get; set; } = new Amount();
        /// <summary>BT-112 Invoice total amount with VAT.</summary>
        [XmlElement("TaxInclusiveAmount", Namespace = UblNs.Cbc, Order = 3)] public Amount TaxInclusiveAmount { get; set; } = new Amount();
        /// <summary>BT-107 Sum of allowances on document level.</summary>
        [XmlElement("AllowanceTotalAmount", Namespace = UblNs.Cbc, Order = 4)] public Amount? AllowanceTotalAmount { get; set; }
        /// <summary>BT-108 Sum of charges on document level.</summary>
        [XmlElement("ChargeTotalAmount", Namespace = UblNs.Cbc, Order = 5)] public Amount? ChargeTotalAmount { get; set; }
        /// <summary>BT-113 Paid amount.</summary>
        [XmlElement("PrepaidAmount", Namespace = UblNs.Cbc, Order = 6)] public Amount? PrepaidAmount { get; set; }
        /// <summary>BT-114 Rounding amount.</summary>
        [XmlElement("PayableRoundingAmount", Namespace = UblNs.Cbc, Order = 7)] public Amount? PayableRoundingAmount { get; set; }
        /// <summary>BT-115 Amount due for payment.</summary>
        [XmlElement("PayableAmount", Namespace = UblNs.Cbc, Order = 8)] public Amount PayableAmount { get; set; } = new Amount();
    }

    public class OrderLineReference
    {
        /// <summary>BT-132 Referenced purchase order line reference.</summary>
        [XmlElement("LineID", Namespace = UblNs.Cbc, Order = 1)] public string LineId { get; set; } = "";
    }

    /// <summary>Item identification: buyer's (BT-156), seller's (BT-155), standard (BT-157, with scheme).</summary>
    public class ItemIdentification
    {
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = new Identifier();
    }

    public class ItemCountry
    {
        /// <summary>BT-159 Item country of origin.</summary>
        [XmlElement("IdentificationCode", Namespace = UblNs.Cbc, Order = 1)] public string IdentificationCode { get; set; } = "";
    }

    /// <summary>BT-158 Item classification identifier.</summary>
    public class CommodityClassification
    {
        [XmlElement("ItemClassificationCode", Namespace = UblNs.Cbc, Order = 1)] public Code ItemClassificationCode { get; set; } = new Code();
    }

    /// <summary>BG-32 ITEM ATTRIBUTES.</summary>
    public class ItemProperty
    {
        [XmlElement("Name", Namespace = UblNs.Cbc, Order = 1)] public string Name { get; set; } = "";
        [XmlElement("Value", Namespace = UblNs.Cbc, Order = 2)] public string Value { get; set; } = "";
    }

    /// <summary>cac:Item (BG-31 ITEM INFORMATION).</summary>
    public class Item
    {
        /// <summary>BT-154 Item description.</summary>
        [XmlElement("Description", Namespace = UblNs.Cbc, Order = 1)] public string? Description { get; set; }
        /// <summary>BT-153 Item name.</summary>
        [XmlElement("Name", Namespace = UblNs.Cbc, Order = 2)] public string Name { get; set; } = "";
        [XmlElement("BuyersItemIdentification", Namespace = UblNs.Cac, Order = 3)] public ItemIdentification? BuyersItemIdentification { get; set; }
        [XmlElement("SellersItemIdentification", Namespace = UblNs.Cac, Order = 4)] public ItemIdentification? SellersItemIdentification { get; set; }
        [XmlElement("StandardItemIdentification", Namespace = UblNs.Cac, Order = 5)] public ItemIdentification? StandardItemIdentification { get; set; }
        [XmlElement("OriginCountry", Namespace = UblNs.Cac, Order = 6)] public ItemCountry? OriginCountry { get; set; }
        [XmlElement("CommodityClassification", Namespace = UblNs.Cac, Order = 7)] public List<CommodityClassification> CommodityClassifications { get; } = new List<CommodityClassification>();
        /// <summary>BG-30 LINE VAT INFORMATION.</summary>
        [XmlElement("ClassifiedTaxCategory", Namespace = UblNs.Cac, Order = 8)] public TaxCategory ClassifiedTaxCategory { get; set; } = new TaxCategory();
        [XmlElement("AdditionalItemProperty", Namespace = UblNs.Cac, Order = 9)] public List<ItemProperty> AdditionalItemProperties { get; } = new List<ItemProperty>();
    }

    /// <summary>cac:Price (BG-29 PRICE DETAILS).</summary>
    public class Price
    {
        /// <summary>BT-146 Item net price.</summary>
        [XmlElement("PriceAmount", Namespace = UblNs.Cbc, Order = 1)] public Amount PriceAmount { get; set; } = new Amount();
        /// <summary>BT-149 Item price base quantity (unit = BT-150).</summary>
        [XmlElement("BaseQuantity", Namespace = UblNs.Cbc, Order = 2)] public Quantity? BaseQuantity { get; set; }
        /// <summary>BT-147 Item price discount (with BT-148 gross price as BaseAmount).</summary>
        [XmlElement("AllowanceCharge", Namespace = UblNs.Cac, Order = 3)] public List<AllowanceCharge> AllowanceCharges { get; } = new List<AllowanceCharge>();
    }

    /// <summary>cac:InvoiceLine (BG-25).</summary>
    public class InvoiceLine
    {
        /// <summary>BT-126 Invoice line identifier.</summary>
        [XmlElement("ID", Namespace = UblNs.Cbc, Order = 1)] public Identifier Id { get; set; } = "";
        /// <summary>BT-127 Invoice line note.</summary>
        [XmlElement("Note", Namespace = UblNs.Cbc, Order = 2)] public string? Note { get; set; }
        /// <summary>BT-129 Invoiced quantity (unit = BT-130).</summary>
        [XmlElement("InvoicedQuantity", Namespace = UblNs.Cbc, Order = 3)] public Quantity InvoicedQuantity { get; set; } = new Quantity();
        /// <summary>BT-131 Invoice line net amount.</summary>
        [XmlElement("LineExtensionAmount", Namespace = UblNs.Cbc, Order = 4)] public Amount LineExtensionAmount { get; set; } = new Amount();
        /// <summary>BT-133 Invoice line Buyer accounting reference.</summary>
        [XmlElement("AccountingCost", Namespace = UblNs.Cbc, Order = 5)] public string? AccountingCost { get; set; }
        [XmlElement("InvoicePeriod", Namespace = UblNs.Cac, Order = 6)] public Period? InvoicePeriod { get; set; }
        [XmlElement("OrderLineReference", Namespace = UblNs.Cac, Order = 7)] public OrderLineReference? OrderLineReference { get; set; }
        /// <summary>BT-128 Invoice line object identifier (DocumentTypeCode 130).</summary>
        [XmlElement("DocumentReference", Namespace = UblNs.Cac, Order = 8)] public DocumentReference? DocumentReference { get; set; }
        [XmlElement("AllowanceCharge", Namespace = UblNs.Cac, Order = 9)] public List<AllowanceCharge> AllowanceCharges { get; } = new List<AllowanceCharge>();
        [XmlElement("Item", Namespace = UblNs.Cac, Order = 10)] public Item Item { get; set; } = new Item();
        [XmlElement("Price", Namespace = UblNs.Cac, Order = 11)] public Price Price { get; set; } = new Price();
    }
}
