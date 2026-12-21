#nullable enable
namespace XRechnung.NET.Validation
{
    public enum IssueSeverity
    {
        /// <summary>A rule that the invoice breaks ("muss" / "shall").</summary>
        Error,
        /// <summary>A rule written as "soll" / "should" in the specification.</summary>
        Warning
    }
}
