using Microsoft.ML;

namespace ImageClassifier.Train.Abstractions;

/// <summary>Verilen veriyle bir model eğitir.</summary>
public interface IModelTrainer
{
    ITransformer Train(IDataView trainSet, IDataView validationSet);
}
