using b34test.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace b34test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class storedProcedureController : ControllerBase
    {
        public EmployeeDbContext _context;

        public storedProcedureController(EmployeeDbContext context)
        {
            _context = context;
        }

        [HttpGet("getDashboard")]
        public IActionResult getDashboard()
        {
            try
            {
                var summary =   _context.DashboardSummaries
    .                       FromSqlRaw("EXEC usp_Dashboard_Summary").ToList();
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("getAllCustomer")]
        public IActionResult getAllCustomer()
        {
            try
            {
                var summary = _context.EComProductDetailss
                .FromSqlRaw("select * from ecom_product_chetan").ToList();
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("getProductById")]
        public IActionResult getProductById(int propductid)
        {
            try
            {
                var recentCustomers =  _context.EComProductDetailss
                .FromSqlInterpolated($"EXEC getEcomProductById @prodid = {propductid}")
                .ToList();
    
                return Ok(recentCustomers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
