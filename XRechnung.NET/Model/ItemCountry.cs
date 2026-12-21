#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class ItemCountry
    {
        /// <summary>BT-159 Item country of origin.</summary>
        [XmlElement("IdentificationCode", Namespace = UblNs.Cbc, Order = 1)] public string IdentificationCode { get; set; } = "";
    }
}
