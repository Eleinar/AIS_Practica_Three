using System.Windows;
using ViewModels;

namespace WpfView;

/// <summary>Maps view model types to WPF windows and tracks their lifetime.</summary>
public sealed class ViewManager : IDisposable
{
    private readonly ViewModelManager _viewModelManager;
    private readonly Dictionary<ViewModel, View> _views = new();

    public ViewManager(ViewModelManager viewModelManager)
    {
        _viewModelManager = viewModelManager;
        _viewModelManager.ViewReady += OnViewReady;
        _viewModelManager.ViewCloseRequested += OnViewCloseRequested;
    }

    public Window? MainWindow { get; private set; }
    public void Start() => _viewModelManager.CreateMainViewModel();

    private void OnViewReady(object? sender, ViewModelEventArgs e)
    {
        View view = e.ViewModel switch
        {
            MainViewModel vm => new MainWindow(vm),
            CarEditorViewModel vm => new CarEditorWindow(vm),
            BrandEditorViewModel vm => new BrandEditorWindow(vm),
            _ => throw new ArgumentException($"Окно для {e.ViewModel.GetType().Name} не зарегистрировано.")
        };

        view.DataContext = e.ViewModel;
        _views.Add(e.ViewModel, view);
        view.Closed += (_, _) => _views.Remove(e.ViewModel);

        if (e.ViewModel is MainViewModel)
        {
            MainWindow = view;
            view.Show();
            return;
        }

        view.Owner = MainWindow;
        view.ShowDialog();
    }

    private void OnViewCloseRequested(object? sender, ViewModelEventArgs e)
    {
        if (_views.TryGetValue(e.ViewModel, out View? view)) view.Close();
    }

    public void Dispose()
    {
        _viewModelManager.ViewReady -= OnViewReady;
        _viewModelManager.ViewCloseRequested -= OnViewCloseRequested;
        _viewModelManager.Dispose();
        foreach (View view in _views.Values.ToArray()) view.Close();
        _views.Clear();
    }
}
