using System.Windows;
using Presenter;

namespace StartApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                ViewModelManager viewModelManager = AppComposer.CreateViewModelManager(new WpfViewInteraction());
                MainViewModel initialViewModel = viewModelManager.CreateMainViewModel();
                ViewManager viewManager = new();
                View initialView = viewManager.CreateView(initialViewModel);
                MainWindow = initialView;
                initialView.Closed += (_, _) => viewModelManager.Dispose();
                initialView.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                    "Не удалось запустить приложение", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(-1);
            }
        }
    }
}
