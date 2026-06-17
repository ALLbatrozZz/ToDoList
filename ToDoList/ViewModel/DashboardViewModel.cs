using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.ViewModel;

namespace ToDoList.ViewModel
{
    public class DashboardViewModel
    {
        public string Test => "Hola mundo";
        public string CurrentDate => $"Today is: {DateTime.Now.ToString("dddd, dd MMMM")}";
    }
}
