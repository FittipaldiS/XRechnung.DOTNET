using XRechnung.NET.Model;
using XRechnung.NET.Validation;
using Xunit;

namespace XRechnung.NET.Tests;

public class ValidatorTests
{
    [Fact]
    public void Validate_rejects_null_invoice()
    {
        Assert.Throws<ArgumentNullException>(() => EInvoiceValidator.Validate(null!));
    }

    [Fact]
    public void Validate_reports_missing_required_invoice_fields()
    {
        var issues = EInvoiceValidator.Validate(new EInvoice(), RuleSets.En16931);
        var ruleIds = issues.Select(issue => issue.RuleId).ToArray();

        Assert.Contains("BR-02", ruleIds);
        Assert.Contains("BR-06", ruleIds);
        Assert.Contains("BR-07", ruleIds);
        Assert.Contains("BR-16", ruleIds);
    }

    [Fact]
    public void Validate_can_run_no_rule_sets()
    {
        var issues = EInvoiceValidator.Validate(new EInvoice(), (RuleSets)0);

        Assert.Empty(issues);
    }

    [Fact]
    public void Is_valid_is_false_for_invoice_with_errors()
    {
        Assert.False(EInvoiceValidator.IsValid(new EInvoice(), RuleSets.En16931));
    }

    [Fact]
    public void Throw_if_invalid_exposes_validation_issues()
    {
        var exception = Assert.Throws<InvoiceValidationException>(
            () => EInvoiceValidator.ThrowIfInvalid(new EInvoice(), RuleSets.En16931));

        Assert.NotEmpty(exception.Issues);
        Assert.Contains("BR-02", exception.Issues.Select(issue => issue.RuleId));
    }
}
