### Measuring .NET coverage

Run `dotnet test MarketWizard.Dispatch.Tests\MarketWizard.Dispatch.Tests.csproj --collect:"XPlat Code Coverage"`.
The test runner prints the path to the Cobertura XML report, which contains line and branch rates as well as per-class details. The report covers instrumented assemblies loaded by the test project; it does not include the AppHost or frontend, so its total is not a solution-wide coverage figure.

The PostgreSQL migration integration test requires its documented database configuration and otherwise skips. A skipped test does not demonstrate coverage of its behavior. Coverage is not a substitute for assertions or for testing against the production database provider.