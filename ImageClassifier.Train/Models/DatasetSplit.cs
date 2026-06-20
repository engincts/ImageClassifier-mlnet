using Microsoft.ML;

namespace ImageClassifier.Train.Models;

/// <summary>Eğitim/test olarak bölünmüş veri ve kaydetme için ham şema.</summary>
public sealed record DatasetSplit(IDataView TrainSet, IDataView TestSet, DataViewSchema Schema);
