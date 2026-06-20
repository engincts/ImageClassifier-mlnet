using Microsoft.ML.Data;

namespace ImageClassifier.Train.Models;

/// <summary>Model çıktısı: tahmin edilen sınıf ve her sınıf için skorlar.</summary>
public class ImagePrediction
{
    [ColumnName("PredictedLabel")]
    public string PredictedLabel { get; set; } = string.Empty;

    public float[] Score { get; set; } = Array.Empty<float>();
}
