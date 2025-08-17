using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ToolKit.MVVM.Bindings
{
    public class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e, nameof(e));
            PropertyChanged?.Invoke(this, e);
        }


        protected void SetProperty<T>(ref T field, T newValue, [CallerMemberName] string propertyName = null)
        {
            //object.Equals()  非泛型比较
            //EqualityComparer<T>.Default.Equals()  泛型比较
            if (EqualityComparer<T>.Default.Equals(field, newValue))
            {
                return;
            }
            field = newValue;
            OnPropertyChanged(propertyName);

        }
    }
}
