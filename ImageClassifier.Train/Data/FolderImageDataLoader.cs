using ImageClassifier.Train.Abstractions;
using ImageClassifier.Train.Models;

namespace ImageClassifier.Train.Data;

/// <summary>
/// Görselleri klasör yapısından okur. Her alt klasör bir sınıftır
/// (klasör adı = etiket).
/// </summary>
public sealed class FolderImageDataLoader : IImageDataLoader
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

    public IReadOnlyList<ImageData> Load(string imagesFolder)
    {
        if (!Directory.Exists(imagesFolder))
            return Array.Empty<ImageData>();

        return Directory
            .GetFiles(imagesFolder, "*", SearchOption.AllDirectories)
            .Where(file => AllowedExtensions.Contains(Path.GetExtension(file).ToLowerInvariant()))
            .Select(file => new ImageData
            {
                ImagePath = file,
                Label = Directory.GetParent(file)!.Name
            })
            .ToList();
    }
}
