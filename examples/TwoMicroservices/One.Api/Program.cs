using Orbit;
using Orbit.Http;
using Orbit.Local;
using Orbit.MediatR;
using Shared;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddMediatR(p =>
{
    p.RegisterServicesFromAssemblies(typeof(Program).Assembly, typeof(GetWeatherForecast).Assembly);
});

builder.Services.AddOpenApi();
builder.Services.AddOrbit(
    p => p
        .UseMeshConfiguration(builder.Configuration.GetSection("MeshConfiguration"))
        .UseHttpTransport()
        .UseMediatR(typeof(Program).Assembly, typeof(GetWeatherForecast).Assembly)
        .UseLocalFileBuffer(Environment.GetEnvironmentVariable("LOCAL_BUFFER_DIRECTORY")!));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseOrbit();
app.UseHttpsRedirection();
app.Run();
