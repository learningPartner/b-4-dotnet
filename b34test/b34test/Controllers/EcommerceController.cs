using b34test.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace b34test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EcommerceController : ControllerBase
    {
        public EmployeeDbContext _context;

        public EcommerceController(EmployeeDbContext context)
        {
            _context = context;
        }

        [HttpPost("CrrateEcomProduct")]
        public IActionResult CreateNewProduct(ProductViewModel obj)
        {

            EComProductDetails _detaisl = new EComProductDetails()
            {
                categoryName = obj.categoryName,
                mainImage = obj.mainImage,
                prodId = 0,
                prodName = obj.prodName,
                shortName = obj.shortName
            };

            _context.EComProductDetailss.Add(_detaisl);
            _context.SaveChanges();

            EComProductExtraDetails _extra = new EComProductExtraDetails()
            {
                descrition = obj.descrition,
                discount = obj.discount,
                price = obj.price,
                prodExtarDetaiId = 0,
                prodId = _detaisl.prodId
            };
            _context.EComProductExtraDetailss.Add(_extra);
            _context.SaveChanges();
            return Created("Product Created", _detaisl);

        } 
         

    }
}
