using ImageClassifier.Train.Abstractions;
using ImageClassifier.Train.Configuration;
using Microsoft.ML;
using Microsoft.ML.Vision;

namespace ImageClassifier.Train.Training;

/// <summary>
/// Transfer learning (ResNet v2 101) ile çok sınıflı görsel sınıflandırma modeli eğitir.
/// Ön işleme, eğitim ve key->etiket dönüşümü tek pipeline'da birleştirilir; böylece
/// kaydedilen model ham görselle (ImagePath) doğrudan tahmin yapabilir.
/// </summary>
public sealed class ImageClassificationModelTrainer(MLContext mlContext, TrainingOptions options)
    : IModelTrainer
{
    public ITransformer Train(IDataView trainSet, IDataView validationSet)
    {
        // Etiketi key'e çevir + ham görsel byte'larını yükle
        var preprocessing = mlContext.Transforms.Conversion
            .MapValueToKey(outputColumnName: "LabelAsKey", inputColumnName: "Label")
            .Append(mlContext.Transforms.LoadRawImageBytes(
                outputColumnName: "Image",
                imageFolder: options.ImagesFolder,
                inputColumnName: "ImagePath"));

        // Doğrulama setini de ön işle (trainer hazır işlenmiş veri bekler)
        var preprocessedValidation = preprocessing.Fit(validationSet).Transform(validationSet);

        var trainerOptions = new ImageClassificationTrainer.Options
        {
            FeatureColumnName = "Image",
            LabelColumnName = "LabelAsKey",
            Arch = ImageClassificationTrainer.Architecture.ResnetV2101,
            Epoch = options.Epoch,
            BatchSize = options.BatchSize,
            LearningRate = options.LearningRate,
            MetricsCallback = metrics => Console.WriteLine(metrics),
            ValidationSet = preprocessedValidation
        };

        var pipeline = preprocessing
            .Append(mlContext.MulticlassClassification.Trainers.ImageClassification(trainerOptions))
            .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

        Console.WriteLine("Eğitim başlıyor... (ilk çalıştırmada ResNet ağırlıkları indirilir)");
        return pipeline.Fit(trainSet);
    }
}
