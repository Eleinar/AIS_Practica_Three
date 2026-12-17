using Shared;

namespace BusinessLogic
{
    /// <summary>
    /// Аргументы события «бренды получены»: несут сами данные для View
    /// </summary>
    public class BrandsLoadedEventArgs : EventArgs
    {
        /// <summary>
        /// Бренды, полученные по запросу
        /// </summary>
        public IReadOnlyList<BrandDto> Brands { get; }

        /// <summary>
        /// Создаёт аргументы события
        /// </summary>
        /// <param name="brands">Полученные бренды</param>
        public BrandsLoadedEventArgs(IReadOnlyList<BrandDto> brands)
        {
            Brands = brands ?? throw new ArgumentNullException(nameof(brands));
        }
    }
}
