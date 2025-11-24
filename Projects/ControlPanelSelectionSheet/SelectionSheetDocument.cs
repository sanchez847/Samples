using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ControlPanelSelectionSheet;

public class SelectionSheetDocument : IDocument
{
    private readonly SelectionSheetModel _model;

    public SelectionSheetDocument(SelectionSheetModel model)
    {
        _model = model;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public DocumentSettings GetSettings() => DocumentSettings.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Margin(40);
            page.Size(PageSizes.Letter.Landscape());
            page.DefaultTextStyle(x => x.FontSize(12).FontFamily(Fonts.Roboto));
            page.Content()
                .Column(col =>
                {
                    col.Spacing(16);

                    col.Item().AlignCenter().Text("9\" W X 34\" H CONTROL PANEL SELECTION SHEET")
                        .FontSize(18)
                        .SemiBold();

                    col.Item().Row(row =>
                    {
                        row.Spacing(12);
                        row.RelativeItem(2).Component(CreateLabeledCell("Customer:", _model.Customer));
                        row.RelativeItem(1.2f).Component(CreateLabeledCell("S.O.#:", _model.SalesOrder));
                    });

                    col.Item().Row(row =>
                    {
                        row.Spacing(12);
                        row.RelativeItem(2).Component(CreateLabeledCell("Model:", _model.Model));
                        row.RelativeItem(1).Component(CreateLabeledCell("By:", _model.PreparedBy));
                        row.RelativeItem(1).Component(CreateLabeledCell("Date:", _model.Date));
                    });

                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text("Checked By: ____________________     Date: _____________");
                    });

                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text("Logged By: _____________________     Date: _____________");
                    });
                });
        });
    }

    private static IComponent CreateLabeledCell(string label, string value) =>
        new LabeledCell(label, value);

    private class LabeledCell : IComponent
    {
        private readonly string _label;
        private readonly string _value;

        public LabeledCell(string label, string value)
        {
            _label = label;
            _value = value;
        }

        public void Compose(IContainer container)
        {
            container.Column(col =>
            {
                col.Spacing(4);
                col.Item().Text(_label).SemiBold();
                col.Item().Border(1.5f)
                    .BorderColor(Colors.Red.Medium)
                    .Background(Colors.Blue.Lighten5)
                    .PaddingVertical(6)
                    .PaddingHorizontal(8)
                    .Text(_value)
                    .FontSize(14);
            });
        }
    }
}
