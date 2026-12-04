
var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Register YARP and load routing configuration
builder.Services
    .AddReverseProxy()
    .AddServiceDiscoveryDestinationResolver()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.MapDefaultEndpoints();

// Enable reverse proxy routing
app.MapReverseProxy();

app.Run();

