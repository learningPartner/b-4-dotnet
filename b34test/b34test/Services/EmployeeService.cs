using b34test.Interfaces;
using b34test.Model;
using Microsoft.EntityFrameworkCore;

namespace b34test.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly EmployeeDbContext _context;

        public EmployeeService(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<List<EmployeeNew>> getAllEmployyee()
        {
            return await _context.EmployeeNews.ToListAsync();
        }

        public async Task<EmployeeNew> getById(int id)
        {
            return await _context.EmployeeNews.SingleOrDefaultAsync(m=>m.EmpId ==id);
        }

        public async Task<EmployeeNew> AddNewEmployee(EmployeeNew obj)
        {
            _context.EmployeeNews.Add(obj);
            await _context.SaveChangesAsync();
            return obj;
        }

        public async Task<EmployeeNew> UpdateEmployee(EmployeeNew obj, int id)
        {
            var emp = await _context.EmployeeNews.FindAsync(id);
            emp.EmpName = obj.EmpName;
            emp.EmpCity = obj.EmpCity;
            emp.EmpEmail = obj.EmpEmail; 
            await _context.SaveChangesAsync();
            return obj;
        }

        public async Task<bool> DeleteEmployeeById( int id)
        {
            var emp = await _context.EmployeeNews.FindAsync(id);
            _context.EmployeeNews.Remove(emp);
            await _context.SaveChangesAsync();
            return true ;
        }

    }
}
