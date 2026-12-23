using XRechnung.NET.Model;
using Xunit;

namespace XRechnung.NET.Tests
{
    public class EnumTests
    {
        [Fact]
        public void PaymentMeansType_has_the_83_codes_of_the_XRechnung_list()
        {
            Assert.Equal(83, Enum.GetValues<PaymentMeansType>().Length);
        }

        [Fact]
        public void PaymentMeansType_codes_are_unique()
        {
            var codes = Enum.GetValues<PaymentMeansType>().Select(t => t.ToCode()).ToList();
            Assert.Equal(codes.Count, codes.Distinct().Count());
        }

        [Fact]
        public void PaymentMeansType_known_codes()
        {
            Assert.Equal("58", PaymentMeansType.SepaCreditTransfer.ToCode());
            Assert.Equal("30", PaymentMeansType.CreditTransfer.ToCode());
            Assert.Equal("59", PaymentMeansType.SepaDirectDebit.ToCode());
            Assert.Equal("48", PaymentMeansType.BankCard.ToCode());
            Assert.Equal("10", PaymentMeansType.InCash.ToCode());
            Assert.Equal("1", PaymentMeansType.InstrumentNotDefined.ToCode());
        }

        [Fact]
        public void PaymentMeansType_MutuallyDefined_is_written_as_ZZZ()
        {
            Assert.Equal("ZZZ", PaymentMeansType.MutuallyDefined.ToCode());
        }

        [Fact]
        public void PaymentMeansType_every_code_is_a_number_except_ZZZ()
        {
            foreach (var type in Enum.GetValues<PaymentMeansType>())
            {
                string code = type.ToCode();
                Assert.True(code == "ZZZ" || code.All(char.IsDigit), "Unexpected code " + code);
            }
        }

        [Fact]
        public void InvoiceType_has_the_8_codes_accepted_by_XRechnung()
        {
            var codes = Enum.GetValues<InvoiceType>().Select(t => t.ToCode()).OrderBy(c => c).ToArray();
            Assert.Equal(new[] { "326", "380", "381", "384", "389", "875", "876", "877" }, codes);
        }

        [Fact]
        public void InvoiceType_known_codes()
        {
            Assert.Equal("380", InvoiceType.CommercialInvoice.ToCode());
            Assert.Equal("384", InvoiceType.CorrectedInvoice.ToCode());
            Assert.Equal("389", InvoiceType.SelfBilledInvoice.ToCode());
        }
    }
}
