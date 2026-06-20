namespace ImageClassifier.Train.Configuration;

/// <summary>Eğitimle ilgili tüm ayarlar tek yerde (sihirli sayı yok).</summary>
public class TrainingOptions
{
    public string ImagesFolder { get; init; } = ResolveImagesFolder();
    public string ModelPath { get; init; } = "model.zip";
    public int Epoch { get; init; } = 50;
    public int BatchSize { get; init; } = 10;
    public float LearningRate { get; init; } = 0.01f;
    public double TestFraction { get; init; } = 0.2;

    // Çalışma klasöründen (bin/Debug/...) yukarı doğru "assets/images" arar.
    // Böylece görselleri proje klasörüne koyman yeterli olur.
    private static string ResolveImagesFolder()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "assets", "images");
            if (Directory.Exists(candidate)) return candidate;
            dir = dir.Parent;
        }
        return Path.Combine(AppContext.BaseDirectory, "assets", "images");
    }
}
