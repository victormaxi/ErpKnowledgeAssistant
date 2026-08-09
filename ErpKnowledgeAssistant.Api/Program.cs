using ErpKnowledgeAssistant.Api.Endpoints;
using ErpKnowledgeAssistant.Application.Extensions;   // ✅ add this
using ErpKnowledgeAssistant.Infrastructure.Extensions; // ✅ add this
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddApplicationServices();     // now found
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();              // after installing Swashbuckle

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapKnowledgeEndpoints();

app.Run();