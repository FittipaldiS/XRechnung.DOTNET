using Xunit;

namespace XRechnung.NET.Tests
{
    public class XmlTests
    {
        [Fact]
        public void Xml_contains_the_main_elements()
        {
            string xml = TestInvoices.Valid().ToXml();

            Assert.Contains("<cbc:CustomizationID>urn:cen.eu:en16931:2017#compliant#urn:xeinkauf.de:kosit:xrechnung_3.0</cbc:CustomizationID>", xml);
            Assert.Contains("<cbc:ID>2026-0001</cbc:ID>", xml);
            Assert.Contains("<cbc:IssueDate>2026-12-23</cbc:IssueDate>", xml);
            Assert.Contains("<cbc:InvoiceTypeCode>380</cbc:InvoiceTypeCode>", xml);
            Assert.Contains("<cbc:BuyerReference>04011000-1234512345-35</cbc:BuyerReference>", xml);
        }

        [Fact]
        public void Amounts_are_written_with_their_currency()
        {
            string xml = TestInvoices.Valid().ToXml();

            Assert.Contains("currencyID=\"EUR\">955.00<", xml);        // 10 x 95.50
            Assert.Contains("currencyID=\"EUR\">181.45<", xml);        // 19 % VAT
            Assert.Contains("currencyID=\"EUR\">1136.45<", xml);       // payable amount
        }

        [Fact]
        public void Optional_elements_that_are_not_set_are_not_written()
        {
            string xml = TestInvoices.Valid().ToXml();

            Assert.DoesNotContain("TaxPointDate", xml);
            Assert.DoesNotContain("OrderReference", xml);
            Assert.DoesNotContain("xsi:nil", xml);
        }

        [Fact]
        public void Reading_and_writing_again_gives_the_same_xml()
        {
            string xml = TestInvoices.Valid().ToXml();

            string again = XRechnung.NET.Model.EInvoice.FromXml(xml).ToXml();

            Assert.Equal(xml, again);
        }

        [Fact]
        public void Xml_has_no_byte_order_mark_and_is_utf8()
        {
            using var stream = new MemoryStream();
            TestInvoices.Valid().Save(stream);
            byte[] bytes = stream.ToArray();

            Assert.False(bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF, "BOM found");
            Assert.Contains("encoding=\"utf-8\"", System.Text.Encoding.UTF8.GetString(bytes, 0, 100).ToLowerInvariant());
        }

        [Fact]
        public void Special_characters_survive_the_round_trip()
        {
            var e = TestInvoices.Valid();
            e.InvoiceLines[0].Item.Name = "Beratung & Schulung <Größe> \"A\"";

            var back = XRechnung.NET.Model.EInvoice.FromXml(e.ToXml());

            Assert.Equal("Beratung & Schulung <Größe> \"A\"", back.InvoiceLines[0].Item.Name);
        }
    }
}
