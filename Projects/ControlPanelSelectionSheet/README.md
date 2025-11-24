# ControlPanelSelectionSheet

Material Design–styled WPF utility that captures customer/order metadata and writes it into the five red call-out boxes shown on the provided selection-sheet mockup.

## Requirements

- Windows with .NET SDK 8.0 or later
- Visual Studio 2022 (or `dotnet` CLI) with WPF tooling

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
2. Select **Write to sheet**. The structured preview on the right updates the five bordered boxes to match the image you supplied.
3. **Clear** removes both the entry fields and the preview boxes so you can start a new sheet.

The right-hand preview mirrors the document layout, including the red borders around each of the required boxes, so it is easy to confirm the data that will be transferred to the actual control-panel selection sheet.
