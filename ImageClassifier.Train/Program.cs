using ImageClassifier.Train.Abstractions;
using ImageClassifier.Train.Configuration;
using ImageClassifier.Train.Data;
using ImageClassifier.Train.Persistence;
using ImageClassifier.Train.Prediction;
using ImageClassifier.Train.Training;
using ImageClassifier.Train.Workflow;
using Microsoft.ML;

// --- Composition Root: somut sınıfları burada bir araya getiriyoruz ---
var mlContext = new MLContext(seed: 1);
var options = new TrainingOptions();

IImageDataLoader loader        = new FolderImageDataLoader();
IDatasetFactory datasetFactory = new MlDatasetFactory(mlContext, options);
IModelTrainer trainer          = new ImageClassificationModelTrainer(mlContext, options);
IModelEvaluator evaluator      = new MulticlassModelEvaluator(mlContext);
IModelStorage storage          = new ZipModelStorage(mlContext);
IImagePredictor predictor      = new ImagePredictor(mlContext);

var workflow = new TrainingWorkflow(
    loader, datasetFactory, trainer, evaluator, storage, predictor, options);

workflow.Run();
