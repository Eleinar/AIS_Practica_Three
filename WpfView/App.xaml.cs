using System.Windows;
using Presenter;
using ViewModels;

namespace WpfView
{
    public partial class App : Application
    {
        private ViewManager? _viewManager;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                ViewModelManager viewModelManager = AppComposer.CreateViewModelManager(new WpfViewInteraction());
                _viewManager = new ViewManager(viewModelManager);
                _viewManager.Start();
                MainWindow = _viewManager.MainWindow;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                    "Не удалось запустить приложение", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(-1);
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _viewManager?.Dispose();
            base.OnExit(e);
        }
    }
}
