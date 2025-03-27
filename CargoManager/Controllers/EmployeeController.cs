using CargoManager.Models;
using CargoManager.Repositories;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CargoManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployee _respository;

        public EmployeeController(IEmployee respository)
        {
            _respository = respository;
        }

        // Get Employee by ID
        [HttpGet("get-by-id")]
        public async Task<ActionResult<Employee>> GetEmployeeById([FromQuery] int employeeId)
        {
            var employee = await _respository.GetByIdAsync(employeeId);
            if (employee == null || employee.EmployeeId == 0)
            {
                return NotFound("Employee not found.");
            }
            return Ok(employee);
        }

        // Update Employee's Own Record
        [HttpPut("update-employee")]
        public async Task<ActionResult<bool>> UpdateEmployeeRecord([FromQuery] int id, [FromQuery] string Name, [FromQuery] string PhoneNo)
        {
            //if (employee == null)
            //{
            //    return BadRequest("Invalid employee data.");
            //}

            var result = await _respository.UpdateSelfRecordAsync(id, Name, PhoneNo);
            if (!result)
            {
                return NotFound("Employee not found.");
            }

            return Ok(result);
        }

        // Search Customers by Name
        [HttpGet("search/customers")]
        public async Task<ActionResult<IEnumerable<Customer>>> SearchCustomers(string keyword)
        {
            var customers = await _respository.SearchCustomersAsync(keyword);
            return Ok(customers);
        }

        // Search Orders by ID
        [HttpGet("search/orders/{id}")]
        public async Task<ActionResult<IEnumerable<CargoOrder>>> SearchOrders(int id)
        {
            var orders = await _respository.SearchOrdersAsync(id);
            return Ok(orders);
        }

        // Search Cargo Types by Name
        [HttpGet("search/cargotypes")]
        public async Task<ActionResult<IEnumerable<CargoType>>> SearchCargoTypes(string keyword)
        {
            var cargoTypes = await _respository.SearchCargoTypesAsync(keyword);
            return Ok(cargoTypes);
        }

        // Search Cities by Name
        [HttpGet("search/cities")]
        public async Task<ActionResult<IEnumerable<City>>> SearchCities(string keyword)
        {
            var cities = await _respository.SearchCitiesAsync(keyword);
            return Ok(cities);
        }

        [HttpPost("register-customer")]
        public async Task<IActionResult> AddCustomerAsync([FromBody] Customer customer)
        {
            try
            {
                bool isRegistered = await _respository.AddCustomerAsync(customer);
                if (isRegistered)
                {
                    return Ok("Customer registered successfully");
                }
                return BadRequest("Customer already exists!");
            }
            catch (ArgumentNullException e)
            {
                return BadRequest(e.Message);
            }
        }


    }
}