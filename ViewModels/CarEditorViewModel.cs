using System.ComponentModel;
using BusinessLogic;
using Shared;

namespace ViewModels;

public sealed class CarEditorViewModel : ViewModel
{
    private readonly IModel _model;
    private readonly IViewInteraction _viewInteraction;
    private string _errorMessage = string.Empty;

    public CarEditorViewModel(IModel model, IViewInteraction viewInteraction, IEnumerable<BrandDto> brands, CarDto? car)
    {
        _model = model;
        _viewInteraction = viewInteraction;
        IsEditing = car != null;
        Car = car == null ? new CarDto() : Copy(car);
        Brands = brands.ToArray();
        SaveCommand = new RelayCommand(Save);
        ChooseImageCommand = new RelayCommand(ChooseImage);
        ClearImageCommand = new RelayCommand(() => Car.Image = null);
    }

    public CarDto Car { get; }
    public IReadOnlyList<BrandDto> Brands { get; }
    public bool IsEditing { get; }
    public string WindowTitle => IsEditing ? "Изменение автомобиля" : "Добавление автомобиля";
    public string ErrorMessage { get => _errorMessage; private set => SetProperty(ref _errorMessage, value); }
    public RelayCommand SaveCommand { get; }
    public RelayCommand ChooseImageCommand { get; }
    public RelayCommand ClearImageCommand { get; }
    public event EventHandler? CloseRequested;

    private void Save()
    {
        ErrorMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(Car.LicensePlate) || string.IsNullOrWhiteSpace(Car.ModelName) || Car.BrandId <= 0)
        {
            ErrorMessage = "Укажите госномер, модель и бренд автомобиля.";
            return;
        }

        if (Car.ProductionYear < 1886 || Car.HorsePower < 0 || Car.FuelTankVolume < 0 || Car.FuelConsumption < 0)
        {
            ErrorMessage = "Проверьте год выпуска и числовые характеристики автомобиля.";
            return;
        }

        EventHandler<OperationFailedEventArgs> failed = (_, args) => ErrorMessage = args.Message;
        _model.OperationFailed += failed;
        try
        {
            if (IsEditing) _model.UpdateCar(Copy(Car));
            else _model.AddCar(Copy(Car));
        }
        finally
        {
            _model.OperationFailed -= failed;
        }

        if (string.IsNullOrEmpty(ErrorMessage)) CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    private void ChooseImage()
    {
        try
        {
            byte[]? image = _viewInteraction.PickCarImage();
            if (image != null) Car.Image = image;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Не удалось загрузить фото: {ex.Message}";
        }
    }

    private static CarDto Copy(CarDto value) => new()
    {
        LicensePlate = value.LicensePlate,
        BrandId = value.BrandId,
        BrandName = value.BrandName,
        ModelName = value.ModelName,
        ProductionYear = value.ProductionYear,
        HorsePower = value.HorsePower,
        FuelTankVolume = value.FuelTankVolume,
        FuelConsumption = value.FuelConsumption,
        Color = value.Color,
        Image = value.Image
    };
}
