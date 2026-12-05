using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.ViewModel;

namespace ToDoList.Models
{
    public class TaskModel : BaseViewModel
    {

        private string? _category;
        public string? Category {
            get
            {
                return _category;
            }
            set
            {
                if (_category != value)
                {
                        _category = value;
                        OnPropertyChanged(nameof(Category));
                }

            }
            
        }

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


        private string? _taskName;

        public string? TaskName 
        {
            get
            {
                return _taskName;
            }


            set
            {
                if (_taskName != value)
                {
                    _taskName = value;
                    OnPropertyChanged(nameof(TaskName));
                }
            } 
        }

        private DateTime? _expDate;
        public DateTime? ExpDate 
        {
            get
            {
                return _expDate;
            }

            set
            {
                if (_expDate != value)
                {
                    _expDate = value;
                    OnPropertyChanged(nameof(ExpDate));
                }
            }
        }


        private bool _isEditing;

        public bool IsEditing
        {
            get
            {
                return _isEditing;
            }
            set
            {
                if (_isEditing != value)
                {
                    _isEditing = value;
                    OnPropertyChanged(nameof(IsEditing));
                }
            }
        }
    }
}
