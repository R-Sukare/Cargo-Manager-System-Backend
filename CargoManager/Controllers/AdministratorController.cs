using Microsoft.AspNetCore.Mvc;

namespace CargoManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdministratorController : Controller
    {
        private readonly IAdministrator _administrator;
        public AdministratorController(IAdministrator administrator)
        {
            _administrator = administrator;
        }

        [HttpPost("register-employee")]
        public async Task<IActionResult> RegisterEmployeeAsync(Employee employee)
        {
            try
            {
                bool isRegistered = await _administrator.RegisterEmployeeAsync(employee);
                if (isRegistered)
                {
                    return Ok();
                }
                return BadRequest("Registration failed!");
            }
            catch (ArgumentNullException e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete("delete-employee")]
        public async Task<IActionResult> DeleteEmployeeAsync([FromQuery] int id)
        {
            try
            {
                bool isDeleted = await _administrator.DeleteEmployeeAsync(id);
                if (isDeleted)
                {
                    return Ok();
                }
                return BadRequest("Deletion failed!");
            }
            catch (ArgumentNullException e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("update-employee")]
        public async Task<IActionResult> UpdateEmployeeAsync(Employee employee)
        {
            try
            {
                bool isUpdated = await _administrator.UpdateEmployeeAsync(employee);
                if (isUpdated)
                {
                    return Ok();
                }
                return BadRequest("Updation failed!");
            }
            catch (ArgumentNullException e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("search-employee-name")]
        public async Task<IActionResult> SearchEmployeesAsync([FromQuery] string name)
        {
            IEnumerable<Employee> employees = await _administrator.SearchEmployeesAsync(name);
            if (employees.Any())
            {
                return Ok(employees);
            }
            return NotFound("Employee not found!");
        }
        [HttpPost("add-cargo-type")]
        public async Task<IActionResult> AddCargoTypeAsync([FromBody] CargoType cargoType)
        {
            try
            {
                bool isAdded = await _administrator.AddCargoTypeAsync(cargoType);
                if (isAdded)
                {
                    return Ok();
                }
                return BadRequest("Adding failed!");
            }
            catch (ArgumentNullException e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("update-cargo-type")]
        public async Task<IActionResult> UpdateCargoTypeAsync(int cargoTypeId, int basePrice, string name)
        {
            try
            {
                bool isUpdated = await _administrator.UpdateCargoTypeAsync(cargoTypeId, basePrice, name);
                if (isUpdated)
                {
                    return Ok();
                }
                return BadRequest("Updation failed!");
            }
            catch (ArgumentNullException e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("update-city")]
        public async Task<IActionResult> UpdateCityAsync(string city, int price)
        {
            try
            {
                bool isUpdated = await _administrator.UpdateCityAsync(city, price);
                if (isUpdated)
                {
                    return Ok();
                }
                return BadRequest("Updation failed!");
            }
            catch (ArgumentNullException e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}