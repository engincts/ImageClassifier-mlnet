using ImageClassifier.Web.Exceptions;

namespace ImageClassifier.Web.Middleware;

/// <summary>
/// Tüm isteklerdeki hataları yakalar ve düzgün JSON döner.
/// Doğrulama hataları -> 400, beklenmeyen hatalar -> 500 (500 patlamaz).
/// </summary>
public sealed class ErrorHandlingMiddleware(
    RequestDelegate next,
    ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ImageValidationException ex)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Beklenmeyen hata");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new { error = "Sunucuda beklenmeyen bir hata oluştu." });
        }
    }
}
