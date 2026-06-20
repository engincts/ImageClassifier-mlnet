namespace ImageClassifier.Train.Models;

/// <summary>Tek bir görselin yolu ve etiketi (sınıf adı).</summary>
public class ImageData
{
    public string ImagePath { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}
