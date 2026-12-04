using Presenter;

namespace StartApp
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
