namespace ImageClassifier.Web.Configuration;

/// <summary>Sınıflandırma ve dosya doğrulama ayarları tek yerde.</summary>
public static class ClassificationSettings
{
    /// <summary>Bu yüzdenin altındaki tahminler "emin değil" sayılır.</summary>
    public const double ConfidenceThreshold = 70.0;

    /// <summary>Kabul edilen en büyük dosya boyutu (10 MB).</summary>
    public const long MaxFileSizeBytes = 10 * 1024 * 1024;

    /// <summary>Kabul edilen dosya uzantıları.</summary>
    public static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg" };
}
