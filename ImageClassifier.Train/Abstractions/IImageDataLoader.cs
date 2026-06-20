using ImageClassifier.Train.Models;

namespace ImageClassifier.Train.Abstractions;

/// <summary>Görselleri bir kaynaktan (klasör, veritabanı, vb.) yükler.</summary>
public interface IImageDataLoader
{
    IReadOnlyList<ImageData> Load(string imagesFolder);
}
