using System.ComponentModel;
using System.Globalization;
using BusinessLogic;
using Shared;

namespace Presenter
{
    /// <summary>Exposes fleet data and user actions to the WPF view.</summary>
    public sealed class MainViewModel : ViewModel, IDisposable
    {
        private readonly IModel _model;
        private readonly IViewInteraction _viewInteraction;
        private Action _reloadCars;
        private CarDto _carDraft = new();
        private BrandDto _brandDraft = new();
        private CarDto? _selectedCar;
        private BrandDto? _selectedBrand;
        private BrandDto? _filterBrand;
        private string _plateQuery = string.Empty;
        private string _maxFuelConsumption = string.Empty;
        private string _statusMessage = "Загрузка данных…";
        private string _carImageStatus = "Фото не выбрано.";
        private bool _operationFailed;
        private bool _disposed;

        public MainViewModel(IModel model, IViewInteraction viewInteraction)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _viewInteraction = viewInteraction ?? throw new ArgumentNullException(nameof(viewInteraction));
            _reloadCars = _model.LoadAllCars;
            _carDraft.PropertyChanged += OnCarDraftPropertyChanged;

            Cars = new BindingList<CarDto>();
            Brands = new BindingList<BrandDto>();

            RefreshCommand = new RelayCommand(RefreshAll);
            ShowAllCarsCommand = new RelayCommand(() => RequestCars(_model.LoadAllCars));
            SearchByPlateCommand = new RelayCommand(SearchByPlate);
            FilterByBrandCommand = new RelayCommand(FilterByBrand);
            FilterByFuelCommand = new RelayCommand(FilterByFuel);
            ClearFiltersCommand = new RelayCommand(ClearFilters);
            NewCarCommand = new RelayCommand(() => { SelectedCar = null; CarDraft = new CarDto(); });
            AddCarCommand = new RelayCommand(AddCar);
            UpdateCarCommand = new RelayCommand(UpdateCar, () => SelectedCar != null);
            DeleteCarCommand = new RelayCommand(DeleteCar, () => SelectedCar != null);
            ChooseCarImageCommand = new RelayCommand(ChooseCarImage);
            ClearCarImageCommand = new RelayCommand(() => CarDraft.Image = null);
            NewBrandCommand = new RelayCommand(() => { SelectedBrand = null; BrandDraft = new BrandDto(); });
            AddBrandCommand = new RelayCommand(AddBrand);
            UpdateBrandCommand = new RelayCommand(UpdateBrand, () => SelectedBrand != null);
            DeleteBrandCommand = new RelayCommand(DeleteBrand, () => SelectedBrand != null);

            _model.CarsLoaded += OnCarsLoaded;
            _model.BrandsLoaded += OnBrandsLoaded;
            _model.CarsChanged += OnCarsChanged;
            _model.BrandsChanged += OnBrandsChanged;
            _model.OperationFailed += OnOperationFailed;
            RefreshAll();
        }

        public BindingList<CarDto> Cars { get; }
        public BindingList<BrandDto> Brands { get; }
        public RelayCommand RefreshCommand { get; }
        public RelayCommand ShowAllCarsCommand { get; }
        public RelayCommand SearchByPlateCommand { get; }
        public RelayCommand FilterByBrandCommand { get; }
        public RelayCommand FilterByFuelCommand { get; }
        public RelayCommand ClearFiltersCommand { get; }
        public RelayCommand NewCarCommand { get; }
        public RelayCommand AddCarCommand { get; }
        public RelayCommand UpdateCarCommand { get; }
        public RelayCommand DeleteCarCommand { get; }
        public RelayCommand ChooseCarImageCommand { get; }
        public RelayCommand ClearCarImageCommand { get; }
        public RelayCommand NewBrandCommand { get; }
        public RelayCommand AddBrandCommand { get; }
        public RelayCommand UpdateBrandCommand { get; }
        public RelayCommand DeleteBrandCommand { get; }

        public CarDto CarDraft
        {
            get => _carDraft;
            private set
            {
                if (ReferenceEquals(_carDraft, value)) return;
                _carDraft.PropertyChanged -= OnCarDraftPropertyChanged;
                if (!SetProperty(ref _carDraft, value)) return;
                _carDraft.PropertyChanged += OnCarDraftPropertyChanged;
                UpdateCarImageStatus();
            }
        }

        public BrandDto BrandDraft
        {
            get => _brandDraft;
            private set => SetProperty(ref _brandDraft, value);
        }

        public CarDto? SelectedCar
        {
            get => _selectedCar;
            set
            {
                if (!SetProperty(ref _selectedCar, value)) return;
                NotifyPropertyChanged(nameof(IsEditingCar));
                CarDraft = value == null ? new CarDto() : Copy(value);
                UpdateSelectionCommands();
            }
        }

        public bool IsEditingCar => SelectedCar != null;

        public BrandDto? SelectedBrand
        {
            get => _selectedBrand;
            set
            {
                if (!SetProperty(ref _selectedBrand, value)) return;
                BrandDraft = value == null ? new BrandDto() : Copy(value);
                UpdateSelectionCommands();
            }
        }

        public BrandDto? FilterBrand
        {
            get => _filterBrand;
            set => SetProperty(ref _filterBrand, value);
        }

        public string PlateQuery
        {
            get => _plateQuery;
            set => SetProperty(ref _plateQuery, value);
        }

        public string MaxFuelConsumption
        {
            get => _maxFuelConsumption;
            set => SetProperty(ref _maxFuelConsumption, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            private set => SetProperty(ref _statusMessage, value);
        }

        public string CarImageStatus
        {
            get => _carImageStatus;
            private set => SetProperty(ref _carImageStatus, value);
        }

        private void RefreshAll()
        {
            StatusMessage = "Запрашиваю данные…";
            _model.LoadAllBrands();
            RequestCars(_model.LoadAllCars);
        }

        private void SearchByPlate() =>
            RequestCars(() => _model.SearchCarsByLicensePlate(PlateQuery));

        private void FilterByBrand()
        {
            if (FilterBrand == null)
            {
                StatusMessage = "Выберите бренд для фильтрации.";
                return;
            }

            int brandId = FilterBrand.Id;
            RequestCars(() => _model.LoadCarsByBrand(brandId));
        }

        private void FilterByFuel()
        {
            if (!float.TryParse(MaxFuelConsumption.Replace(',', '.'), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out float maxFuel) || maxFuel < 0)
            {
                StatusMessage = "Введите неотрицательный расход топлива.";
                return;
            }

            RequestCars(() => _model.LoadCarsByMaxFuelConsumption(maxFuel));
        }

        private void ClearFilters()
        {
            PlateQuery = string.Empty;
            MaxFuelConsumption = string.Empty;
            FilterBrand = null;
            RequestCars(_model.LoadAllCars);
        }

        private void RequestCars(Action request)
        {
            _reloadCars = request;
            StatusMessage = "Запрашиваю автомобили…";
            request();
        }

        private void AddCar()
        {
            if (string.IsNullOrWhiteSpace(CarDraft.LicensePlate) || string.IsNullOrWhiteSpace(CarDraft.ModelName))
            {
                StatusMessage = "Укажите госномер и модель автомобиля.";
                return;
            }
            if (CarDraft.BrandId <= 0)
            {
                StatusMessage = "Выберите бренд автомобиля.";
                return;
            }

            ExecuteMutation(() => _model.AddCar(Copy(CarDraft)), "Автомобиль добавлен.");
        }

        private void UpdateCar()
        {
            if (SelectedCar == null) return;
            if (string.IsNullOrWhiteSpace(CarDraft.ModelName) || CarDraft.BrandId <= 0)
            {
                StatusMessage = "Укажите модель и бренд автомобиля.";
                return;
            }

            CarDraft.LicensePlate = SelectedCar.LicensePlate;
            ExecuteMutation(() => _model.UpdateCar(Copy(CarDraft)), "Изменения автомобиля сохранены.");
        }

        private void DeleteCar()
        {
            if (SelectedCar != null && _viewInteraction.ConfirmDelete($"автомобиль {SelectedCar.LicensePlate}"))
                ExecuteMutation(() => _model.DeleteCar(SelectedCar.LicensePlate), "Автомобиль удалён.");
        }

        private void ChooseCarImage()
        {
            try
            {
                byte[]? image = _viewInteraction.PickCarImage();
                if (image != null) CarDraft.Image = image;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Не удалось загрузить фото: {ex.Message}";
            }
        }

        private void AddBrand()
        {
            if (string.IsNullOrWhiteSpace(BrandDraft.Name))
            {
                StatusMessage = "Введите название бренда.";
                return;
            }

            ExecuteMutation(() => _model.AddBrand(Copy(BrandDraft)), "Бренд добавлен.");
        }

        private void UpdateBrand()
        {
            if (SelectedBrand == null) return;
            if (string.IsNullOrWhiteSpace(BrandDraft.Name))
            {
                StatusMessage = "Введите название бренда.";
                return;
            }

            BrandDraft.Id = SelectedBrand.Id;
            ExecuteMutation(() => _model.UpdateBrand(Copy(BrandDraft)), "Изменения бренда сохранены.");
        }

        private void DeleteBrand()
        {
            if (SelectedBrand != null && _viewInteraction.ConfirmDelete($"бренд {SelectedBrand.Name}"))
                ExecuteMutation(() => _model.DeleteBrand(SelectedBrand.Id), "Бренд удалён.");
        }

        private void ExecuteMutation(Action action, string successMessage)
        {
            _operationFailed = false;
            try
            {
                action();
                if (!_operationFailed) StatusMessage = successMessage;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Операция не выполнена: {ex.InnerException?.Message ?? ex.Message}";
            }
        }

        private void OnCarsLoaded(object? sender, CarsLoadedEventArgs e)
        {
            Replace(Cars, e.Cars);
            SelectedCar = null;
            CarDraft = new CarDto();
            StatusMessage = $"Найдено автомобилей: {Cars.Count}.";
        }

        private void OnBrandsLoaded(object? sender, BrandsLoadedEventArgs e)
        {
            int? filterId = FilterBrand?.Id;
            Replace(Brands, e.Brands);
            FilterBrand = filterId.HasValue
                ? Brands.FirstOrDefault(brand => brand.Id == filterId.Value)
                : null;
            SelectedBrand = null;
            BrandDraft = new BrandDto();
            StatusMessage = $"Загружено брендов: {Brands.Count}.";
        }

        private void OnCarsChanged(object? sender, EventArgs e) => _reloadCars();

        private void OnBrandsChanged(object? sender, EventArgs e)
        {
            _model.LoadAllBrands();
            _reloadCars();
        }

        private void OnOperationFailed(object? sender, OperationFailedEventArgs e)
        {
            _operationFailed = true;
            StatusMessage = e.Message;
        }

        private void OnCarDraftPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(CarDto.Image)) UpdateCarImageStatus();
        }

        private void UpdateCarImageStatus() =>
            CarImageStatus = CarDraft.Image is { Length: > 0 } ? "Фото прикреплено." : "Фото не выбрано.";

        private void UpdateSelectionCommands()
        {
            UpdateCarCommand.NotifyCanExecuteChanged();
            DeleteCarCommand.NotifyCanExecuteChanged();
            UpdateBrandCommand.NotifyCanExecuteChanged();
            DeleteBrandCommand.NotifyCanExecuteChanged();
        }

        private static void Replace<T>(BindingList<T> target, IEnumerable<T> items)
        {
            target.RaiseListChangedEvents = false;
            try
            {
                target.Clear();
                foreach (T item in items) target.Add(item);
            }
            finally
            {
                target.RaiseListChangedEvents = true;
                target.ResetBindings();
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

        private static BrandDto Copy(BrandDto value) => new()
        {
            Id = value.Id,
            Name = value.Name,
            Country = value.Country
        };

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _carDraft.PropertyChanged -= OnCarDraftPropertyChanged;
            _model.CarsLoaded -= OnCarsLoaded;
            _model.BrandsLoaded -= OnBrandsLoaded;
            _model.CarsChanged -= OnCarsChanged;
            _model.BrandsChanged -= OnBrandsChanged;
            _model.OperationFailed -= OnOperationFailed;
        }
    }
}
