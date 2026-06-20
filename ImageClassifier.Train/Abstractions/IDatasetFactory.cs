using ImageClassifier.Train.Models;

namespace ImageClassifier.Train.Abstractions;

/// <summary>Görsel listesini eğitim/test setlerine dönüştürür.</summary>
public interface IDatasetFactory
{
    DatasetSplit Create(IReadOnlyList<ImageData> images);
}
