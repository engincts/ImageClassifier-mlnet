using ImageClassifier.Train.Models;
using Microsoft.ML;

namespace ImageClassifier.Train.Abstractions;

/// <summary>Eğitilmiş modeli test setinde değerlendirir.</summary>
public interface IModelEvaluator
{
    EvaluationResult Evaluate(ITransformer model, IDataView testSet);
}
