using BusinessLogic;
using Shared;

namespace Presenter
{
    /// <summary>
    /// Presenter главной View. Знает только абстракции: <see cref="IMainView"/> (Shared) и <see cref="IModel"/>.
    /// Связывает слои событиями:
    /// <list type="bullet">
    /// <item>View → Presenter → Model: событие View превращается в вызов метода Model;</item>
    /// <item>Model → Presenter → View: данные приходят в аргументах событий Model
    /// (<see cref="IModel.CarsLoaded"/>, <see cref="IModel.BrandsLoaded"/>) и сразу передаются в методы View.</item>
    /// </list>
    /// </summary>
    public class MainPresenter : IDisposable
    {
        private readonly IMainView _view;
        private readonly IModel _model;

        /// <summary>
        /// Последний запрос автомобилей (все / по бренду / по расходу / по номеру).
        /// После изменения данных Presenter повторяет именно его, а не сбрасывает фильтр пользователя
        /// </summary>
        private Action _reloadCars;

        private bool _disposed;

        /// <summary>
        /// Связывает View и Model событиями
        /// </summary>
        /// <param name="view">Представление (любая реализация: WinForms, консоль)</param>
        /// <param name="model">Модель (фасад над бизнес-логикой)</param>
        public MainPresenter(IMainView view, IModel model)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _reloadCars = _model.LoadAllCars;

            SubscribeToView();
            SubscribeToModel();
        }

        #region Подписки

        private void SubscribeToView()
        {
            _view.ViewLoaded += OnViewLoaded;
            _view.ShowAllCarsRequested += OnShowAllCarsRequested;
            _view.RefreshBrandsRequested += OnRefreshBrandsRequested;
            _view.FindByBrandRequested += OnFindByBrandRequested;
            _view.FindByFuelRequested += OnFindByFuelRequested;
            _view.FindByPlateRequested += OnFindByPlateRequested;

            _view.AddCarRequested += OnAddCarRequested;
            _view.UpdateCarRequested += OnUpdateCarRequested;
            _view.DeleteCarRequested += OnDeleteCarRequested;
            _view.AddBrandRequested += OnAddBrandRequested;
            _view.UpdateBrandRequested += OnUpdateBrandRequested;
            _view.DeleteBrandRequested += OnDeleteBrandRequested;
        }

        private void SubscribeToModel()
        {
            _model.CarsLoaded += OnCarsLoaded;
            _model.BrandsLoaded += OnBrandsLoaded;
            _model.CarsChanged += OnCarsChanged;
            _model.BrandsChanged += OnBrandsChanged;
            _model.OperationFailed += OnOperationFailed;
        }

        /// <summary>
        /// Отписывается от View и Model. Model живёт дольше View (Singleton),
        /// поэтому без отписки «мёртвый» Presenter продолжал бы получать её события
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;

            _view.ViewLoaded -= OnViewLoaded;
            _view.ShowAllCarsRequested -= OnShowAllCarsRequested;
            _view.RefreshBrandsRequested -= OnRefreshBrandsRequested;
            _view.FindByBrandRequested -= OnFindByBrandRequested;
            _view.FindByFuelRequested -= OnFindByFuelRequested;
            _view.FindByPlateRequested -= OnFindByPlateRequested;

            _view.AddCarRequested -= OnAddCarRequested;
            _view.UpdateCarRequested -= OnUpdateCarRequested;
            _view.DeleteCarRequested -= OnDeleteCarRequested;
            _view.AddBrandRequested -= OnAddBrandRequested;
            _view.UpdateBrandRequested -= OnUpdateBrandRequested;
            _view.DeleteBrandRequested -= OnDeleteBrandRequested;

            _model.CarsLoaded -= OnCarsLoaded;
            _model.BrandsLoaded -= OnBrandsLoaded;
            _model.CarsChanged -= OnCarsChanged;
            _model.BrandsChanged -= OnBrandsChanged;
            _model.OperationFailed -= OnOperationFailed;
        }

        #endregion

        #region События View → Presenter → Model

        private void OnViewLoaded(object? sender, EventArgs e) =>
            Safe(() => { _model.LoadAllBrands(); _reloadCars(); });

        private void OnShowAllCarsRequested(object? sender, EventArgs e) =>
            Safe(() => RequestCars(_model.LoadAllCars));

        private void OnRefreshBrandsRequested(object? sender, EventArgs e) =>
            Safe(_model.LoadAllBrands);

        private void OnFindByBrandRequested(object? sender, int brandId) =>
            Safe(() => RequestCars(() => _model.LoadCarsByBrand(brandId)));

        private void OnFindByFuelRequested(object? sender, float maxFuelConsumption) =>
            Safe(() => RequestCars(() => _model.LoadCarsByMaxFuelConsumption(maxFuelConsumption)));

        private void OnFindByPlateRequested(object? sender, string query) =>
            Safe(() => RequestCars(() => _model.SearchCarsByLicensePlate(query)));

        private void OnAddCarRequested(object? sender, CarDto car) => Safe(() => _model.AddCar(car));

        private void OnUpdateCarRequested(object? sender, CarDto car) => Safe(() => _model.UpdateCar(car));

        private void OnDeleteCarRequested(object? sender, string licensePlate) =>
            Safe(() => _model.DeleteCar(licensePlate));

        private void OnAddBrandRequested(object? sender, BrandDto brand) => Safe(() => _model.AddBrand(brand));

        private void OnUpdateBrandRequested(object? sender, BrandDto brand) => Safe(() => _model.UpdateBrand(brand));

        private void OnDeleteBrandRequested(object? sender, int brandId) => Safe(() => _model.DeleteBrand(brandId));

        /// <summary>
        /// Запоминает запрос автомобилей как текущий и выполняет его
        /// </summary>
        private void RequestCars(Action request)
        {
            _reloadCars = request;
            request();
        }

        #endregion

        #region События Model → Presenter → View

        /// <summary>Данные автомобилей пришли из Model — сразу отдаём их View</summary>
        private void OnCarsLoaded(object? sender, CarsLoadedEventArgs e) =>
            Safe(() => _view.ShowCars(e.Cars));

        /// <summary>Данные брендов пришли из Model — сразу отдаём их View</summary>
        private void OnBrandsLoaded(object? sender, BrandsLoadedEventArgs e) =>
            Safe(() => _view.ShowBrands(e.Brands));

        /// <summary>Автомобили изменились: повторяем текущий запрос, Model пришлёт свежие данные</summary>
        private void OnCarsChanged(object? sender, EventArgs e) => Safe(_reloadCars);

        /// <summary>Бренды изменились: запрашиваем бренды и автомобили (в карточках показан бренд)</summary>
        private void OnBrandsChanged(object? sender, EventArgs e) =>
            Safe(() => { _model.LoadAllBrands(); _reloadCars(); });

        /// <summary>Бизнес-логика отклонила операцию: сообщаем об этом View</summary>
        private void OnOperationFailed(object? sender, OperationFailedEventArgs e) =>
            _view.ShowError(e.Message);

        #endregion

        /// <summary>
        /// Выполняет действие; при исключении показывает ошибку во View
        /// </summary>
        private void Safe(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                _view.ShowError($"Ошибка при обращении к данным:\n{ex.InnerException?.Message ?? ex.Message}");
            }
        }
    }
}
