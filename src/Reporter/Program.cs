using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Reporter.Application;
using Reporter.Infrastructure.Kafka;
using Reporter.Presentation.Grpc;
using Reporter.Presentation.Rest;
using Scalar.AspNetCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddKafkaConsumer(builder.Configuration)
    .AddRest()
    .AddOpenApi()
    .AddGrpc();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();
app.Run();