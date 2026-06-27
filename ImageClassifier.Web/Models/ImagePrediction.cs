using Microsoft.ML.Data;

namespace ImageClassifier.Web.Models;

/// <summary>Modelin ham çıktısı: tahmin edilen sınıf + skorlar.</summary>
public class ImagePrediction
{
    [ColumnName("PredictedLabel")]
    public string PredictedLabel { get; set; } = string.Empty;

    public float[] Score { get; set; } = System.Array.Empty<float>();
}
