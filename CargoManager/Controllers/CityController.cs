using System.Threading.Tasks;
using CargoManager.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CargoManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly ICity _repository;
        public CityController(ICity repository)
        {
            _repository = repository;
        }

        [Authorize(Roles = "admin, employee")]
        [HttpGet("get-city-by-id/{cityId}")]

        public async Task<ActionResult<City>> GetCityById(int cityId)
        {
            var city = await _repository.GetByIdAsync(cityId);
            if (city == null)
            {
                return NotFound("City not found.");
            }
            return Ok(city);
        }

        [Authorize(Roles = "admin, employee")]
        [HttpGet("get-city-by-name/{cityName}")]

        public async Task<ActionResult<City>> GetCityByName(string cityName)
        {
            var city = await _repository.GetCityByNameAsync(cityName);
            if (city == null)
            {
                return NotFound("City not found.");
            }
            return Ok(city);
        }

        [Authorize(Roles = "admin, employee")]
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<City>>> GetAllCities()
        {
            var cities = await _repository.GetAllAsync();
            return Ok(cities);
        }

        [Authorize(Roles = "admin, employee")]
        [HttpGet("state/{state}")]
        public async Task<ActionResult<IEnumerable<City>>> GetCitiesByState(string state)
        {
            var cities = await _repository.GetCitiesByStateAsync(state);
            if (!cities.Any())
            {
                return NotFound("No cities found for the given state.");

            }
            return Ok(cities);
        }

        [Authorize(Roles = "admin, employee")]
        [HttpGet("search/{query}")]
        public async Task<ActionResult<IEnumerable<City>>> SearchCities(string query)
        {
            var cities = await _repository.SearchCitiesAsync(query);
            if (!cities.Any())
            {
                return NotFound("No matching cities found.");
            }
            return Ok(cities);
        }

        [Authorize(Roles = "admin, employee")]
        [HttpPost("add-city")]
        public async Task<ActionResult<City>> AddCity([FromBody] City city)
        {
            if (city == null)
            {
                return BadRequest("Enter valid details.");
            }
            var result = await _repository.AddAsync(city);
            if (!result)
            {
                return BadRequest("Could not add city.");
            }
            return CreatedAtAction(nameof(GetCityById), new { cityId = city.CityId }, city);
        }

        [Authorize(Roles = "admin, employee")]
        [HttpPut("update-city")]
        public async Task<IActionResult> UpdateCity([FromBody] City city)
        {
            if (city == null || string.IsNullOrEmpty(city.Name))
            {
                return BadRequest("Invalid city data.");
            }

            var result = await _repository.UpdateCityAsync(city);

            if (!result)
            {
                return NotFound("City not found or update failed.");
            }

            return Ok(new { message = "City updated successfully." });
        }

        [Authorize(Roles = "admin, employee, customer")]
        [HttpDelete("delete-city/{cityName}")]
        public async Task<IActionResult> DeleteCity([FromRoute] string cityName)
        {
            var result = await _repository.DeleteAsync(cityName);
            if (!result)
            {
                return NotFound(new { message = "City not found or delete failed." });
            }
            return Ok(new { message = "City deleted successfully." });
        }


    }
}