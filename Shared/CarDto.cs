using System.Runtime.CompilerServices;

namespace Shared
{
    /// <summary>
    /// DTO автомобиля
    /// </summary>
    public class CarDto : BindableDto
    {
        private string _licensePlate = string.Empty;
        private int _brandId;
        private string _brandName = string.Empty;
        private string _modelName = string.Empty;
        private int _productionYear;
        private float _horsePower;
        private float _fuelTankVolume;
        private float _fuelConsumption;
        private string _color = string.Empty;
        private byte[]? _image;

        public string LicensePlate { get => _licensePlate; set => SetProperty(ref _licensePlate, value); }

        public int BrandId { get => _brandId; set => SetProperty(ref _brandId, value); }

        public string BrandName { get => _brandName; set => SetProperty(ref _brandName, value); }

        public string ModelName { get => _modelName; set => SetProperty(ref _modelName, value); }

        public int ProductionYear { get => _productionYear; set => SetProperty(ref _productionYear, value); }

        public float HorsePower { get => _horsePower; set => SetProperty(ref _horsePower, value); }

        public float FuelTankVolume { get => _fuelTankVolume; set => SetProperty(ref _fuelTankVolume, value); }

        public float FuelConsumption { get => _fuelConsumption; set => SetProperty(ref _fuelConsumption, value); }

        public string Color { get => _color; set => SetProperty(ref _color, value); }

        public byte[]? Image { get => _image; set => SetProperty(ref _image, value); }
    }
}
