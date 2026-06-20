using ImageClassifier.Train.Abstractions;
using ImageClassifier.Train.Models;
using Microsoft.ML;

namespace ImageClassifier.Train.Prediction;

/// <summary>Tek görsel için PredictionEngine üzerinden tahmin yapar.</summary>
public sealed class ImagePredictor(MLContext mlContext) : IImagePredictor
{
    public ImagePrediction Predict(ITransformer model, ImageData image)
    {
        var engine = mlContext.Model.CreatePredictionEngine<ImageData, ImagePrediction>(model);
        return engine.Predict(image);
    }
}
