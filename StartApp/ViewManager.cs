using Presenter;

namespace StartApp
{
    /// <summary>Maps view model types to views explicitly, without reflection.</summary>
    public sealed class ViewManager
    {
        public View CreateView(ViewModel viewModel) => viewModel switch
        {
            MainViewModel mainViewModel => new MainWindow(mainViewModel),
            _ => throw new ArgumentException("Для этого типа ViewModel не зарегистрировано представление."),
        };
    }
}
