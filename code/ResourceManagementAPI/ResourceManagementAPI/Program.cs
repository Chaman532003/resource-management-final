using Microsoft.Extensions.DependencyInjection;
using ResourceManagement.Data_Access_Layer.Mappings;
using ResourceManagementAPI.Business_logic_layer.Interfaces;
using ResourceManagementAPI.Data_Access_Layer.Interfaces;
using ResourceManagementAPI.Repositories;
using ResourceManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
