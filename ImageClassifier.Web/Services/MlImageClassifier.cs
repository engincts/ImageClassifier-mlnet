using ImageClassifier.Web.Abstractions;
using ImageClassifier.Web.Configuration;
using ImageClassifier.Web.Exceptions;
using ImageClassifier.Web.Models;
using Microsoft.Extensions.ML;

namespace ImageClassifier.Web.Services;

/// <summary>
/// ML.NET modeliyle tahmin yapan servis. Girdiyi doğrular, ham skorları sınıf
/// adlarıyla eşleştirir, güven eşiğine göre IsConfident bayrağını hesaplar.
/// </summary>
public sealed class MlImageClassifier(
    PredictionEnginePool<ImageData, ImagePrediction> pool,
    IClassNameProvider classNameProvider) : IImageClassifier
{
    public async Task<PredictionResult> ClassifyAsync(IFormFile? file)
    {
        // --- Doğrulama ---
        if (file is null || file.Length == 0)
            throw new ImageValidationException("Görsel bulunamadı. 'image' alanında bir dosya gönderin.");

        if (file.Length > ClassificationSettings.MaxFileSizeBytes)
        {
            var maxMb = ClassificationSettings.MaxFileSizeBytes / (1024 * 1024);
            throw new ImageValidationException($"Dosya çok büyük. En fazla {maxMb} MB kabul edilir.");
        }

        var ext = Path.GetExtension(file.FileName);
        if (!ClassificationSettings.AllowedExtensions.Contains(ext))
            throw new ImageValidationException("Sadece görsel dosyaları kabul edilir (png, jpg, jpeg).");

        // --- Geçici dosyaya yaz ---
        var tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ext);
        await using (var stream = File.Create(tempPath))
            await file.CopyToAsync(stream);

        try
        {
            ImagePrediction prediction;
            try
            {
                prediction = pool.Predict(ModelSettings.ModelName,
                    new ImageData { ImagePath = tempPath });
            }
            catch
            {
                // Model görseli açamadıysa (bozuk/desteklenmeyen) anlamlı hata ver
                throw new ImageValidationException(
                    "Görsel okunamadı; dosya bozuk veya desteklenmeyen formatta olabilir.");
            }

            IReadOnlyList<string> names = classNameProvider.ClassNames;
            var scores = prediction.Score
                .Select((s, i) => new ClassScore(
                    i < names.Count ? names[i] : $"class_{i}",
                    Math.Round(s * 100, 2)))
                .OrderByDescending(x => x.Score)
                .ToList();

            var confidence = scores.Count > 0 ? scores[0].Score : 0;
            var isConfident = confidence >= ClassificationSettings.ConfidenceThreshold;

            return new PredictionResult(prediction.PredictedLabel, confidence, isConfident, scores);
        }
        finally
        {
            if (File.Exists(tempPath)) File.Delete(tempPath);
        }
    }
}
