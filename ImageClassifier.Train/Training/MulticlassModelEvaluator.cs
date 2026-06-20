using ImageClassifier.Train.Abstractions;
using ImageClassifier.Train.Models;
using Microsoft.ML;

namespace ImageClassifier.Train.Training;

/// <summary>Çok sınıflı sınıflandırma metriklerini hesaplar.</summary>
public sealed class MulticlassModelEvaluator(MLContext mlContext) : IModelEvaluator
{
    public EvaluationResult Evaluate(ITransformer model, IDataView testSet)
    {
        var predictions = model.Transform(testSet);
        var metrics = mlContext.MulticlassClassification.Evaluate(
            predictions, labelColumnName: "LabelAsKey");

        return new EvaluationResult(
            metrics.MacroAccuracy,
            metrics.MicroAccuracy,
            metrics.LogLoss);
    }
}
