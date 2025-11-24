using System;
using System.IO;
using QuestPDF.Infrastructure;

namespace ControlPanelSelectionSheet;

public class PdfExportService
{
    public void Export(string destinationPath, SelectionSheetModel model)
    {
        if (string.IsNullOrWhiteSpace(destinationPath))
        {
            throw new ArgumentException("Destination path must be provided.", nameof(destinationPath));
        }

        var directory = Path.GetDirectoryName(destinationPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        QuestPDF.Settings.License = LicenseType.Community;

        var document = new SelectionSheetDocument(model);
        document.GeneratePdf(destinationPath);
    }
}
