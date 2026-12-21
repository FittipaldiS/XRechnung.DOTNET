#nullable enable
namespace XRechnung.NET.Validation
{
    /// <summary>Which groups of rules to check.</summary>
    [Flags]
    public enum RuleSets
    {
        /// <summary>EN 16931 business rules (BR-xx, BR-CO-xx and the VAT category rules).</summary>
        En16931 = 1,
        /// <summary>Peppol BIS Billing 3.0 rules that XRechnung 3.0 adopted (PEPPOL-EN16931-Rxxx).</summary>
        Peppol = 2,
        /// <summary>German CIUS rules (BR-DE-xx).</summary>
        XRechnung = 4,
        /// <summary>Everything that XRechnung 3.0 requires.</summary>
        All = En16931 | Peppol | XRechnung
    }
}
