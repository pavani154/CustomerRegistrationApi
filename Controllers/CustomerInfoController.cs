using Microsoft.AspNetCore.Mvc;
using CustomerRegistrationApi.Models;

namespace CustomerRegistrationApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerInfoController : ControllerBase
    {
        private readonly AppCustomerContext _context;

        public CustomerInfoController(AppCustomerContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public IActionResult GetCustomers()
        {
            var customers = _context.Customers.ToList();
            return Ok(customers);
        }

        [HttpPost]
        public IActionResult AddCustomer([FromBody] CustomerInfo customer)
        {
            if (customer == null)
            {
                return BadRequest("Customer data is null");
            }

            _context.Customers.Add(customer);
            _context.SaveChanges();

            return Ok(customer);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCustomer(int id, [FromBody] CustomerInfo customer)
        {
            var existingCustomer = _context.Customers.Find(id);

            if (existingCustomer == null)
            {
                return NotFound("Customer not found");
            }

            existingCustomer.name = customer.name;
            existingCustomer.address = customer.address;
            existingCustomer.gender = customer.gender;
            existingCustomer.phone = customer.phone;
            existingCustomer.email = customer.email;

            _context.SaveChanges();

            return Ok(existingCustomer);
        }

        
        [HttpDelete("{id}")]
        public IActionResult DeleteCustomer(int id)
        {
            var customer = _context.Customers.Find(id);

            if (customer == null)
            {
                return NotFound("Customer not found");
            }

            _context.Customers.Remove(customer);
            _context.SaveChanges();

            return Ok("Customer deleted successfully");
        }

        
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _context.Customers.Find(id); 

            if (customer == null)
            {
                return NotFound("Customer not found");
            }

            return Ok(customer);
        }
    }
}
