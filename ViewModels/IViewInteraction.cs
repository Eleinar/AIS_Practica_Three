namespace ViewModels
{
    /// <summary>Small set of native dialogs requested by the WPF view model.</summary>
    public interface IViewInteraction
    {
        bool ConfirmDelete(string itemDescription);
        byte[]? PickCarImage();
    }
}
