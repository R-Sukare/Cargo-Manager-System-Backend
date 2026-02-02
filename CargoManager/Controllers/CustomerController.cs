using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CargoManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomer _repository;
        public CustomerController(ICustomer repository)
        {
            _repository = repository;
        }

        [Authorize(Roles = "admin, employee, customer")]
        [HttpGet("GetCustomerById/{id}")]
        public async Task<IActionResult> GetCustomerById(int id)
        {
            var customer = await _repository.GetByIdAsync(id);
            if (customer == null || customer.CustomerId == 0)
            {
                return NotFound("Customer not found");
            }
            return Ok(customer);
        }

        [Authorize(Roles = "admin, employee, customer")]
        [HttpPut("UpdateCustomer")]
        public async Task<IActionResult> UpdateCustomer([FromBody] Customer customer)
        {
            if (customer == null || customer.CustomerId == 0)
            {
                return BadRequest("Invalid customer data.");
            }

            var isUpdated = await _repository.UpdateCustomerAsync(customer);
            if (!isUpdated)
            {
                return NotFound("Customer not found");
            }
            return Ok(new { message = "Updated customer" });
        }

        [Authorize(Roles = "admin, employee, customer")]
        [HttpGet("GetCustomerOrders/{id}")]
        public async Task<IActionResult> GetCustomerOrder(int id)
        {
            var orders = await _repository.GetCustomerOrdersAsync(id);
            if (orders == null)
            {
                return NotFound("Orders not found for this customer");
            }
            return Ok(orders);
        }

        [Authorize(Roles = "admin, employee, customer")]
        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _repository.GetCustomersAsync();
            return Ok(customers);
        }
    }
}