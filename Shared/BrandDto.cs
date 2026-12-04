namespace Shared
{
    ///<summary>
    ///DTO бренда
    ///</summary>
    public class BrandDto : BindableDto
    {
        private int _id;
        private string _name = string.Empty;
        private string _country = string.Empty;

        public int Id { get => _id; set => SetProperty(ref _id, value); }

        public string Name { get => _name; set => SetProperty(ref _name, value); }

        public string Country { get => _country; set => SetProperty(ref _country, value); }
    }
}
