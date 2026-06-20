using Microsoft.ML;

namespace ImageClassifier.Train.Abstractions;

/// <summary>Modeli kalıcı olarak saklar/yükler.</summary>
public interface IModelStorage
{
    void Save(ITransformer model, DataViewSchema schema, string path);
}
