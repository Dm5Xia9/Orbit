using MediatR;
using Microsoft.AspNetCore.Mvc;
using Orbit;
using Orbit.Http;
using Orbit.Local;
using Orbit.MediatR;
using Shared;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMediatR(p =>
{
    p.RegisterServicesFromAssemblies(typeof(Program).Assembly, typeof(GetWeatherForecast).Assembly);
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddOrbit(
    p => p
        .UseMeshConfiguration(builder.Configuration.GetSection("MeshConfiguration"))
        .UseHttpTransport()
        .UseMediatR(typeof(Program).Assembly, typeof(GetWeatherForecast).Assembly)
        .UseLocalFileBuffer(Environment.GetEnvironmentVariable("LOCAL_BUFFER_DIRECTORY")!));

var app = builder.Build();

app.UseOrbit();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", async ([FromServices] IMediator mediator) =>
    {
        var forecast = await mediator.Send(new GetWeatherForecast());

        return forecast;
    })
    .WithName("GetWeatherForecast");

app.Run();