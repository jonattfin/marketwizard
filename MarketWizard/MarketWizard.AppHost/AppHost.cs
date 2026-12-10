var builder = DistributedApplication.CreateBuilder(args);

var server = builder.AddDotnetProject("server", "../MarketWizard.Server/MarketWizard.Server.csproj")
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints();

builder.AddNextJsApp("webfrontend", "../frontend")
    .WithPnpm()
    .WithReference(server)
    .WithEnvironment("SERVER_HTTP", server.GetEndpoint("http"))
    .WaitFor(server);

builder.Build().Run();