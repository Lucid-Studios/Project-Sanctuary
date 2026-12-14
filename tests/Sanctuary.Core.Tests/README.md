# What do the tests establish?

From the repository root with the .NET 8 SDK, run the public suite.

```sh
dotnet test tests/Sanctuary.Core.Tests/Sanctuary.Core.Tests.csproj -c Release
```

Check that the runner discovered tests and that they passed. Read the first
failure before changing anything. Keep local output private.

In [the test file](SanctuaryReceiptServiceTests.cs), search for these examples.

- `GelAdmissionRequiresPrimeAndOtherReviewEvidence` checks two refusals.
  Predict the result when only Prime is declared, then when only Prime is missing.
  Both should leave the gates closed.
- `PrePersonifiedIndustrialRenderingMapsDomainAperturesWithoutActualActivation`
  checks the rendering record and closed gates. The quality of an explanation
  for a particular audience remains a [research question](../../docs/FUTURES.md).

A passing run measures behavior under the tested conditions. Independent
witness custody and release approval require separate review.

[Read a receipt](../../src/Sanctuary.Core/README.md) · [Release checklist](../../docs/RELEASE_CHECKLIST.md)
