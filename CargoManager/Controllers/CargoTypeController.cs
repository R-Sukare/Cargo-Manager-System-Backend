//using CargoManager.Repositories;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace CargoManager.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class CargoTypeController : ControllerBase
//    {
//        private readonly ICargoType _repository;
//        public CargoTypeController(ICargoType repository)
//        {
//            _repository = repository;
//        }

//        //Get all cargo types
//        [HttpGet("GetAll")]
//        public async Task<ActionResult<IEnumerable<CargoType>>> GetAll()
//        {
//            var cargoTypes = await _repository.GetAllAsync();
//            return Ok(cargoTypes);
//        }

//        [HttpGet("GetById/{id}")]
//        public async Task<ActionResult<CargoType>> GetById(int id)
//        {
//            var cargoType = await _repository.GetByIdAsync(id);
//            if (cargoType == null)
//            {
//                return NotFound();
//            }
//            return Ok(cargoType);
//        }

//        [HttpGet("name/{name}")]
//        public async Task<ActionResult<CargoType>> GetByName(string name)
//        {
//            var cargoType = await _repository.GetByNameAsync(name);
//            if (cargoType == null)
//            {
//                return NotFound();
//            }
//            return Ok(cargoType);
//        }

//        [HttpPost("Add")]
//        public async Task<IActionResult> Add([FromBody] CargoType cargoType)
//        {
//            if (cargoType == null)
//            {
//                return BadRequest("Invalid cargo type data");
//            }

//            bool result = await _repository.AddAsync(cargoType);
//            if (result)
//            {
//                return CreatedAtAction(nameof(GetById), new { id = cargoType.CargoTypeId }, cargoType);
//            }
//            return BadRequest("Cargo type already exists");
//        }

//        [HttpPut("Update/{name}/{Bprice}")]
//        public async Task<ActionResult> Update([FromRoute] string name, [FromRoute] decimal Bprice)
//        {
//            if (string.IsNullOrEmpty(name))
//            {
//                return BadRequest("Name cannot be empty");
//            }

//            var result = await _repository.UpdateAsync(name, Bprice);
//            if (result)
//            {
//                return Ok("Cargo type updated successfully");
//            }
//            return NotFound("Cargo type not found");
//        }

//        [HttpDelete("Delete/{id}")]
//        public async Task<ActionResult> Delete(int id)
//        {
//            var result = await _repository.DeleteAsync(id);
//            if (result)
//            {
//                return Ok("Cargo type delete successfully");
//            }
//            return NotFound("Cargo type not found");
//        }
//    }
//}

using CargoManager.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CargoManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CargoTypeController : ControllerBase
    {
        private readonly ICargoType _repository;
        private readonly ILogger<CargoTypeController> _logger;

        public CargoTypeController(ICargoType repository, ILogger<CargoTypeController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        // Get all cargo types
        [HttpGet("GetAll")]
        public async Task<ActionResult<IEnumerable<CargoType>>> GetAll()
        {
            _logger.LogInformation("Received request to fetch all CargoTypes.");
            var cargoTypes = await _repository.GetAllAsync();
            return Ok(cargoTypes);
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<CargoType>> GetById(int id)
        {
            _logger.LogInformation($"Received request to fetch CargoType with ID: {id}");
            var cargoType = await _repository.GetByIdAsync(id);
            if (cargoType == null)
            {
                _logger.LogWarning($"CargoType with ID: {id} not found.");
                return NotFound();
            }
            return Ok(cargoType);
        }

        [HttpGet("name/{name}")]
        public async Task<ActionResult<CargoType>> GetByName(string name)
        {
            _logger.LogInformation($"Received request to fetch CargoType with name: {name}");
            var cargoType = await _repository.GetByNameAsync(name);
            if (cargoType == null)
            {
                _logger.LogWarning($"CargoType with name: {name} not found.");
                return NotFound();
            }
            return Ok(cargoType);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] CargoType cargoType)
        {
            _logger.LogInformation("Received request to add a new CargoType.");
            if (cargoType == null)
            {
                _logger.LogError("Invalid cargo type data received.");
                return BadRequest("Invalid cargo type data");
            }

            bool result = await _repository.AddAsync(cargoType);
            if (result)
            {
                _logger.LogInformation($"CargoType {cargoType.Name} added successfully.");
                return CreatedAtAction(nameof(GetById), new { id = cargoType.CargoTypeId }, cargoType);
            }
            _logger.LogWarning($"CargoType {cargoType.Name} already exists.");
            return BadRequest("Cargo type already exists");
        }

        [HttpPut("Update/{name}/{Bprice}")]
        public async Task<ActionResult> Update([FromRoute] string name, [FromRoute] decimal Bprice)
        {
            _logger.LogInformation($"Received request to update CargoType: {name}");
            if (string.IsNullOrEmpty(name))
            {
                _logger.LogError("Invalid CargoType name received for update.");
                return BadRequest("Name cannot be empty");
            }

            var result = await _repository.UpdateAsync(name, Bprice);
            if (result)
            {
                _logger.LogInformation($"CargoType {name} updated successfully.");
                return Ok("Cargo type updated successfully");
            }
            _logger.LogWarning($"CargoType {name} not found for update.");
            return NotFound("Cargo type not found");
        }

        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            _logger.LogInformation($"Received request to delete CargoType with ID: {id}");
            var result = await _repository.DeleteAsync(id);
            if (result)
            {
                _logger.LogInformation($"CargoType with ID: {id} deleted successfully.");
                return Ok("Cargo type deleted successfully");
            }
            _logger.LogWarning($"CargoType with ID: {id} not found for deletion.");
            return NotFound("Cargo type not found");
        }
    }
}