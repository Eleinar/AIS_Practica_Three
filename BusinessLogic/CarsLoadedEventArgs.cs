using Shared;

namespace BusinessLogic
{
    /// <summary>
    /// Аргументы события «автомобили получены»: несут сами данные для View
    /// </summary>
    public class CarsLoadedEventArgs : EventArgs
    {
        /// <summary>
        /// Автомобили, полученные по запросу
        /// </summary>
        public IReadOnlyList<CarDto> Cars { get; }

        /// <summary>
        /// Создаёт аргументы события
        /// </summary>
        /// <param name="cars">Полученные автомобили</param>
        public CarsLoadedEventArgs(IReadOnlyList<CarDto> cars)
        {
            Cars = cars ?? throw new ArgumentNullException(nameof(cars));
        }
    }
}
