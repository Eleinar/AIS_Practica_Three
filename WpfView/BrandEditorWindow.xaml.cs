using ViewModels;

namespace WpfView;

public partial class BrandEditorWindow : View
{
    public BrandEditorWindow(BrandEditorViewModel viewModel)
    {
        InitializeComponent();
        Title = viewModel.WindowTitle;
        SetViewModel(viewModel);
    }
}
