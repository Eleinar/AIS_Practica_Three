using Shared;

namespace ViewModels;

/// <summary>Requests creation of editor windows without exposing WPF views to view models.</summary>
public interface IViewModelNavigation
{
    void OpenCarEditor(CarDto? car);
    void OpenBrandEditor(BrandDto? brand);
}
