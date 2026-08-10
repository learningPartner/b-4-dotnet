using b34test.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace b34test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        List< ProductModel> productList = new List<ProductModel>()
        {
            new ProductModel() { ProdId = 1, ProdName = "Product 1", ProdCategory = "Category 1", IsProdActive = true, ProdPrcice = 10.99f },
            new ProductModel() { ProdId = 2, ProdName = "Product 2", ProdCategory = "Category 2", IsProdActive = false, ProdPrcice = 20.99f },
            new ProductModel() { ProdId = 3, ProdName = "Product 3", ProdCategory = "Category 3", IsProdActive = true, ProdPrcice = 30.99f },
            new ProductModel() { ProdId = 4, ProdName = "Product 4", ProdCategory = "Category 4", IsProdActive = false, ProdPrcice = 40.99f },
            new ProductModel() { ProdId = 5, ProdName = "Product 5", ProdCategory = "Category 5", IsProdActive = true, ProdPrcice = 50.99f }
        };

        public ProductController()
        {
            var data = 123;
        }



        [HttpGet("GetAllProducts")]
        public List<ProductModel> getProducts()
        {
            return productList;
        }
        [HttpGet("GetAllProducts2")]
        public  APIResposneModel getProducts2()
        {
            APIResposneModel _res = new APIResposneModel();
            _res.Result = true;
            _res.Data = productList;
            _res.Message = "Data fetched successfully";
            return _res;
        }

 

        [HttpGet("getProductById")]
        public ProductModel getById(int id)
        {
            var singleData = productList.SingleOrDefault(m => m.ProdId == id);
            return singleData;
        }

        [HttpPost("CreateNewProduct")]
        public ProductModel addNew(ProductModel obj)
        {
            obj.ProdId = productList.Count + 1;
            productList.Add(obj);
            return obj; 
        }

        [HttpPut]
        [Route("UpdateProduct")]
        public APIResposneModel Update(int id, ProductModel obj)
        {
            APIResposneModel  _res  = new APIResposneModel();
            var singleRecord = productList.SingleOrDefault(m => m.ProdId == id);
            if(singleRecord != null)
            {
                singleRecord.ProdName = obj.ProdName;
                singleRecord.ProdCategory= obj.ProdCategory;
                singleRecord.IsProdActive = obj.IsProdActive;
                _res.Result = true;
                _res.Data = singleRecord;
                _res.Message = "Data updated successfully";
                return _res;
            } else
            {
                _res.Result = false;
                _res.Data = null;
                _res.Message = "No Record found with Id" + id;
                return _res;
            }

        }

        [HttpDelete]
        [Route("DeleteProductById")]
        public bool DeletById(int id)
        {
            var index =   productList.FindIndex(m => m.ProdId == id);
            if(index == -1)
            {
                return false;
            } else
            {
                productList.RemoveAt(index);
                return true;
            }
           
        }
    }
}
