using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Domain.Models;
using Framework.Data;
using System.Collections.Generic;
using System.Data;

namespace Framework.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly AppDbContext _context;

        public AttendanceRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Attendance> GetAll()
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Attendance>(
                "GetAllAttendance",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Attendance> Search(string keyword)
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Attendance>(
                "SearchAttendance",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(Attendance attendance)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "AddAttendance",
                new
                {
                    attendance.FirstName,
                    attendance.LastName,
                    attendance.Course
                },
                commandType: CommandType.StoredProcedure);
        }

        public void Update(Attendance attendance)
        {
            using var connection = _context.CreateConnection();
            try
            {
                int rows = connection.Execute(
                    "UpdateAttendance",
                    attendance,
                    commandType: CommandType.StoredProcedure);

                Console.WriteLine($"Rows updated: {rows}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Update failed: {ex.Message}");
            }
        }
        

        public void Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "DeleteAttendance",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}
