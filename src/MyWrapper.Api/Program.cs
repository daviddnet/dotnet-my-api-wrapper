using Microsoft.ApplicationInsights.Extensibility;
using MyWrapper.Api.Middleware;
using MyWrapper.Application.Services;
using MyWrapper.Application.Mappers;
using MyWrapper.Infrastructure.Refit;
using MyWrapper.Infrastructure.AppInsights;
using MyWrapper.Shared;
using Refit;
using Polly;
using Polly.Extensions.Http;
using Polly.Timeout;

var builder = WebApplication.CreateBuilder(args);

// AppInsights
builder.Services.AddApplicationInsightsTelemetry();
builder.Services.AddSingleton<TelemetryConfiguration>(sp => TelemetryConfiguration.CreateDefault());

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

// Shared mappers
builder.Services.AddSingleton<IMapper<MyWrapper.Infrastructure.ExternalDtos.Pet, MyWrapper.Application.Dtos.PetDto>, PetToDtoMapper>();

// Audit
builder.Services.AddSingleton<MyWrapper.Infrastructure.AppInsights.IAuditService, AppInsightsAuditService>();

// Polly policies
static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .Or<TimeoutRejectedException>()
        .WaitAndRetryAsync(new[]
        {
            TimeSpan.FromMilliseconds(200),
            TimeSpan.FromMilliseconds(500),
            TimeSpan.FromSeconds(1)
        });
}

static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .CircuitBreakerAsync(3, TimeSpan.FromSeconds(30));
}

builder.Services.AddRefitClient<IPetstoreClient>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(builder.Configuration["PetStore:BaseUrl"] ?? "https://petstore.swagger.io/v2"))
    .AddPolicyHandler(GetRetryPolicy())
    .AddPolicyHandler(GetCircuitBreakerPolicy());

// Application services
builder.Services.AddScoped<IPetService, PetService>();

var app = builder.Build();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MyWrapper API",
        Version = "v1",
        Description = "Wrapper API"
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MyWrapper API v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ApiExceptionMiddleware>();

app.MapControllers();
app.Run();
