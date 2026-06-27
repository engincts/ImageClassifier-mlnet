namespace ImageClassifier.Web.Exceptions;

/// <summary>
/// Geçersiz girdi (dosya yok, çok büyük, yanlış format, bozuk görsel) için fırlatılır.
/// Middleware bunu 400 Bad Request'e çevirir.
/// </summary>
public sealed class ImageValidationException(string message) : Exception(message);
