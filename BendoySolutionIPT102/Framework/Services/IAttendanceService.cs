using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Services
{
    public interface IAttendanceService
    {
        IEnumerable<Attendance> GetAll();
        IEnumerable<Attendance> Search(string keyword);
        void Create(Attendance attendance);
        void Edit(Attendance attendance);
        void Remove(int id);
    }
}