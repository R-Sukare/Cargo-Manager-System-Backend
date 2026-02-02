using CargoManager.Models;
using CargoManager.Repositories;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize(Roles = "admin, employee")] 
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

        [Authorize(Roles = "employee")]
        // Update Employee's Own Record
        [HttpPatch("update-employee")]
        public async Task<ActionResult<bool>> UpdateEmployeeRecord([FromQuery] int id, [FromQuery] string Name, [FromQuery] string PhoneNo)
        {
            var result = await _respository.UpdateSelfRecordAsync(id, Name, PhoneNo);
            if (!result)
            {
                return NotFound("Employee not found.");
            }

            return Ok(result);
        }

        [Authorize(Roles = "admin, employee")]
        // Search Customers by Name
        [HttpGet("search/customers")]
        public async Task<ActionResult<IEnumerable<Customer>>> SearchCustomers(string keyword)
        {
            var customers = await _respository.SearchCustomersAsync(keyword);
            return Ok(customers);
        }

        // Search Orders by ID
        [Authorize(Roles = "admin, employee, customer")]
        [HttpGet("search/orders/{id}")]
        public async Task<ActionResult<IEnumerable<CargoOrder>>> SearchOrders(int id)
        {
            var orders = await _respository.SearchOrdersAsync(id);
            return Ok(orders);
        }

        // Search Cargo Types by Name
        [Authorize(Roles = "admin, employee")]
        [HttpGet("search/cargotypes")]
        public async Task<ActionResult<IEnumerable<CargoType>>> SearchCargoTypes(string keyword)
        {
            var cargoTypes = await _respository.SearchCargoTypesAsync(keyword);
            return Ok(cargoTypes);
        }

        // Search Cities by Name
        [Authorize(Roles = "admin, employee")]
        [HttpGet("search/cities")]
        public async Task<ActionResult<IEnumerable<City>>> SearchCities(string keyword)
        {
            var cities = await _respository.SearchCitiesAsync(keyword);
            return Ok(cities);
        }
    }
}