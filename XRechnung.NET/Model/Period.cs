#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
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
}
