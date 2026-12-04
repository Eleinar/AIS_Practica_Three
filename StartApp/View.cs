using System.Windows;
using Presenter;

namespace StartApp
{
    /// <summary>Base class for views created from their corresponding view models.</summary>
    public class View : Window
    {
        public View() { }

        protected void SetViewModel(ViewModel viewModel) =>
            DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
    }
}
