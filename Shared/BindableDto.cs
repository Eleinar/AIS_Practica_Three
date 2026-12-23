using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared
{
    /// <summary>Базовый класс DTO, уведомляющих привязки WPF об изменении свойств.</summary>
    public abstract class BindableDto : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }
    }
}
