#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class Country
    {
        [XmlElement("IdentificationCode", Namespace = UblNs.Cbc, Order = 1)] public string IdentificationCode { get; set; } = "";
    }
}
