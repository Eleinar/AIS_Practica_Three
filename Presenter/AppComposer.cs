using BusinessLogic;
using Ninject;
using Shared;
using ViewModels;

namespace Presenter
{
    /// <summary>
    /// Точка сборки приложения (находится в Presenter, см. задание).
    /// Создаёт IoC-контейнер, получает Model и связывает её с переданной View через Presenter.
    /// Одна и та же сборка используется для любой View: WinForms, консоль
    /// </summary>
    public static class AppComposer
    {
        // Контейнер держим живым: он владеет Singleton-репозиториями и моделью
        private static IKernel? _kernel;

        /// <summary>
        /// Связывает View и Model
        /// </summary>
        /// <param name="view">Представление, которое нужно «обслуживать»</param>
        /// <returns>Presenter; его нужно освободить (Dispose) при закрытии View</returns>
        public static IDisposable Compose(IMainView view)
        {
            ArgumentNullException.ThrowIfNull(view);

            _kernel ??= new StandardKernel(new SimpleConfigModule());
            IModel model = _kernel.Get<IModel>();

            return new MainPresenter(view, model);
        }

        /// <summary>Creates a ViewModel manager using the application's shared model.</summary>
        public static ViewModelManager CreateViewModelManager(IViewInteraction viewInteraction)
        {
            ArgumentNullException.ThrowIfNull(viewInteraction);
            _kernel ??= new StandardKernel(new SimpleConfigModule());
            return new ViewModelManager(_kernel.Get<IModel>(), viewInteraction);
        }
    }
}
