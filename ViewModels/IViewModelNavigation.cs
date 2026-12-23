using Shared;

namespace ViewModels;

/// <summary>Запрашивает создание окон редакторов, не связывая ViewModel с WPF-представлениями.</summary>
public interface IViewModelNavigation
{
    void OpenCarEditor(CarDto? car);
    void OpenBrandEditor(BrandDto? brand);
}
