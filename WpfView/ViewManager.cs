using System.Windows;
using ViewModels;

namespace WpfView;

/// <summary>Связывает типы моделей представления с окнами WPF и управляет временем их жизни.</summary>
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
            MainViewModel => new MainWindow(),
            CarEditorViewModel => new CarEditorWindow(),
            BrandEditorViewModel => new BrandEditorWindow(),
            _ => throw new ArgumentException("Для этой ViewModel не зарегистрировано представление.")
        };

        view.SetViewModel(e.ViewModel);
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
