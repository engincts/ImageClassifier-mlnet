using ImageClassifier.Train.Abstractions;
using Microsoft.ML;

namespace ImageClassifier.Train.Persistence;

/// <summary>Modeli .zip dosyası olarak diske kaydeder.</summary>
public sealed class ZipModelStorage(MLContext mlContext) : IModelStorage
{
    public void Save(ITransformer model, DataViewSchema schema, string path)
    {
        mlContext.Model.Save(model, schema, path);
        Console.WriteLine($"Model kaydedildi: {path}");
    }
}
