using MarketWizard.Application;
using MarketWizard.Infrastructure;
using MarketWizard.Server.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();
builder.AddSeqEndpointIfConfigured();

// Add services to the container.
builder.Services.AddProblemDetails();

builder.AddInfrastructureServices();
builder.AddApplicationServices();
builder.Services.AddAccountAuthentication(builder.Environment);

builder.Services.AddGraphQLServices();

var app = builder.Build();

app.Services.UseModuleSchedulers();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();
app.UseWebSockets();
app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapGraphQL();

app.UseFileServer();

app.Run();