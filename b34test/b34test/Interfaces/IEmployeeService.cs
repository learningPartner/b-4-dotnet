using b34test.Model;

namespace b34test.Interfaces
{
    public interface IEmployeeService
    {
        Task<List<EmployeeNew>> getAllEmployyee();

        Task<EmployeeNew> AddNewEmployee(EmployeeNew obj);

        Task<EmployeeNew> UpdateEmployee(EmployeeNew obj, int id);

        Task<bool> DeleteEmployeeById(int id);
    }
}
