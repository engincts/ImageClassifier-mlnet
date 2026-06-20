using ImageClassifier.Train.Abstractions;
using ImageClassifier.Train.Configuration;
using ImageClassifier.Train.Models;

namespace ImageClassifier.Train.Workflow;

/// <summary>
/// Tüm adımları sırayla yürütür. Yalnızca arayüzlere bağımlıdır;
/// hangi sınıfın kullanılacağına Program.cs (composition root) karar verir.
/// </summary>
public sealed class TrainingWorkflow(
    IImageDataLoader loader,
    IDatasetFactory datasetFactory,
    IModelTrainer trainer,
    IModelEvaluator evaluator,
    IModelStorage storage,
    IImagePredictor predictor,
    TrainingOptions options)
{
    public void Run()
    {
        var images = loader.Load(options.ImagesFolder);
        if (images.Count == 0)
        {
            Console.WriteLine($"Görsel bulunamadı: {options.ImagesFolder}");
            Console.WriteLine("assets/images/<sinif_adi>/*.jpg yapısında görselleri ekleyin.");
            return;
        }

        var classCount = images.Select(i => i.Label).Distinct().Count();
        Console.WriteLine($"Toplam {images.Count} görsel, {classCount} sınıf bulundu.");

        var dataset = datasetFactory.Create(images);
        var model = trainer.Train(dataset.TrainSet, dataset.TestSet);

        var result = evaluator.Evaluate(model, dataset.TestSet);
        Console.WriteLine($"Macro accuracy: {result.MacroAccuracy:P2}");
        Console.WriteLine($"Micro accuracy: {result.MicroAccuracy:P2}");
        Console.WriteLine($"Log-loss: {result.LogLoss:F4}");

        storage.Save(model, dataset.Schema, options.ModelPath);

        var sample = images[0];
        var prediction = predictor.Predict(model, new ImageData { ImagePath = sample.ImagePath });
        var confidence = prediction.Score.Length > 0 ? prediction.Score.Max() : 0f;
        Console.WriteLine($"Örnek -> gerçek: {sample.Label}, " +
                          $"tahmin: {prediction.PredictedLabel} ({confidence:P1})");
    }
}
