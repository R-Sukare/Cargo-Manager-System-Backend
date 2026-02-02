using CargoManager.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManager.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "employee,customer")]
    public class CargoDetailsController : ControllerBase
    {
        private readonly ICargoDetails _repository;

        public CargoDetailsController(ICargoDetails repository)
        {
            _repository = repository;
        }

        // Get CargoDetails by ID
        [HttpGet("{cargoDetailsId}")]
        public async Task<ActionResult<CargoDetails>> GetCargoDetailsById(int cargoDetailsId)
        {
            var cargoDetails = await _repository.GetByIdAsync(cargoDetailsId);
            if (cargoDetails == null)
            {
                return NotFound();
            }
            return Ok(cargoDetails);
        }

        // Get CargoDetails by Order ID
        [HttpGet("order/{orderId}")]
        public async Task<ActionResult<CargoDetails>> GetCargoDetailsByOrderId(int orderId)
        {
            var cargoDetails = await _repository.GetByOrderIdAsync(orderId);
            if (cargoDetails == null)
            {
                return NotFound();
            }
            return Ok(cargoDetails);
        }

        // Add new CargoDetails
        [HttpPost]
        public async Task<ActionResult<CargoDetails>> AddCargoDetails(int cargoOrderId, int productId)
        {
            if (cargoOrderId < 0 && productId < 0)
            {
                return BadRequest("Invalid cargo details or gate pass data.");
            }

            var newCargoDetails = await _repository.AddAsync(cargoOrderId, productId);
            return CreatedAtAction(nameof(GetCargoDetailsById), new { cargoDetailsId = newCargoDetails.CargoDetailsId }, newCargoDetails);
        }


    }
}