using Microsoft.Extensions.DependencyInjection;
using Orbit;

namespace Orbit.Local;

public static class OrbitOptionsBuilderExtensions
{
    public static OrbitOptionsBuilder UseLocalFileBuffer(this OrbitOptionsBuilder builder, string baseDirectory)
    {
        builder.UseBuffer<LocalFileBuffer>();
        builder.Services.AddSingleton(new LocalFileBufferOptions()
        {
            BaseDirectory = baseDirectory,
        });
        
        return builder;
    }
}

