using ViewModels;

namespace WpfView
{
    public partial class MainWindow : View
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            SetViewModel(viewModel);
        }
    }
}
