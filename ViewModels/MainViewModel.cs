using System.ComponentModel;
using System.Globalization;
using BusinessLogic;
using Shared;

namespace ViewModels
{
    /// <summary>Предоставляет данные автопарка и пользовательские команды для WPF-представления.</summary>
    public sealed class MainViewModel : ViewModel, IDisposable
    {
        private readonly IModel _model;
        private readonly IViewInteraction _viewInteraction;
        private readonly IViewModelNavigation _navigation;
        private Action _reloadCars;
        private CarDto? _selectedCar;
        private BrandDto? _selectedBrand;
        private BrandDto? _filterBrand;
        private string _plateQuery = string.Empty;
        private string _maxFuelConsumption = string.Empty;
        private string _statusMessage = "Загрузка данных…";
        private bool _operationFailed;
        private bool _disposed;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="model"></param>
        /// <param name="viewInteraction"></param>
        /// <param name="navigation"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public MainViewModel(IModel model, IViewInteraction viewInteraction, IViewModelNavigation navigation)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _viewInteraction = viewInteraction ?? throw new ArgumentNullException(nameof(viewInteraction));
            _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
            _reloadCars = _model.LoadAllCars;

            Cars = new BindingList<CarDto>();
            Brands = new BindingList<BrandDto>();

            //Команды для обработки логики
            RefreshCommand = new RelayCommand(RefreshAll);
            ShowAllCarsCommand = new RelayCommand(() => RequestCars(_model.LoadAllCars));
            SearchByPlateCommand = new RelayCommand(SearchByPlate);
            FilterByBrandCommand = new RelayCommand(FilterByBrand);
            FilterByFuelCommand = new RelayCommand(FilterByFuel);
            ClearFiltersCommand = new RelayCommand(ClearFilters);
            DeleteCarCommand = new RelayCommand(DeleteCar, () => SelectedCar != null);
            DeleteBrandCommand = new RelayCommand(DeleteBrand, () => SelectedBrand != null);
            OpenNewCarWindowCommand = new RelayCommand(() => _navigation.OpenCarEditor(null));
            OpenEditCarWindowCommand = new RelayCommand(() => _navigation.OpenCarEditor(SelectedCar), () => SelectedCar != null);
            OpenNewBrandWindowCommand = new RelayCommand(() => _navigation.OpenBrandEditor(null));
            OpenEditBrandWindowCommand = new RelayCommand(() => _navigation.OpenBrandEditor(SelectedBrand), () => SelectedBrand != null);

            //Подписка на события модели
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
        public RelayCommand DeleteCarCommand { get; }
        public RelayCommand DeleteBrandCommand { get; }
        public RelayCommand OpenNewCarWindowCommand { get; }
        public RelayCommand OpenEditCarWindowCommand { get; }
        public RelayCommand OpenNewBrandWindowCommand { get; }
        public RelayCommand OpenEditBrandWindowCommand { get; }

        public CarDto? SelectedCar
        {
            get => _selectedCar;
            set
            {
                if (!SetProperty(ref _selectedCar, value)) return;
                UpdateSelectionCommands();
            }
        }

        public BrandDto? SelectedBrand
        {
            get => _selectedBrand;
            set
            {
                if (!SetProperty(ref _selectedBrand, value)) return;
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

        private void DeleteCar()
        {
            if (SelectedCar != null && _viewInteraction.ConfirmDelete($"автомобиль {SelectedCar.LicensePlate}"))
                ExecuteMutation(() => _model.DeleteCar(SelectedCar.LicensePlate), "Автомобиль удалён.");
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

        private void UpdateSelectionCommands()
        {
            DeleteCarCommand.NotifyCanExecuteChanged();
            DeleteBrandCommand.NotifyCanExecuteChanged();
            OpenEditCarWindowCommand.NotifyCanExecuteChanged();
            OpenEditBrandWindowCommand.NotifyCanExecuteChanged();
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

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _model.CarsLoaded -= OnCarsLoaded;
            _model.BrandsLoaded -= OnBrandsLoaded;
            _model.CarsChanged -= OnCarsChanged;
            _model.BrandsChanged -= OnBrandsChanged;
            _model.OperationFailed -= OnOperationFailed;
        }
    }
}
