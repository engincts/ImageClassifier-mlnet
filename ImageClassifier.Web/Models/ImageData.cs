namespace ImageClassifier.Web.Models;

/// <summary>Modelin giriş şeması (eğitimdekiyle birebir aynı).</summary>
public class ImageData
{
    public string ImagePath { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}
