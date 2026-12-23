using XRechnung.NET.Model;
using Xunit;

namespace XRechnung.NET.Tests;

public class EnumTests
{
    [Theory]
    [InlineData(InvoiceType.CommercialInvoice, "380")]
    [InlineData(InvoiceType.PartialInvoice, "326")]
    [InlineData(InvoiceType.CorrectedInvoice, "384")]
    [InlineData(InvoiceType.SelfBilledInvoice, "389")]
    [InlineData(InvoiceType.CreditNote, "381")]
    [InlineData(InvoiceType.PartialConstructionInvoice, "875")]
    [InlineData(InvoiceType.PartialFinalConstructionInvoice, "876")]
    [InlineData(InvoiceType.FinalConstructionInvoice, "877")]
    public void Invoice_type_maps_to_expected_code(InvoiceType type, string expected)
    {
        Assert.Equal(expected, type.ToCode());
    }

    [Theory]
    [InlineData(PaymentMeansType.CreditTransfer, "30")]
    [InlineData(PaymentMeansType.BankCard, "48")]
    [InlineData(PaymentMeansType.SepaCreditTransfer, "58")]
    [InlineData(PaymentMeansType.SepaDirectDebit, "59")]
    [InlineData(PaymentMeansType.MutuallyDefined, "ZZZ")]
    public void Payment_means_type_maps_to_expected_code(PaymentMeansType type, string expected)
    {
        Assert.Equal(expected, type.ToCode());
    }
}
