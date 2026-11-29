var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .WithPgWeb();
var marketWizardDb = postgres.AddDatabase("MarketWizard");

var marketWizardCache = builder.AddRedis("MarketWizardCache");

var server = builder.AddDotnetProject("server", "../MarketWizard.Server/MarketWizard.Server.csproj")
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints()
    .WithReference(marketWizardDb)
    .WaitFor(marketWizardDb)
    .WithReference(marketWizardCache);

var webfrontend = builder.AddNextJsApp("webfrontend", "../frontend")
    .WithReference(server)
    .WaitFor(server);

server.PublishWithContainerFiles(webfrontend, "wwwroot");

builder.Build().Run();