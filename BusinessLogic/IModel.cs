using Shared;

namespace BusinessLogic
{
    /// <summary>
    /// Контракт слоя Model для Presenter: работа через DTO и события.
    /// результат запроса приходит событием с данными
    /// (<see cref="CarsLoaded"/>, <see cref="BrandsLoaded"/>), результат изменения — событием о проделанной работе.
    /// Presenter зависит только от этого интерфейса (DIP / Facade).
    /// </summary>
    public interface IModel
    {
        #region События Model (на них подписан Presenter)

        /// <summary>Автомобили получены: данные в аргументах события</summary>
        event EventHandler<CarsLoadedEventArgs>? CarsLoaded;

        /// <summary>Бренды получены: данные в аргументах события</summary>
        event EventHandler<BrandsLoadedEventArgs>? BrandsLoaded;

        /// <summary>Данные об автомобилях изменились (добавление, изменение, удаление)</summary>
        event EventHandler? CarsChanged;

        /// <summary>Данные о брендах изменились (добавление, изменение, удаление)</summary>
        event EventHandler? BrandsChanged;

        /// <summary>Операция не выполнена (нарушено правило бизнес-логики или ошибка БД)</summary>
        event EventHandler<OperationFailedEventArgs>? OperationFailed;

        #endregion

        #region Запросы (результат приходит событиями CarsLoaded / BrandsLoaded)

        /// <summary>Запрашивает все автомобили</summary>
        void LoadAllCars();

        /// <summary>Запрашивает все бренды</summary>
        void LoadAllBrands();

        /// <summary>Запрашивает автомобили выбранного бренда</summary>
        /// <param name="brandId">Идентификатор бренда</param>
        void LoadCarsByBrand(int brandId);

        /// <summary>Запрашивает автомобили с расходом не выше заданного</summary>
        /// <param name="maxFuelConsumption">Максимальный расход, л/100 км</param>
        void LoadCarsByMaxFuelConsumption(float maxFuelConsumption);

        /// <summary>Запрашивает автомобили по госномеру или его началу</summary>
        /// <param name="query">Госномер или его начало</param>
        void SearchCarsByLicensePlate(string? query);

        #endregion

        #region Команды (результат сообщается событиями)

        /// <summary>Добавляет автомобиль</summary>
        void AddCar(CarDto car);

        /// <summary>Изменяет автомобиль</summary>
        void UpdateCar(CarDto car);

        /// <summary>Удаляет автомобиль по госномеру</summary>
        void DeleteCar(string licensePlate);

        /// <summary>Добавляет бренд</summary>
        void AddBrand(BrandDto brand);

        /// <summary>Изменяет бренд</summary>
        void UpdateBrand(BrandDto brand);

        /// <summary>Удаляет бренд по идентификатору</summary>
        void DeleteBrand(int brandId);

        #endregion
    }
}
