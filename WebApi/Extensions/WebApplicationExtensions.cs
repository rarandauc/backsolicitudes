
using Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace SolicitudesInternas.WebApi.Extensions;

public static class WebApplicationExtensions
{
    public static async Task SeedDataAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        try
        {
            // Asegurar que la base de datos esté creada
            await context.Database.MigrateAsync();

            // Aquí podrías agregar data seeding si es necesario
            // await SeedInitialDataAsync(context);
        }
        catch (Exception ex)
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "Error al inicializar la base de datos");
        }
    }
}
