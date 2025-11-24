# ControlPanelSelectionSheet

Material Design–styled WPF utility that captures customer/order metadata and writes it into the five red call-out boxes shown on the provided selection-sheet mockup.

## Requirements

- Windows with .NET SDK 8.0 or later
- Visual Studio 2022 (or `dotnet` CLI) with WPF tooling
- QuestPDF (installed via NuGet automatically on restore; uses the free community license)

## Getting Started

```bash
cd Projects/ControlPanelSelectionSheet
dotnet restore
dotnet build
dotnet run
```

> `dotnet run` launches the WPF window; if you prefer Visual Studio, open `ControlPanelSelectionSheet.csproj` and press **F5**.

## Using the App

1. Enter the customer, S.O. number, model, preparer, and date in the Material text fields on the left.
2. Select **Write to sheet** if you want to preview how the information will appear on the document.
3. Hit **Export PDF** to pick a destination; the app renders a fresh PDF matching the control-panel selection sheet layout and writes the five red call-out boxes.
4. **Clear** removes both the entry fields and the preview boxes so you can start a new sheet.

The right-hand preview mirrors the document layout, including the red borders around each of the required boxes, so it is easy to confirm the data that will be transferred before creating the PDF.
