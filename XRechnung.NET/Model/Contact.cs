#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    public class Contact
    {
        /// <summary>BT-41 / BT-56 Contact point.</summary>
        [XmlElement("Name", Namespace = UblNs.Cbc, Order = 1)] public string? Name { get; set; }
        /// <summary>BT-42 / BT-57 Telephone.</summary>
        [XmlElement("Telephone", Namespace = UblNs.Cbc, Order = 2)] public string? Telephone { get; set; }
        /// <summary>BT-43 / BT-58 E-mail.</summary>
        [XmlElement("ElectronicMail", Namespace = UblNs.Cbc, Order = 3)] public string? ElectronicMail { get; set; }
    }
}
