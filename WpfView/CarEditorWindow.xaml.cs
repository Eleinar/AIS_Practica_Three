using ViewModels;

namespace WpfView;

public partial class CarEditorWindow : View
{
    public CarEditorWindow(CarEditorViewModel viewModel)
    {
        InitializeComponent();
        Title = viewModel.WindowTitle;
        SetViewModel(viewModel);
    }
}
