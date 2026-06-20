# Image Classifier (ML.NET)

An end-to-end image classification project built with **ML.NET** and **ASP.NET Core**.
A console app trains a transfer-learning model (ResNet v2 101) on a folder-structured
image dataset, and a minimal web app serves the trained model behind a drag-and-drop UI
that returns the predicted class and a confidence score.

## Features

- Transfer learning with a pre-trained ResNet backbone — strong accuracy from a small dataset
- Clean, SOLID-oriented training pipeline (each step is its own class behind an interface)
- Minimal ASP.NET Core API that loads the model through a thread-safe `PredictionEnginePool`
- Drag-and-drop web interface with a live confidence bar

## Tech stack

C# / .NET 8 · ML.NET (`Microsoft.ML`, `Microsoft.ML.Vision`) · TensorFlow backend
(`SciSharp.TensorFlow.Redist`) · ASP.NET Core minimal API · vanilla HTML/CSS/JS

## Project structure

```
ImageClassifier.Train/        # Training console app (produces model.zip)
├── Models/                    # Data POCOs (ImageData, ImagePrediction, ...)
├── Configuration/            # TrainingOptions (all settings in one place)
├── Abstractions/             # Interfaces (loader, trainer, evaluator, storage, predictor)
├── Data/                     # Folder loader + dataset split
├── Training/                 # Trainer + evaluator
├── Persistence/              # Model save/load
├── Prediction/               # Single-image prediction
├── Workflow/                 # Orchestrates the steps
└── Program.cs                # Composition root (wires dependencies)

ImageClassifier.Web/          # Web app that serves the model
├── wwwroot/index.html        # Drag-and-drop UI
└── Program.cs                # Minimal API: POST /predict
```

## How it works

1. The console app reads images from `assets/images/<class>/`, where each subfolder is a class.
2. It applies transfer learning on a ResNet backbone and saves the result as `model.zip`.
3. The web app loads `model.zip` and exposes `POST /predict`; the UI uploads an image and
   shows the predicted class with a confidence percentage.

## Getting started

### Prerequisites
- .NET 8 SDK (or Visual Studio 2022)

### 1. Get a dataset
Each class is a subfolder under `assets/images/`. For a quick demo, the TensorFlow
flowers dataset works out of the box. From inside `ImageClassifier.Train`:

```powershell
curl.exe -L "https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz" -o flowers.tgz
tar -xzf flowers.tgz
$classes = "daisy","roses","sunflowers"
foreach ($c in $classes) {
    New-Item -ItemType Directory -Force "assets\images\$c" | Out-Null
    Get-ChildItem "flower_photos\$c\*.jpg" | Select-Object -First 60 | Copy-Item -Destination "assets\images\$c"
}
Remove-Item flowers.tgz; Remove-Item flower_photos -Recurse -Force
```

### 2. Train the model
```bash
cd ImageClassifier.Train
dotnet run -c Release
```
This produces `model.zip` and prints accuracy metrics.

### 3. Run the web app
Copy `model.zip` into the `ImageClassifier.Web` folder, then:
```bash
cd ImageClassifier.Web
dotnet run
```
Open the printed URL (e.g. `https://localhost:7207`) and drop an image to classify.

## Notes

This is a **closed-set** classifier: it always assigns an input to one of the trained
classes and cannot say "none of these." Unrelated images will still get a label.
Possible improvements: a confidence threshold, an explicit "other" class, or top-3 output.

## Demo

<!-- Add a screenshot or GIF of the web UI here -->