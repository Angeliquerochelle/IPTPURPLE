using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Repositories;
using System;
using System.Collections.Generic;

namespace Framework.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _repository;

        public AttendanceService(IAttendanceRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Attendance> GetAll()
            => _repository.GetAll();

        public IEnumerable<Attendance> Search(string keyword)
            => _repository.Search(keyword);

        public void Create(Attendance attendance)
        {
            if (string.IsNullOrWhiteSpace(attendance.FirstName))
                throw new Exception("First Name is required");

            _repository.Add(attendance);
        }

        public void Edit(Attendance attendance)
            => _repository.Update(attendance);

        public void Remove(int id)
            => _repository.Delete(id);
    }
}
