using Microsoft.Extensions.ML;
using Microsoft.ML.Data;

var builder = WebApplication.CreateBuilder(args);

// Eðitilen modeli (model.zip) thread-safe bir havuz üzerinden yükle
builder.Services.AddPredictionEnginePool<ImageData, ImagePrediction>()
    .FromFile(modelName: "ImageClassifier", filePath: "model.zip", watchForChanges: true);

var app = builder.Build();

app.UseDefaultFiles();   // wwwroot/index.html
app.UseStaticFiles();

app.MapPost("/predict", async (HttpRequest request,
    PredictionEnginePool<ImageData, ImagePrediction> pool) =>
{
    if (!request.HasFormContentType)
        return Results.BadRequest(new { error = "Form-data bekleniyor." });

    var form = await request.ReadFormAsync();
    var file = form.Files["image"];
    if (file is null || file.Length == 0)
        return Results.BadRequest(new { error = "Görsel bulunamadý." });

    // Yüklenen görseli geçici dosyaya yaz (model giriþ olarak dosya yolu bekliyor)
    var tempPath = Path.Combine(Path.GetTempPath(),
        Guid.NewGuid() + Path.GetExtension(file.FileName));
    await using (var stream = File.Create(tempPath))
        await file.CopyToAsync(stream);

    try
    {
        var prediction = pool.Predict(modelName: "ImageClassifier",
            new ImageData { ImagePath = tempPath });

        float confidence = prediction.Score is { Length: > 0 }
            ? prediction.Score.Max() : 0f;

        return Results.Ok(new
        {
            label = prediction.PredictedLabel,
            confidence = Math.Round(confidence * 100, 1)
        });
    }
    finally
    {
        if (File.Exists(tempPath)) File.Delete(tempPath);
    }
});

app.Run();

// ---- Modelin giriþ/çýkýþ þemalarý (eðitimdekiyle birebir ayný) ----
public class ImageData
{
    public string ImagePath { get; set; } = "";
    public string Label { get; set; } = "";
}

public class ImagePrediction
{
    [ColumnName("PredictedLabel")]
    public string PredictedLabel { get; set; } = "";
    public float[] Score { get; set; } = System.Array.Empty<float>();
}