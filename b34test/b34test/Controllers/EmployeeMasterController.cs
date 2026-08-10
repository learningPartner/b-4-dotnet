using b34test.Interfaces;
using b34test.Model;
using b34test.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace b34test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeMasterController : ControllerBase
    {

        private readonly IEmployeeService _empService;

        public EmployeeMasterController(IEmployeeService  srv)
        {
            _empService = srv;
        }


        //[HttpGet]
        //[Route("getAllEmployee")]
        //public List<EmployeeNew> GetEmployees() 
        //{
        //    var list = _context.EmployeeNews.ToList();

        //    return list;

        //}
        [HttpGet]
        [Route("getAllEmployee")]
        public async Task<List<EmployeeNew>> GetEmployees()
        {
            var list = await _empService.getAllEmployyee();

            return list;

        }


        //[HttpPost("CreateNewEmployee")]
        //public EmployeeNew AddEmployee(EmployeeNew obj)
        //{
        //    _context.EmployeeNews.Add(obj);
        //    _context.SaveChanges();
        //    return obj;
        //}

        [HttpPost("CreateNewEmployee")]
        public async Task< EmployeeNew>  AddEmployee(EmployeeNew obj)
        {
            var resu = await _empService.AddNewEmployee(obj); 
            return resu;
        }

        [HttpPut("UpdateEmployee")]
        public async Task<EmployeeNew> UpdateEmployee(EmployeeNew obj, int id)
        {
            var resu = await _empService.UpdateEmployee(obj, id);
            return resu;
        }

        [HttpDelete("DeleteEmployee")]
        public async Task<bool> DeleteEmployee(int id)
        {
            var resu = await _empService.DeleteEmployeeById( id);
            return resu;
        }




        //[HttpPut]
        //[Route("UpdateEmployee")]
        //public EmployeeNew Update(EmployeeNew obj, int id)
        //{
        //    var emp = _context.EmployeeNews.Find(id);
        //    emp.EmpName = obj.EmpName;
        //    emp.EmpCity = obj.EmpCity;
        //    emp.EmpEmail = obj.EmpEmail;

        //    _context.SaveChanges();
        //    return emp;
        //}

        //[HttpDelete("DeleteByEmpId")]
        //public bool DeleteEmp(int id)
        //{
        //    var emp = _context.EmployeeNews.SingleOrDefault(m => m.EmpId == id);
        //    _context.EmployeeNews.Remove(emp);

        //    _context.SaveChanges();
        //    return true;

        //}



    }
}

