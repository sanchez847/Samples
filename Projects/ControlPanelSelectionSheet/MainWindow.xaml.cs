using System;
using System.Windows;
using Microsoft.Win32;

namespace ControlPanelSelectionSheet;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel = new();
    private readonly PdfExportService _pdfExportService = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;
    }

    private void ExportPdfClick(object sender, RoutedEventArgs e)
    {
        if (!_viewModel.CanExport)
        {
            return;
        }

        var dialog = new SaveFileDialog
        {
            Title = "Export selection sheet",
            Filter = "PDF files (*.pdf)|*.pdf",
            FileName = $"ControlPanelSelectionSheet-{DateTime.UtcNow:yyyyMMdd-HHmm}.pdf",
            AddExtension = true,
            DefaultExt = ".pdf"
        };

        var result = dialog.ShowDialog(this);
        if (result != true || string.IsNullOrWhiteSpace(dialog.FileName))
        {
            return;
        }

        try
        {
            var model = _viewModel.BuildSelectionSheetModel();
            _pdfExportService.Export(dialog.FileName, model);
            MessageBox.Show(this, "The PDF was created successfully.", "Export complete", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Unable to export PDF: {ex.Message}", "Export failed", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
