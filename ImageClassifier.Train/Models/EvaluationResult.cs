namespace ImageClassifier.Train.Models;

/// <summary>Modelin değerlendirme metrikleri.</summary>
public sealed record EvaluationResult(double MacroAccuracy, double MicroAccuracy, double LogLoss);
