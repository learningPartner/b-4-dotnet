using b34test.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace b34test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        public EmployeeDbContext _context;

        public CustomerController(EmployeeDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetCustomers")]
        public IActionResult GetCustomers()
        {
            try
            {
                var list = _context.CustomerModels.ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            } 
        }


        [HttpGet("getCustomerById")]
        public IActionResult getCustomerById(int id)
        {
            try
            {
                var customer = _context.CustomerModels.SingleOrDefault(m => m.custId == id);

                CustomerViewModel _obj = new CustomerViewModel()
                {
                    custId = customer.custId,
                    email = customer.email,
                    mobile = customer.mobile,
                    name = customer.name,
                };

                var list = _context.CustomerAddresss.Where(m=>m.custId == id).ToList();
                _obj.address = list;

                return Ok(_obj);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        [HttpPost("CreateCustomer")]
        public IActionResult AddCustomer(CustomerViewModel obj)
        {
            CustomerModel _cust = new CustomerModel()
            {
                email = obj.email,
                mobile = obj.mobile,
                name = obj.name
            };
            _context.CustomerModels.Add(_cust);
            _context.SaveChanges();

            foreach (var address in obj.address)
            {
                CustomerAddress _address = new CustomerAddress()
                {
                    custId = _cust.custId,
                    address = address.address,
                    city = address.city,
                    pincode = address.pincode,
                    title = address.title
                };
                _context.CustomerAddresss.Add(_address);
                _context.SaveChanges();
            }
            obj.custId =  _cust.custId;

            return Created("Customer Crreated Succes", obj);
        }


        [HttpPut("UpdateCustomer")]
        public IActionResult UpdateCustomer(CustomerViewModel obj)
        {
            var customer = _context.CustomerModels.FirstOrDefault(x => x.custId == obj.custId);
            customer.name = obj.name;
            customer.email =  obj.email;
            customer.mobile = obj.mobile;
            _context.SaveChanges();

            foreach (var address in obj.address)
            {
                if(address.addressId ==0)
                {
                    CustomerAddress _address = new CustomerAddress()
                    {
                        custId = customer.custId,
                        address = address.address,
                        city = address.city,
                        pincode = address.pincode,
                        title = address.title
                    };
                    _context.CustomerAddresss.Add(_address);
                    _context.SaveChanges();
                } else
                {

                    //var custAddress = _context.CustomerAddresss.FirstOrDefault(x => x.addressId == address.addressId);
                   // custAddress.title = address.title;
                    //custAddress.address = address.address;
                    //custAddress.pincode = address.pincode;
                    _context.CustomerAddresss.Update(address);
                    _context.SaveChanges();
                }
               
            } 

            return Created("Customer Crreated Succes", obj);
        }

        [HttpGet("DeleteById")]
        public IActionResult DeleteById(int id)
        {
            try
            {
                var addreess = _context.CustomerAddresss.Where(m=>m.custId ==id).ToList();
                _context.CustomerAddresss.RemoveRange(addreess);
                _context.SaveChanges();

                var cust = _context.CustomerModels.SingleOrDefault(m => m.custId == id);
                _context.CustomerModels.Remove(cust);
                _context.SaveChanges();



                return Ok(true);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
