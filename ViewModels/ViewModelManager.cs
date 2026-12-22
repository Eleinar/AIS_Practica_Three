using BusinessLogic;
using Shared;

namespace ViewModels;

/// <summary>Creates view models and notifies the view layer when a window should open or close.</summary>
public sealed class ViewModelManager : IViewModelNavigation, IDisposable
{
    private readonly IModel _model;
    private readonly IViewInteraction _viewInteraction;
    private MainViewModel? _mainViewModel;
    private bool _disposed;

    public ViewModelManager(IModel model, IViewInteraction viewInteraction)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _viewInteraction = viewInteraction ?? throw new ArgumentNullException(nameof(viewInteraction));
    }

    public event EventHandler<ViewModelEventArgs>? ViewReady;
    public event EventHandler<ViewModelEventArgs>? ViewCloseRequested;

    public MainViewModel CreateMainViewModel()
    {
        if (_mainViewModel != null) return _mainViewModel;
        _mainViewModel = new MainViewModel(_model, _viewInteraction, this);
        ViewReady?.Invoke(this, new ViewModelEventArgs(_mainViewModel));
        return _mainViewModel;
    }

    public void OpenCarEditor(CarDto? car)
    {
        MainViewModel main = _mainViewModel ?? throw new InvalidOperationException("Главное окно ещё не создано.");
        CarEditorViewModel viewModel = new(_model, _viewInteraction, main.Brands, car);
        viewModel.CloseRequested += OnEditorCloseRequested;
        ViewReady?.Invoke(this, new ViewModelEventArgs(viewModel));
    }

    public void OpenBrandEditor(BrandDto? brand)
    {
        BrandEditorViewModel viewModel = new(_model, brand);
        viewModel.CloseRequested += OnEditorCloseRequested;
        ViewReady?.Invoke(this, new ViewModelEventArgs(viewModel));
    }

    private void OnEditorCloseRequested(object? sender, EventArgs e)
    {
        if (sender is ViewModel viewModel)
            ViewCloseRequested?.Invoke(this, new ViewModelEventArgs(viewModel));
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_mainViewModel != null) _mainViewModel.Dispose();
    }
}

public sealed class ViewModelEventArgs(ViewModel viewModel) : EventArgs
{
    public ViewModel ViewModel { get; } = viewModel;
}
