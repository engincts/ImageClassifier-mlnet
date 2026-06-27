# Invoice Brand Classifier (ML.NET)

An end-to-end image classification project built with **ML.NET** and **ASP.NET Core**.
A console app trains a transfer-learning model (ResNet v2 101) to recognize which
**brand / provider** an invoice belongs to from its visual layout, and a minimal web app
serves the trained model behind a drag-and-drop UI that returns the predicted brand and a
confidence score.

> Each invoice provider (DKV, BP, Shell, AS24, Edenred, ...) uses a distinct template —
> different logo, layout and styling — which makes them well-suited to image-based
> classification.

## Results

Trained on 5 brands (~375 images, 80/20 train-test split):

- **Micro accuracy: 92.5%**
- **Macro accuracy: 87.4%**
- Log-loss: 0.25

## Features

- Transfer learning on a pre-trained ResNet backbone — strong accuracy from a small dataset
- Clean, SOLID-oriented training pipeline (each step is its own class behind an interface)
- Minimal ASP.NET Core API serving the model via a thread-safe `PredictionEnginePool`
- Drag-and-drop web interface with a live confidence bar
- A helper script (`sort_invoices.py`) that auto-labels raw invoice scans into brand folders
  using OCR + keyword matching

## Tech stack

C# / .NET 8 · ML.NET (`Microsoft.ML`, `Microsoft.ML.Vision`) · TensorFlow backend
(`SciSharp.TensorFlow.Redist`) · ASP.NET Core minimal API · vanilla HTML/CSS/JS ·
Python + Tesseract (dataset labeling helper)

## Project structure

```
ImageClassifier.Train/        # Training console app (produces model.zip)
├── Models/                   # Data POCOs (ImageData, ImagePrediction, ...)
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

MIMARI.md                     # Detailed technical documentation (Turkish)
sort_invoices.py              # OCR-based auto-labeling helper
```

For a full explanation of how the system works (algorithm, model, data flow, SOLID design,
metrics), see **[MIMARI.md](MIMARI.md)**.

## Getting started

### Prerequisites
- .NET 8 SDK (or Visual Studio 2022)

### 1. Prepare the dataset
Place images under `assets/images/<brand>/`, one subfolder per brand:
```
assets/images/dkv/...
assets/images/bp/...
assets/images/shell/...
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
Open the printed URL and drop an invoice image to classify.

## Notes

This is a **closed-set** classifier: it always assigns an input to one of the trained
brands and cannot say "none of these." Possible improvements: a confidence threshold,
an explicit "other" class, top-3 output, or switching to an OCR + text approach for
brands whose templates look alike.

## Demo

<!-- Add a screenshot or GIF of the web UI here -->