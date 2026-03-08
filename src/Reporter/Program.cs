using Microsoft.AspNetCore.Builder;
using Reporter.Application;
using Reporter.Infrastructure.Kafka;
using Reporter.Presentation.Grpc;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddKafkaConsumer(builder.Configuration)
    .AddGrpc();

WebApplication app = builder.Build();

app.Run();