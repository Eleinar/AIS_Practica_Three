using System.Windows;
using ViewModels;

namespace WpfView
{
    /// <summary>Базовый класс окон WPF, создаваемых для моделей представления.</summary>
    public class View : Window
    {
        public View() { }

        internal void SetViewModel(ViewModel viewModel) =>
            DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
    }
}
