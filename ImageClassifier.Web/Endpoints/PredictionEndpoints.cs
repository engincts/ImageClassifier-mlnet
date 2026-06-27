using ImageClassifier.Web.Abstractions;

namespace ImageClassifier.Web.Endpoints;

/// <summary>Tahmin endpoint'lerini tek yerde toplar.</summary>
public static class PredictionEndpoints
{
    public static void MapPredictionEndpoints(this WebApplication app)
    {
        // Arayüz için sade endpoint (emin değilse "uncertain" döner)
        app.MapPost("/predict", async (HttpRequest request, IImageClassifier classifier) =>
        {
            if (!request.HasFormContentType)
                return Results.BadRequest(new { error = "Form-data bekleniyor." });

            var form = await request.ReadFormAsync();
            var result = await classifier.ClassifyAsync(form.Files["image"]);

            var label = result.IsConfident ? result.PredictedLabel : "uncertain";
            return Results.Ok(new
            {
                label,
                confidence = result.Confidence,
                isConfident = result.IsConfident
            });
        });

        // Programatik API: tahmin + güven bayrağı + tüm sınıf skorları
        // Programatik API: emin değilse predictedLabel "uncertain" olur
        app.MapPost("/api/predict", async (HttpRequest request, IImageClassifier classifier) =>
        {
            if (!request.HasFormContentType)
                return Results.BadRequest(new { error = "multipart/form-data ile 'image' alanı gönderin." });

            var form = await request.ReadFormAsync();
            var result = await classifier.ClassifyAsync(form.Files["image"]);

            return Results.Ok(new
            {
                predictedLabel = result.IsConfident ? result.PredictedLabel : "uncertain",
                bestGuess = result.PredictedLabel,
                confidence = result.Confidence,
                isConfident = result.IsConfident,
                scores = result.Scores
            });
        });
    }
}
