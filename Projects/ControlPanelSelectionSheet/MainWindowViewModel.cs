using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ControlPanelSelectionSheet;

public class MainWindowViewModel : INotifyPropertyChanged
{
    private string _inputCustomer = string.Empty;
    private string _inputSalesOrder = string.Empty;
    private string _inputModel = string.Empty;
    private string _inputPreparedBy = string.Empty;
    private string _inputDate = string.Empty;

    private string _sheetCustomer = string.Empty;
    private string _sheetSalesOrder = string.Empty;
    private string _sheetModel = string.Empty;
    private string _sheetPreparedBy = string.Empty;
    private string _sheetDate = string.Empty;

    public RelayCommand WriteToSheetCommand { get; }
    public RelayCommand ClearCommand { get; }

    public MainWindowViewModel()
    {
        WriteToSheetCommand = new RelayCommand(_ => WriteToSheet(), _ => HasAnyInput);
        ClearCommand = new RelayCommand(_ => ClearAll(), _ => HasAnyInput || HasSheetValues);
    }

    public string InputCustomer
    {
        get => _inputCustomer;
        set => SetField(ref _inputCustomer, value, true);
    }

    public string InputSalesOrder
    {
        get => _inputSalesOrder;
        set => SetField(ref _inputSalesOrder, value, true);
    }

    public string InputModel
    {
        get => _inputModel;
        set => SetField(ref _inputModel, value, true);
    }

    public string InputPreparedBy
    {
        get => _inputPreparedBy;
        set => SetField(ref _inputPreparedBy, value, true);
    }

    public string InputDate
    {
        get => _inputDate;
        set => SetField(ref _inputDate, value, true);
    }

    public string SheetCustomer
    {
        get => _sheetCustomer;
        private set => SetField(ref _sheetCustomer, value);
    }

    public string SheetSalesOrder
    {
        get => _sheetSalesOrder;
        private set => SetField(ref _sheetSalesOrder, value);
    }

    public string SheetModel
    {
        get => _sheetModel;
        private set => SetField(ref _sheetModel, value);
    }

    public string SheetPreparedBy
    {
        get => _sheetPreparedBy;
        private set => SetField(ref _sheetPreparedBy, value);
    }

    public string SheetDate
    {
        get => _sheetDate;
        private set => SetField(ref _sheetDate, value);
    }

    public bool CanExport => HasAnyInput || HasSheetValues;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void WriteToSheet()
    {
        SheetCustomer = Normalize(InputCustomer);
        SheetSalesOrder = Normalize(InputSalesOrder);
        SheetModel = Normalize(InputModel);
        SheetPreparedBy = Normalize(InputPreparedBy);
        SheetDate = Normalize(InputDate);
        UpdateUiState();
    }

    private void ClearAll()
    {
        InputCustomer = string.Empty;
        InputSalesOrder = string.Empty;
        InputModel = string.Empty;
        InputPreparedBy = string.Empty;
        InputDate = string.Empty;

        SheetCustomer = string.Empty;
        SheetSalesOrder = string.Empty;
        SheetModel = string.Empty;
        SheetPreparedBy = string.Empty;
        SheetDate = string.Empty;
        UpdateUiState();
    }

    public SelectionSheetModel BuildSelectionSheetModel()
    {
        return new SelectionSheetModel
        {
            Customer = Normalize(PreferSheetValue(SheetCustomer, InputCustomer)),
            SalesOrder = Normalize(PreferSheetValue(SheetSalesOrder, InputSalesOrder)),
            Model = Normalize(PreferSheetValue(SheetModel, InputModel)),
            PreparedBy = Normalize(PreferSheetValue(SheetPreparedBy, InputPreparedBy)),
            Date = Normalize(PreferSheetValue(SheetDate, InputDate))
        };
    }

    private bool HasAnyInput =>
        !(string.IsNullOrWhiteSpace(InputCustomer) &&
          string.IsNullOrWhiteSpace(InputSalesOrder) &&
          string.IsNullOrWhiteSpace(InputModel) &&
          string.IsNullOrWhiteSpace(InputPreparedBy) &&
          string.IsNullOrWhiteSpace(InputDate));

    private bool HasSheetValues =>
        !(string.IsNullOrWhiteSpace(SheetCustomer) &&
          string.IsNullOrWhiteSpace(SheetSalesOrder) &&
          string.IsNullOrWhiteSpace(SheetModel) &&
          string.IsNullOrWhiteSpace(SheetPreparedBy) &&
          string.IsNullOrWhiteSpace(SheetDate));

    private void SetField<T>(ref T field, T value, bool triggerStateUpdate = false, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value))
        {
            return;
        }

        field = value;
        OnPropertyChanged(propertyName);

        if (triggerStateUpdate)
        {
            UpdateUiState();
        }
    }

    private void UpdateUiState()
    {
        WriteToSheetCommand.NotifyCanExecuteChanged();
        ClearCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(CanExport));
    }

    private static string Normalize(string value) => value?.Trim() ?? string.Empty;

    private static string PreferSheetValue(string sheetValue, string inputValue) =>
        string.IsNullOrWhiteSpace(sheetValue) ? inputValue : sheetValue;

    private void OnPropertyChanged(string? propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
