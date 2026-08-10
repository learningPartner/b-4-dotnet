using b34test.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Principal;

namespace b34test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeOnboardingController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public EmployeeOnboardingController(EmployeeDbContext context)
        {
            _context = context;
        }

        [HttpGet("getEmployees")]
        public IActionResult GetAllEmp()
        {
            var list = (from emp in _context.EmployeeMasterModels
                        join identity in _context.EmployeeIdentityMasterModels on emp.empId equals identity.empId
                        select new EmpMasteViewModel
                        {
                            empId = emp.empId,
                            aadharCardNo = identity.aadharCardNo,
                            drivingLicinenceNo=  identity.drivingLicinenceNo,
                            empEmail = emp.empEmail,
                            empMobile = emp.empMobile,
                            empName = emp.empName,
                            panCardNo = identity.panCardNo
                        }).ToList();

            return Ok(list);

        }



        [HttpGet("getEmployeesById")]
        public IActionResult GetEmpById(int id)
        {
            var empData = _context.EmployeeMasterModels.SingleOrDefault(m => m.empId == id);
            var identitdata = _context.EmployeeIdentityMasterModels.SingleOrDefault(m => m.empId == id);

            EmpMasteViewModel _view = new EmpMasteViewModel()
            {
                empId = empData.empId,
                aadharCardNo = identitdata.aadharCardNo,
                drivingLicinenceNo = identitdata.drivingLicinenceNo,
                empEmail = empData.empEmail,
                empMobile = empData.empMobile,
                empName = empData.empName,
                panCardNo = identitdata.panCardNo
            };


            return Ok(_view);

        }


        [HttpPost("CreateNeAddEmpNestedwEmp")]
        public IActionResult AddEmpNested(EmployeeMasterModelDto obj)
        {
            EmployeeMasterModel _emp = new EmployeeMasterModel()
            {
                empEmail = obj.empEmail,
                empMobile = obj.empMobile,
                empName = obj.empName
            };
            _context.EmployeeMasterModels.Add(_emp);
            _context.SaveChanges();

            EmployeeIdentityMasterModel _ide = new EmployeeIdentityMasterModel()
            {
                empId = _emp.empId,
                aadharCardNo = obj.identity.aadharCardNo,
                drivingLicinenceNo = obj.identity.drivingLicinenceNo,
                panCardNo = obj.identity.panCardNo
            };
            _context.EmployeeIdentityMasterModels.Add(_ide);
            _context.SaveChanges();

            obj.empId = _emp.empId;
            return Created("Created Success", obj);
        }


            [HttpPost("CreateNewEmp")]
        public IActionResult AddEmp(EmpMasteViewModel obj)
        {
            try
            {
                EmployeeMasterModel _emp = new EmployeeMasterModel()
                {
                    empEmail = obj.empEmail,
                    empMobile = obj.empMobile,
                    empName = obj.empName
                };
                _context.EmployeeMasterModels.Add(_emp);
                _context.SaveChanges();

                EmployeeIdentityMasterModel _ide = new EmployeeIdentityMasterModel()
                {
                    empId = _emp.empId,
                    aadharCardNo = obj.aadharCardNo,
                    drivingLicinenceNo = obj.drivingLicinenceNo,
                    panCardNo = obj.panCardNo
                };
                _context.EmployeeIdentityMasterModels.Add(_ide);
                _context.SaveChanges();

                obj.empId = _emp.empId;
                return Created("Created Success", obj);
            }
            catch (Exception)
            {

                throw;
            }
          

        }

        [HttpPut("Update")]
        public IActionResult UpdateAddEmp(EmpMasteViewModel obj)
        {
            try
            {
                var empbasic =  _context.EmployeeMasterModels.SingleOrDefault(m => m.empId == obj.empId);
                empbasic.empName = obj.empName;
                empbasic.empEmail = obj.empEmail; 
                _context.SaveChanges();


                var identit = _context.EmployeeIdentityMasterModels.SingleOrDefault(m => m.empId == obj.empId);
                identit.drivingLicinenceNo = obj.drivingLicinenceNo;
                identit.aadharCardNo = obj.aadharCardNo;
                _context.SaveChanges(); 

                return Created("Created Success", obj);
            }
            catch (Exception)
            {

                throw;
            }


        }

        [HttpGet("deleteEmployeeById")]
        public IActionResult deleteEmployeeById(int id)
        {
            var empData = _context.EmployeeMasterModels.SingleOrDefault(m => m.empId == id);

            var identitdata = _context.EmployeeIdentityMasterModels.SingleOrDefault(m => m.empId == id);

            _context.EmployeeIdentityMasterModels.Remove(identitdata);
            _context.SaveChanges();

            _context.EmployeeMasterModels.Remove(empData);
            _context.SaveChanges();





            return NoContent();

        }

    }
}
