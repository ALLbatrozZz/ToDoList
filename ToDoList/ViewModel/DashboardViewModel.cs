using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Input;
using ToDoList.Commands;
using ToDoList.Models;
using ToDoList.ViewModel;

namespace ToDoList.ViewModel
{
    public class DashboardViewModel : BaseViewModel
    {        
        public ICommand AddTaskCommand { get; }
        //Here i created a list for the types of the tasks
        public List<string> TaskTypes { get; }  = new List<string>();


        //Name of the task, the date of the task and the type of the task, i will use this to add the properties to a new task
        private string _taskTitle = "";
        public string TaskTitle
        {
            get
            {
                return _taskTitle;
            }
            set
            {
                if (_taskTitle != value)
                {
                    _taskTitle = value;
                    OnPropertyChanged(nameof(TaskTitle));
                }
            }
        }
        
        
        private DateTime? _taskDate = null;
        public DateTime? TaskDate 
        {
            get
            {
                return _taskDate;
            }
            set 
            {
                if (_taskDate != value)
                {
                    _taskDate = value;
                    OnPropertyChanged(nameof(TaskDate));
                }
                
            }
        }

        private string _selectedTypeTask = "";
        public string SelectedTypeTask
        {
            get
            {
                return _selectedTypeTask;
            }
            set
            {
                if (value != _selectedTypeTask)
                {
                    _selectedTypeTask = value;
                    OnPropertyChanged(nameof(SelectedTypeTask));
                }
            }
        }


        //This helps to refresh the view if a task is removed or if a task was added
        public ObservableCollection<TaskModel> Tasks { get; } = new ObservableCollection<TaskModel>();
        //The actual date in the view
        public string CurrentDate => $"Today is: {DateTime.Now.ToString("dddd, dd MMMM")}";

                
        //The method that will Add a task
        private void AddTask()
        {
            if (!string.IsNullOrWhiteSpace(TaskTitle) && TaskDate != null && SelectedTypeTask != null)
            {
                TaskModel newTask = new TaskModel();
                newTask.TaskName = TaskTitle;
                newTask.ExpDate = TaskDate;
                newTask.Category = SelectedTypeTask;
                newTask.IsCompleted = false;
                Tasks.Add(newTask);
                TaskTitle = "";
                TaskDate = null;
                SelectedTypeTask = null;
            }
        }
        //CONSTRUCTOR
        public DashboardViewModel() 
        {
            AddTaskCommand = new RelayCommand(AddTask);
            TaskTypes.Add("Personal");
            TaskTypes.Add("Work");
            TaskTypes.Add("Grocery");

        }
    }
}
