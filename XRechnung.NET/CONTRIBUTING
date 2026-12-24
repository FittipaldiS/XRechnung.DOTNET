# Contributing to XRechnung.NET

Thank you for helping. This document explains how to propose a change.

## Before you start

- **Open an issue first** for anything bigger than a typo or a small fix, so we can agree on the approach before you write code.
- Check that your idea fits the scope: XRechnung 3.0 (UBL Invoice) only, for now. ZUGFeRD, Peppol BIS, other countries and format conversion are on the roadmap but not in scope of a normal PR.

## Design rules

These decisions are deliberate. A PR that breaks them will be asked to change.

1. **The package does not calculate.** No line amounts, VAT breakdown or totals computed inside the library. The caller provides them. (Test helpers may calculate, since they play the role of the caller.)
2. **Validation is opt-in.** Building or saving an invoice never runs the validator by itself.
3. **Follow the standard, not guesses.** Every code, rule or element must come from an official source: EN 16931, the XRechnung specification, the UBL 2.1 schema, or the official code lists. Name the source in the PR.
4. **Only what XRechnung needs.** Do not add UBL elements that XRechnung does not use.
5. **Public API stays small and readable.** Fluent methods return `this`, take simple arguments, and have an XML doc comment that names the EN 16931 field (for example `BT-3`, `BG-4`).

## Code style

- Target `net10.0`, nullable reference types enabled.
- Every public type and member has an XML documentation comment (`///`).
- Model classes use `[XmlElement]` attributes with the correct namespace and `Order`. Never remove or reorder them without checking the XML output: element order is part of the UBL schema.
- Keep the code in the existing structure: model in `Model`, validator in `Validation`, fluent API in `FluentInvoice`.

## Tests

- Every change needs a test. A bug fix needs a test that fails before the fix.
- Run all tests before you push:

  ```
  dotnet test
  ```

- Use `TestInvoices.Valid()` as the base for a valid invoice and change only what your test is about.
- **Do not change or delete existing tests** to make your change pass, unless the test itself is wrong. Explain why in the PR.
- A new validator rule needs two tests: one invoice that triggers it, one that does not.
- New XML output should also be checked against the UBL 2.1 XSD.

## Validator rules

- Use the official rule id (for example `BR-DE-15`, `PEPPOL-EN16931-R010`) as the issue's `RuleId`.
- Give the severity the specification gives: `Error`, or `Warning` where the rule is a warning.
- Link or quote the rule from the specification in the PR description.
- The validator is a first filter. It does not replace the official KoSIT validator. If you are unsure whether a rule applies, say so in the PR.

## Code lists

Enums (such as `InvoiceType`, `PaymentMeansType`) are generated from the official lists. When you change one, say which list and which version you used, and keep the numeric code as the enum value.

## Pull request checklist

- [ ] The change is described and linked to an issue
- [ ] The official source for any rule, code or element is named
- [ ] `dotnet test` passes
- [ ] New or changed behaviour has tests
- [ ] No existing test was weakened or removed
- [ ] Public members have XML documentation
- [ ] The README is updated if the public API changed
- [ ] No calculation was added to the library
- [ ] If the XML changed: output checked against the UBL 2.1 XSD (and, where possible, the KoSIT validator)

## Commit messages and PR size

- Short, clear commit messages in English ("Add BR-DE-18 rule", "Fix line numbering in AddInvoiceLines").
- One topic per pull request. Small PRs are reviewed faster.

## Reporting problems

For a bug, include the invoice XML (remove personal data), the code that produced it, the expected result and the actual result. A rejected invoice from the official validator is the most useful report.

## License

By contributing you agree that your work is released under the [MIT License](LICENSE.txt).
