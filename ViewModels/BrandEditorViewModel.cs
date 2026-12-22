using BusinessLogic;
using Shared;

namespace ViewModels;

public sealed class BrandEditorViewModel : ViewModel
{
    private readonly IModel _model;
    private string _errorMessage = string.Empty;

    public BrandEditorViewModel(IModel model, BrandDto? brand)
    {
        _model = model;
        IsEditing = brand != null;
        Brand = brand == null ? new BrandDto() : new BrandDto { Id = brand.Id, Name = brand.Name, Country = brand.Country };
        SaveCommand = new RelayCommand(Save);
    }

    public BrandDto Brand { get; }
    public bool IsEditing { get; }
    public string WindowTitle => IsEditing ? "Изменение бренда" : "Добавление бренда";
    public string ErrorMessage { get => _errorMessage; private set => SetProperty(ref _errorMessage, value); }
    public RelayCommand SaveCommand { get; }
    public event EventHandler? CloseRequested;

    private void Save()
    {
        ErrorMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(Brand.Name))
        {
            ErrorMessage = "Введите название бренда.";
            return;
        }

        EventHandler<OperationFailedEventArgs> failed = (_, args) => ErrorMessage = args.Message;
        _model.OperationFailed += failed;
        try
        {
            if (IsEditing) _model.UpdateBrand(new BrandDto { Id = Brand.Id, Name = Brand.Name, Country = Brand.Country });
            else _model.AddBrand(new BrandDto { Name = Brand.Name, Country = Brand.Country });
        }
        finally
        {
            _model.OperationFailed -= failed;
        }

        if (string.IsNullOrEmpty(ErrorMessage)) CloseRequested?.Invoke(this, EventArgs.Empty);
    }
}
