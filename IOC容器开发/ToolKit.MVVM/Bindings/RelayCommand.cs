using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ToolKit.MVVM.Bindings
{
    /// <summary>
    /// 带参数的泛型指令
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> execute;
        private readonly Predicate<T> canExecute;
        public event EventHandler? CanExecuteChanged;

        public RelayCommand(Action<T> execute)
        {
            ArgumentNullException.ThrowIfNull(execute, nameof(execute));
            this.execute = execute;
        }
        public RelayCommand(Action<T> execute, Predicate<T> canExecute)
        {
            ArgumentNullException.ThrowIfNull(execute, nameof(execute));
            ArgumentNullException.ThrowIfNull(canExecute, nameof(canExecute));
            this.execute = execute;
            this.canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return canExecute == null ? true : canExecute.Invoke((T)parameter);
        }

        public void Execute(object? parameter)
        {
            execute?.Invoke((T)parameter);
        }
    }
    public class RelayCommand : ICommand
    {

        public event EventHandler? CanExecuteChanged;
        private readonly Action execute;
        private readonly Func<bool> canExecute;

        public RelayCommand(Action execute)
        {
            ArgumentNullException.ThrowIfNull(execute, nameof(execute));
            this.execute = execute;
        }
        public RelayCommand(Action execute, Func<bool> canExecute)
        {
            ArgumentNullException.ThrowIfNull(execute, nameof(execute));
            ArgumentNullException.ThrowIfNull(canExecute, nameof(canExecute));
            this.execute = execute;
            this.canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return canExecute?.Invoke() ?? true;
        }

        public void Execute(object? parameter)
        {
            execute?.Invoke();
        }
    }
}
