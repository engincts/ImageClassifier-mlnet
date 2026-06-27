namespace ImageClassifier.Web.Models;

/// <summary>Tek bir sınıfın adı ve yüzde skoru.</summary>
public sealed record ClassScore(string Label, double Score);

/// <summary>API'nin döndürdüğü temiz sonuç (DTO).</summary>
public sealed record PredictionResult(
    string PredictedLabel,
    double Confidence,
    bool IsConfident,
    IReadOnlyList<ClassScore> Scores);
