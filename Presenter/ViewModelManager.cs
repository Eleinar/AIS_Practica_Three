using BusinessLogic;

namespace Presenter
{
    /// <summary>Creates and owns the view models used by the application.</summary>
    public sealed class ViewModelManager : IDisposable
    {
        private readonly IModel _model;
        private readonly IViewInteraction _viewInteraction;
        private MainViewModel? _mainViewModel;

        public ViewModelManager(IModel model, IViewInteraction viewInteraction)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _viewInteraction = viewInteraction ?? throw new ArgumentNullException(nameof(viewInteraction));
        }

        public MainViewModel CreateMainViewModel() =>
            _mainViewModel ??= new MainViewModel(_model, _viewInteraction);

        public void Dispose() => _mainViewModel?.Dispose();
    }
}
