using CargoManager.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CargoManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CargoTypeController : ControllerBase
    {
        private readonly ICargoType _repository;
        public CargoTypeController(ICargoType repository)
        {
            _repository = repository;
        }

        //Get all cargo types
        [HttpGet("GetAll")]
        public async Task<ActionResult<IEnumerable<CargoType>>> GetAll()
        {
            var cargoTypes = await _repository.GetAllAsync();
            return Ok(cargoTypes);
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<CargoType>> GetById(int id)
        {
            var cargoType = await _repository.GetByIdAsync(id);
            if (cargoType == null)
            {
                return NotFound();
            }
            return Ok(cargoType);
        }

        [HttpGet("name/{name}")]
        public async Task<ActionResult<CargoType>> GetByName(string name)
        {
            var cargoType = await _repository.GetByNameAsync(name);
            if (cargoType == null)
            {
                return NotFound();
            }
            return Ok(cargoType);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] CargoType cargoType)
        {
            if (cargoType == null)
            {
                return BadRequest("Invalid cargo type data");
            }

            bool result = await _repository.AddAsync(cargoType);
            if (result)
            {
                return CreatedAtAction(nameof(GetById), new { id = cargoType.CargoTypeId }, cargoType);
            }
            return BadRequest("Cargo type already exists");
        }

        [HttpPut("Update/{name}/{Bprice}")]
        public async Task<ActionResult> Update([FromRoute] string name, [FromRoute] decimal Bprice)
        {
            if (string.IsNullOrEmpty(name))
            {
                return BadRequest("Name cannot be empty");
            }

            var result = await _repository.UpdateAsync(name, Bprice);
            if (result)
            {
                return Ok("Cargo type updated successfully");
            }
            return NotFound("Cargo type not found");
        }

        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _repository.DeleteAsync(id);
            if (result)
            {
                return Ok("Cargo type delete successfully");
            }
            return NotFound("Cargo type not found");
        }
    }
}