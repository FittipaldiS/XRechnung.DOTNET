#nullable enable
using System.Xml.Serialization;

namespace XRechnung.NET.Model
{
    /// <summary>Date without time: &lt;cbc:IssueDate&gt;2026-12-19&lt;/cbc:IssueDate&gt;. Write <c>IssueDate = new DateTime(2026, 12, 19)</c>.</summary>
    public class Date
    {
        public Date() { }
        public Date(DateTime value) { Value = value; }

        [XmlText(DataType = "date")] public DateTime Value { get; set; }

        public static implicit operator Date(DateTime value) => new Date(value);
        public override string ToString() => Value.ToString("yyyy-MM-dd");
    }
}
