using ImageClassifier.Web.Abstractions;
using ImageClassifier.Web.Configuration;
using ImageClassifier.Web.Endpoints;
using ImageClassifier.Web.Middleware;
using ImageClassifier.Web.Models;
using ImageClassifier.Web.Services;
using Microsoft.Extensions.ML;

var builder = WebApplication.CreateBuilder(args);

// Modeli thread-safe havuz üzerinden yükle
builder.Services.AddPredictionEnginePool<ImageData, ImagePrediction>()
    .FromFile(modelName: ModelSettings.ModelName,
              filePath: ModelSettings.ModelPath,
              watchForChanges: true);

// Servisleri bağımlılık enjeksiyonuna kaydet
builder.Services.AddSingleton<IClassNameProvider, ModelClassNameProvider>();
builder.Services.AddSingleton<IImageClassifier, MlImageClassifier>();

var app = builder.Build();

// Tüm hataları tek yerden yöneten middleware (en başta)
app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseDefaultFiles();   // wwwroot/index.html
app.UseStaticFiles();

app.MapPredictionEndpoints();
app.MapHealthEndpoints();

app.Run();
