using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AttendanceManagement.Commands;
using Domain.Models;
using Framework.Services;
using System.Collections.ObjectModel;

namespace AttendanceManagement.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly IAttendanceService _service;
        private readonly MainViewModel _main;

        public ObservableCollection<Attendance> Records { get; set; }
        public Attendance? SelectedRecord { get; set; }
        public string? SearchText { get; set; }

        public RelayCommand SearchCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand OpenAddCommand { get; }

        public HomeViewModel(IAttendanceService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            Records = new ObservableCollection<Attendance>(_service.GetAll());

            SearchCommand = new RelayCommand(_ => Search());
            DeleteCommand = new RelayCommand(_ => Delete());
            UpdateCommand = new RelayCommand(_ => Update());
            OpenAddCommand = new RelayCommand(_ => _main.OpenAddCommand.Execute(null));
        }

        private void Search()
        {
            var result = _service.Search(SearchText ?? "");

            Records.Clear();
            foreach (var item in result)
                Records.Add(item);
        }

        private void Delete()
        {
            if (SelectedRecord == null || SelectedRecord.Id == null)
                return;

            _service.Remove(SelectedRecord.Id.Value);
            Records.Remove(SelectedRecord);
        }

        private void Update()
        {
            if (SelectedRecord == null)
                return;

            _service.Edit(SelectedRecord);
        }
    }
}