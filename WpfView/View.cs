using System.Windows;
using ViewModels;

namespace WpfView
{
    /// <summary>Base class for WPF windows created from view models.</summary>
    public class View : Window
    {
        public View() { }

        protected void SetViewModel(ViewModel viewModel) =>
            DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
    }
}
