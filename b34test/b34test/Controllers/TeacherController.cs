using b34test.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections;

namespace b34test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        public EmployeeDbContext _context;

        public TeacherController(EmployeeDbContext context)
        {
            _context = context;
        }


        [HttpGet("GetTeachers")]
        public IActionResult getAllteachers()
        {  
            try
            {
                var list = _context.TeacherModels.ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }

        }


        [HttpGet("GetAllTeachers")]
        public async Task<IActionResult> getAllTeacherData()
        {
            var list = await _context.TeacherModels.ToListAsync();
            return Ok(list);
        }


        [HttpPost("CreateTeahcer")]
        public async Task<IActionResult> createNewTeacher(TeacherModel obj)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return StatusCode(400, ValidationProblem(ModelState));
                }  else
                {
                    _context.TeacherModels.Add(obj);
                    await _context.SaveChangesAsync();
                    return Ok(obj);
                } 
            }
            catch (Exception ex)
            {

               return StatusCode(500, new  {  message= ex.Message});
            }
          
        }




    }
}
