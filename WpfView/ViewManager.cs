using Presenter;

namespace WpfView
{
    /// <summary>Creates a view for a view model through explicit type mappings.</summary>
    public sealed class ViewManager
    {
        public View CreateView(ViewModel viewModel) => viewModel switch
        {
            MainViewModel mainViewModel => new MainWindow(mainViewModel),
            _ => throw new ArgumentException("Для этого типа ViewModel не зарегистрировано представление."),
        };
    }
}
