using ImageClassifier.Train.Abstractions;
using ImageClassifier.Train.Configuration;
using ImageClassifier.Train.Models;
using Microsoft.ML;

namespace ImageClassifier.Train.Data;

/// <summary>
/// ML.NET IDataView'e dönüştürür, karıştırır ve eğitim/test olarak böler.
/// </summary>
public sealed class MlDatasetFactory(MLContext mlContext, TrainingOptions options) : IDatasetFactory
{
    public DatasetSplit Create(IReadOnlyList<ImageData> images)
    {
        IDataView data = mlContext.Data.LoadFromEnumerable(images);
        data = mlContext.Data.ShuffleRows(data);

        var split = mlContext.Data.TrainTestSplit(data, testFraction: options.TestFraction);
        return new DatasetSplit(split.TrainSet, split.TestSet, data.Schema);
    }
}
