using Microsoft.Win32;
using Presenter;
using ViewModels;
using System.IO;
using System.Windows;

namespace WpfView
{
    /// <summary>Предоставляет системные диалоги, необходимые модели представления.</summary>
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
