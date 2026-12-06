using Scalar.AspNetCore;
using minimal_products_api.DataAccess;
using minimal_products_api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDataAccess(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/docs", cfg =>
    {
        cfg.Title = "Products Minimal API";
        cfg.Theme = ScalarTheme.Mars;
    });
}

app.UseHttpsRedirection();

app.MapProductEndpoints();

app.Run();

public partial class Program;
