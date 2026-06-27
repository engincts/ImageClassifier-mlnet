using ImageClassifier.Web.Abstractions;

namespace ImageClassifier.Web.Endpoints;

/// <summary>Servis sağlığı ve bilgi endpoint'leri.</summary>
public static class HealthEndpoints
{
    public static void MapHealthEndpoints(this WebApplication app)
    {
        // Servisin ayakta olup olmadığını ve modelin yüklü olduğunu bildirir
        app.MapGet("/health", (IClassNameProvider provider) =>
        {
            var classes = provider.ClassNames;
            var loaded = classes.Count > 0;
            return Results.Ok(new
            {
                status = loaded ? "ok" : "degraded",
                model = loaded ? "loaded" : "not_loaded",
                classes = classes.Count
            });
        });

        // Modelin tanıdığı sınıflar
        app.MapGet("/api/classes", (IClassNameProvider provider) =>
            Results.Ok(new { classes = provider.ClassNames }));
    }
}
