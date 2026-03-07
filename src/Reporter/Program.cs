using Microsoft.AspNetCore.Builder;
using Reporter.Infrastructure.Kafka;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddKafkaConsumer(builder.Configuration);

WebApplication app = builder.Build();

app.Run();