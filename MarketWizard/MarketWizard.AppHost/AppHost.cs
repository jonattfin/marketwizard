var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .WithPgWeb();
var marketWizardDb = postgres.AddDatabase("MarketWizard");

var marketWizardCache = builder.AddRedis("MarketWizardCache");

var seq = builder.AddSeq("seq")
    .WithDataVolume()
    .WithEnvironment("ACCEPT_EULA", "Y")
    .ExcludeFromManifest();

var server = builder.AddDotnetProject("server", "../MarketWizard.Server/MarketWizard.Server.csproj")
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints()
    .WithReference(marketWizardDb)
    .WaitFor(marketWizardDb)
    .WithReference(marketWizardCache)
    .WithReference(seq);

var webfrontend = builder.AddNextJsApp("webfrontend", "../frontend")
    .WithPnpm()
    .WithReference(server)
    .WithEnvironment("SERVER_HTTP", server.GetEndpoint("http"))
    .WaitFor(server);

server.PublishWithContainerFiles(webfrontend, "wwwroot");

builder.Build().Run();