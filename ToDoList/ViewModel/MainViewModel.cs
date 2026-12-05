using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        
        public SideViewModel SideVM { get; }
        public DashboardViewModel DashboardVM { get; }

        public MainViewModel()
        {
            SideVM = new SideViewModel();
            DashboardVM = new DashboardViewModel();
        }
    }
}
