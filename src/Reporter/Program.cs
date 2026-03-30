using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Reporter.Application;
using Reporter.Infrastructure.CancellationCollector;
using Reporter.Infrastructure.Kafka;
using Reporter.Infrastructure.Npgsql;
using Reporter.Infrastructure.Processer;
using Reporter.Infrastructure.Redis;
using Reporter.Presentation.Grpc;
using Reporter.Presentation.Rest;
using Scalar.AspNetCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddKafkaConsumer(builder.Configuration)
    .AddNpgsql(builder.Configuration)
    .AddRest()
    .AddOpenApi()
    .AddGrpcApi(builder.Configuration)
    .AddProcesser(builder.Configuration)
    .AddRedis(builder.Configuration)
    .AddCancellationCollector(builder.Configuration);

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.Services.MigrateUp();
app.UseRateLimiter();
app.MapControllers();
app.MapGrpc();

app.Run();