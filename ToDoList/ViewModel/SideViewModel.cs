using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using System.Windows.Input;
using ToDoList.Commands;
using ToDoList.Models;
using ToDoList.ViewModel;

namespace ToDoList.ViewModel
{
    public class SideViewModel : BaseViewModel
    {
        public ICommand SelectedSectionCommand { get; }


        private string _selectedSection = "All my tasks";

        public string SelectedSection
        {
            get => _selectedSection;
            set
            {
                if (_selectedSection != value)
                {
                    _selectedSection = value;
                    OnPropertyChanged(nameof(SelectedSection));
                }
            }
        }

        //CONSTRUCTOR
        public SideViewModel()
        {
            SelectedSectionCommand = new RelayCommand(
            parameter =>
            {
                if (parameter is string SectionName)
                {
                    SelectedSection = SectionName;
                }
            }
            );
        }

    }
}
