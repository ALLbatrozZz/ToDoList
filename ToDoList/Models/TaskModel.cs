using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.ViewModel;

namespace ToDoList.Models
{
    public class TaskModel : BaseViewModel
    {
        public string? TaskName { get; set; }
        public DateTime? ExpDate { get; set; }
        public string? Category { get; set; }
        private bool _isCompleted;
        public bool IsCompleted 
        {
            get
            {
                return _isCompleted;
            }
            set
            {
                if (_isCompleted != value)
                {
                    _isCompleted = value;
                    OnPropertyChanged(nameof(IsCompleted));
                }
            }
        }
    }
}
