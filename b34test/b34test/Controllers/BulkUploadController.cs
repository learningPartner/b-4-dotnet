using b34test.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace b34test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // Only users with role "Admin" can access this controller's endpoints
    [Authorize(Roles = "Admin")]
    public class BulkUploadController : ControllerBase
    {
        private readonly EmployeeDbContext _context;
        public BulkUploadController(EmployeeDbContext context)
        {
            _context = context;
        }

        [HttpGet("getAllCategory")]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategory()
        {
            return await _context.Categories.ToListAsync();
        }

        [HttpPost("AddBulkCategory")]
        public IActionResult AddBulkcategory(List<Category> categoryList)
        {
            foreach (var category in categoryList) {    
                if(category.categoryId ==0)
                {
                    _context.Categories.Add(category);
                    _context.SaveChanges();
                } else
                {
                    var record = _context.Categories.Find(category.categoryId);
                    record.categoryName = category.categoryName;
                    record.logo= category.logo;
                    _context.SaveChanges();
                }
            } 
            return Created("Category Bulk Upload Success", categoryList);
        }

        [HttpDelete("DeleteCategoryMultiple")]
        public IActionResult DeleteCategory(List<int> idList)
        {
            var records = _context.Categories.Where(c => idList.Contains(c.categoryId)).ToList();

            _context.Categories.RemoveRange(records);
            _context.SaveChanges();

            return Ok("Ctagory Deleted");



        }
    }

    
}
