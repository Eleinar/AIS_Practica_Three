using System.Windows;
using Presenter;

namespace WpfView
{
    public partial class App : Application
    {
        private ViewModelManager? _viewModelManager;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                _viewModelManager = AppComposer.CreateViewModelManager(new WpfViewInteraction());
                MainViewModel initialViewModel = _viewModelManager.CreateMainViewModel();
                View initialView = new ViewManager().CreateView(initialViewModel);
                MainWindow = initialView;
                initialView.Show();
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
            _viewModelManager?.Dispose();
            base.OnExit(e);
        }
    }
}
