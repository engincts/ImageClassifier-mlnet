using ImageClassifier.Train.Models;
using Microsoft.ML;

namespace ImageClassifier.Train.Abstractions;

/// <summary>Tek bir görsel için tahmin üretir.</summary>
public interface IImagePredictor
{
    ImagePrediction Predict(ITransformer model, ImageData image);
}
