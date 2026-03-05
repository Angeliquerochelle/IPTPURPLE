using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Repositories
{
    public interface IAttendanceRepository
    {
        IEnumerable<Attendance> GetAll();
        IEnumerable<Attendance> Search(string keyword);
        void Add(Attendance attendance);
        void Update(Attendance attendance);
        void Delete(int id);
    }
}
