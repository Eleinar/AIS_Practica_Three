using Microsoft.Win32;
using Presenter;
using System.IO;
using System.Windows;

namespace StartApp
{
    /// <summary>Implements the small set of native dialogs requested by the view model.</summary>
    public sealed class WpfViewInteraction : IViewInteraction
    {
        public bool ConfirmDelete(string itemDescription) =>
            MessageBox.Show($"Удалить {itemDescription}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

        public byte[]? PickCarImage()
        {
            OpenFileDialog dialog = new()
            {
                Title = "Выберите фото автомобиля",
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы|*.*"
            };

            return dialog.ShowDialog() == true ? File.ReadAllBytes(dialog.FileName) : null;
        }
    }
}
