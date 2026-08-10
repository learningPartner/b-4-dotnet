using b34test.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace b34test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductMasterController : ControllerBase
    {
        public EmployeeDbContext _context;

        public ProductMasterController(EmployeeDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        [Route("GetProducts")]
        public IActionResult getAllProducts()
        {
            var list = _context.ProductMasteModels.ToList();

            return Ok(list);
        }


        [HttpGet]
        [Route("GetProductsByCategoryId")]
        public IActionResult getAllProductsByCategory(int id)
        {
            var list = _context.ProductMasteModels.ToList();

            return StatusCode(200, list);
        }

        [HttpGet("getProductById")]
        public IActionResult getProduct(int id)
        {
            var product = _context.ProductMasteModels.SingleOrDefault(m => m.prodId == id);
            if (product == null)
            {
                return NotFound("No Product Found with Id " + id);
            } else
            {
                return Ok(product);
            }
        }

        [HttpPost("CreateNewProduct")]
        public IActionResult SaveProduct(ProductMasteModel obj)
        {
            var isProductExistWithSameName  =  _context.ProductMasteModels.SingleOrDefault(m=>m.prodName == obj.prodName);
            if(isProductExistWithSameName == null)
            {
                _context.ProductMasteModels.Add(obj);
                _context.SaveChanges();

                return Created("Product Created Succes", obj);
            } else
            {
                return StatusCode(409, new { message = "A product with the same name already exists." });
                //return Conflict(new { message = "A product with the same name already exists." });
            }
           
        }

        [HttpPost("CreateProduct")]
        public IActionResult SaveNewProduct(ProductMasteModel obj)
        {
            _context.ProductMasteModels.Add(obj);
            _context.SaveChanges();
            return Ok(obj);
        }

        [HttpPut("updateProduct")]
        public IActionResult UpdateProductData(ProductMasteModel obj, int id)
        {
            if(obj.prodId == id)
            {
                var product = _context.ProductMasteModels.SingleOrDefault(m => m.prodId == id);
                if (product == null)
                {
                    return NotFound("No Product Found with Id " + id);
                }
                else
                {
                    product.prodPrice = obj.prodPrice;
                    product.prodName = obj.prodName;
                    product.prodImage = obj.prodImage;
                    product.catId = obj.catId;
                    _context.SaveChanges();
                    return NoContent();
                }
            } else
            {
                return NotFound("Paramtere Id Doesnt match with Primary key from Payload ");
            } 
        }

        [HttpDelete("DeleteProductById")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _context.ProductMasteModels.SingleOrDefault(m => m.prodId == id);
            if (product == null)
            {
                return NotFound("No Product Found with Id " + id);
            }
            else 
            { 
                _context.ProductMasteModels.Remove(product);
                _context.SaveChanges();
                return Ok();

            }

        }

    }
}
