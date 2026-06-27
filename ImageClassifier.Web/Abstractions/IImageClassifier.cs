using ImageClassifier.Web.Models;

namespace ImageClassifier.Web.Abstractions;

/// <summary>
/// Yüklenen bir görseli sınıflandırır. Geçersiz girdide
/// <see cref="Exceptions.ImageValidationException"/> fırlatır.
/// </summary>
public interface IImageClassifier
{
    Task<PredictionResult> ClassifyAsync(IFormFile? file);
}
