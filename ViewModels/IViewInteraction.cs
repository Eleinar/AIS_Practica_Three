namespace ViewModels
{
    /// <summary>Интерфейс системных диалогов, которые может запрашивать ViewModel WPF.</summary>
    public interface IViewInteraction
    {
        bool ConfirmDelete(string itemDescription);
        byte[]? PickCarImage();
    }
}
