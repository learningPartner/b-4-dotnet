using b34test.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace b34test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        List<Employee> empList = new List<Employee>()
            {
                new Employee() {EmpId= 101,EmpName= "Ramesh",MobileNo= "1234567890",ProjectName= "Project A"},
                new Employee() {EmpId= 102,EmpName= "Suresh",MobileNo= "0987654321",ProjectName= "Project B"},
                new Employee() {EmpId= 103,EmpName= "Mahesh",MobileNo= "5678901234",ProjectName= "Project C"},
                new Employee() {EmpId= 103,EmpName= "Anand",MobileNo= "5678901234",ProjectName= "Project C"},
                new Employee() {EmpId= 103,EmpName= "Mahesh",MobileNo= "5678901234",ProjectName= "Project C"},
                new Employee() {EmpId= 103,EmpName= "Manav",MobileNo= "5678901234",ProjectName= "Project C"},
                new Employee() {EmpId= 103,EmpName= "Ram",MobileNo= "5678901234",ProjectName= "Project C"},
                new Employee() {EmpId= 103,EmpName= "Ankur",MobileNo= "5678901234",ProjectName= "Project C"}
        };

        [HttpGet]
        [Route("getStudent")]
        public List<Student> getAllStudents()
        {
            List<Student> studentList = new List<Student>()
            {
                new Student(){IsActive= false,StudentCity= "Nagpur",StudentId=121,StudentName= "Ramesh"}
            };

            var stud2 = new Student()
            {
                StudentName = "Sachin",
                StudentId = 123,
                IsActive = true,
                StudentCity = "Mumbai"
            };

            studentList.Add(stud2);

            var stud3 = new Student()
            {
                StudentName = "Suresh",
                StudentId = 124,
                IsActive = true,
                StudentCity = "Pune"
            };
            studentList.Add(stud3);

            return studentList;
        }

        [HttpGet]
        [Route("getEmployeeList")]
        public List<Employee> getAllEmployee()
        { 

            return empList;
        }
        [HttpGet]
        [Route("GetEmployeeById/{id}")]
        public Employee getEmpById(int id)
        {
            var singleRecord = empList.FirstOrDefault(x => x.EmpId == id);
            return singleRecord;
        }

        [HttpGet("searchEmpByName")]
        public List<Employee> getEmployeStraintWithChar(string searchText)
        {
            var list = empList.Where(emp => emp.EmpName.ToLower().StartsWith(searchText)).ToList();

            return list;

        }


        [HttpGet("getProjectVersion")]
        public string getProjectVersion()
        { 
            return "v-001";

        }






    }
}
