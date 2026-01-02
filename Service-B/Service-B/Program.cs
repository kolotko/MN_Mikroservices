using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Service_B;
using Steeltoe.Common.Http.Discovery;
using Steeltoe.Discovery.Client;
using Steeltoe.Discovery.Consul;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddServiceDiscovery(o => o.UseConsul());
builder.Services
    .AddHttpClient<ServiceA>(httpClient => httpClient.BaseAddress = new Uri("http://service-a-name"))
    .AddServiceDiscovery()
    .AddRoundRobinLoadBalancer();

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(serviceName: builder.Configuration.GetSection("consul").GetSection("discovery")["serviceName"]))
    .WithTracing(tracing =>
    {
        tracing.AddAspNetCoreInstrumentation();
        tracing.AddHttpClientInstrumentation();
        tracing.AddSource(builder.Configuration.GetSection("consul").GetSection("discovery")["serviceName"]);
        tracing.AddOtlpExporter(otlpOptions =>
        {
            otlpOptions.Endpoint = new Uri(builder.Configuration["OtlpEndpoint"]);
        });
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/api/service-b", async (ServiceA serviceA) =>
{
    var result = await serviceA.AskServiceAAsync();
    if (result)
    {
        return Results.Ok(new { Service = "B", Message = "Hello from Service B" });
    }
    return Results.Ok(new { Service = "B", Message = "Service A invalid response" });
});

app.MapGet("/health", () => Results.Ok("healthy"));

app.Run();
