using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AttendanceManagement.Commands;
using Domain.Models;
using Framework.Services;

namespace AttendanceManagement.ViewModels
{
    public class AddAttendanceViewModel : BaseViewModel
    {
        private readonly IAttendanceService _service;
        private readonly MainViewModel _main;

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Course { get; set; }

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public AddAttendanceViewModel(IAttendanceService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _main.OpenHomeCommand.Execute(null));
        }

        private void Save()
        {
            var attendance = new Attendance
            {
                FirstName = FirstName,
                LastName = LastName,
                Course = Course
            };

            _service.Create(attendance);
            _main.OpenHomeCommand.Execute(null);
        }
    }
}
