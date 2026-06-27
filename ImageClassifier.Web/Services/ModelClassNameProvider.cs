using ImageClassifier.Web.Abstractions;
using ImageClassifier.Web.Configuration;
using ImageClassifier.Web.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Web.Services;

/// <summary>
/// model.zip içindeki "Score" sütununun slot adlarından sınıf isimlerini
/// (skor dizisinin sırasıyla) bir kez okur ve önbellekte tutar.
/// </summary>
public sealed class ModelClassNameProvider : IClassNameProvider
{
    public IReadOnlyList<string> ClassNames { get; } = LoadClassNames(ModelSettings.ModelPath);

    private static string[] LoadClassNames(string modelPath)
    {
        try
        {
            var mlContext = new MLContext();
            var model = mlContext.Model.Load(modelPath, out _);
            var engine = mlContext.Model.CreatePredictionEngine<ImageData, ImagePrediction>(model);

            VBuffer<ReadOnlyMemory<char>> slotNames = default;
            engine.OutputSchema["Score"].GetSlotNames(ref slotNames);
            return slotNames.DenseValues().Select(v => v.ToString()).ToArray();
        }
        catch
        {
            return Array.Empty<string>();
        }
    }
}
