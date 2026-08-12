using System;
using System.Collections.Generic;
using System.Windows.Input;
using System.Text;

namespace ToDoList.Commands
{
    public class RelayCommand : ICommand
    {

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            _execute();
        }


        private Action _execute;
        public RelayCommand(Action execute)
        {
            _execute = execute;
        }
    }
}
