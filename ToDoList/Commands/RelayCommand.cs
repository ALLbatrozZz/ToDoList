using System;
using System.Collections.Generic;
using System.Windows.Input;
using System.Text;
using ToDoList.Models;

namespace ToDoList.Commands
{
    public class RelayCommand : ICommand
    {

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        


        private Action _execute;
        public RelayCommand(Action execute)
        {
            _execute = execute;
        }


        private Action<object?> _executeWithParameter;

        public RelayCommand(Action<object?> execute)
        {
            _executeWithParameter = execute;
        }

        public void Execute(object? parameter)
        {
            if (_executeWithParameter != null)
            {
                _executeWithParameter(parameter);
            }
            else
            {
                _execute();

            }

        
        }

    }
}
