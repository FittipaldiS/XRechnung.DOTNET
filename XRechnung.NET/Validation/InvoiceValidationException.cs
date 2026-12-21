#nullable enable
namespace XRechnung.NET.Validation
{
    public class InvoiceValidationException : Exception
    {
        public InvoiceValidationException(IReadOnlyList<ValidationIssue> issues)
            : base("The invoice breaks " + issues.Count + " rule(s):" + Environment.NewLine + string.Join(Environment.NewLine, issues))
        {
            Issues = issues;
        }

        public IReadOnlyList<ValidationIssue> Issues { get; }
    }
}
