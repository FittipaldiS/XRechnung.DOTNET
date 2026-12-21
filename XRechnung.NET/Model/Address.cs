#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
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
}
