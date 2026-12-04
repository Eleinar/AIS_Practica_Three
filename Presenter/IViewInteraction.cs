namespace Presenter
{
    /// <summary>View-specific interactions requested by a view model.</summary>
    public interface IViewInteraction
    {
        bool ConfirmDelete(string itemDescription);
        byte[]? PickCarImage();
    }
}
