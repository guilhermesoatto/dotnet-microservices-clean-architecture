using Microsoft.EntityFrameworkCore;
using MassTransit;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using Analysis.Application.Consumers;
using Analysis.Application.Services;
using Analysis.Domain.Repositories;
using Analysis.Infrastructure.Persistence;
using Analysis.Infrastructure.Repositories;
using Analysis.Infrastructure.Services;
using Shared.Common.Application;

var builder = Host.CreateApplicationBuilder(args);

// Database
builder.Services.AddDbContext<AnalysisDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AnalysisDb")));

// Repositories
builder.Services.AddScoped<IAnalysisResultRepository, AnalysisResultRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<IAnalysisService, AnalysisService>();

// MassTransit with RabbitMQ
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<TelemetryEventConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMQ:Host"] ?? "localhost", "/", h =>
        {
            h.Username(builder.Configuration["RabbitMQ:Username"] ?? "guest");
            h.Password(builder.Configuration["RabbitMQ:Password"] ?? "guest");
        });

        cfg.ConfigureEndpoints(context);
    });
});

// OpenTelemetry
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("Analysis.Worker"))
    .WithMetrics(metrics =>
    {
        metrics
            .AddRuntimeInstrumentation()
            .AddPrometheusExporter();
    });

var host = builder.Build();
host.Run();
