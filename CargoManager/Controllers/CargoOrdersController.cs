using CargoManager.Models;
using CargoManager.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CargoManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin, employee, customer")]
    public class CargoOrdersController : ControllerBase
    {

        public readonly ICargoOrder _repository;
        public CargoOrdersController(ICargoOrder repository)
        {
            _repository = repository;
        }

        [HttpGet("{cargoOrderId}")]
        public async Task<ActionResult<CargoOrder>> GetById(int cargoOrderId)
        {
            var cargoOder = await _repository.GetByIdAsync(cargoOrderId);
            if (cargoOder == null)
            {
                return NotFound();
            }
            return Ok(cargoOder);
        }

        [HttpGet("AllOrders")]
        public async Task<ActionResult<IEnumerable<CargoOrder>>> GetAllOrders()
        {
            var cargoOrders = await _repository.GetAllAsync();
            if (!cargoOrders.Any())
            {
                return NotFound();
            }
            return Ok(cargoOrders);
        }

        [HttpGet("OrdersByCustomerId/{customerId}")]
        public async Task<ActionResult<CargoOrder>> OrdersByCustomerId(int customerId)
        {
            var cargoOrders = await _repository.GetOrdersByCustomerIdAsync(customerId);
            if (!cargoOrders.Any())
            {
                return NotFound();
            }
            return Ok(cargoOrders);
        }

        [HttpGet("OrdersByEmployeeId/{employeeId}")]
        public async Task<ActionResult<CargoOrder>> OrdersByEmployeeId(int employeeId)
        {
            var cargoOrders = await _repository.GetOrdersByEmployeeIdAsync(employeeId);
            if (!cargoOrders.Any())
            {
                return NotFound();
            }
            return Ok(cargoOrders);
        }

        [HttpPost("add-order-with-products")]
        public async Task<IActionResult> AddOrderWithProducts([FromBody] OrderRequestDto orderRequest)
        {
            if (orderRequest == null || orderRequest.Products == null || !orderRequest.Products.Any())
            {
                return BadRequest("Invalid order request.");
            }

            bool result = await _repository.AddOrderWithProductsAsync(
                orderRequest.EmployeeId,
                orderRequest.CustomerId,
                orderRequest.CargoTypeId,
                orderRequest.DestinationCityId,
                orderRequest.TotalPrice,
                orderRequest.Products
            );

            return result
                ? Ok(new { message = "Order added successfully." })
                : StatusCode(500, new { message = "Error adding order." });
        }

        //[HttpPut("{orderId}")]
        //public async Task<ActionResult> UpdateOrderStatus(int orderId)
        //{
        //    var result = await _repository.UpdateOrderStatusAsync(orderId);
        //    if (result==null)
        //    {
        //        return BadRequest("CargoOrder not found or update status failed");
        //    }
        //    return Ok();
        //}


        [HttpPut("updateGatePassIdInCargoOrder/{orderId}")]
        public async Task<ActionResult> updateGatePassIdInCargoOrder(int sourceGatePassId, int destinationGatePassId, int orderId)
        {
            var result = await _repository.updateGatePassIdInCargoOrder(sourceGatePassId, destinationGatePassId, orderId);
            if (result == null)
            {
                return BadRequest("CargoOrder not found or update status failed");
            }
            return Ok();
        }

        [HttpPut("UpdateOrderStatusAsync/{orderId}")]
        public async Task<ActionResult> UpdateOrderStatusAsync(int orderId)
        {
            var result = await _repository.UpdateOrderStatusAsync(orderId);
            if (result == false)
            {
                return BadRequest("CargoOrder not found or update status failed");
            }
            return Ok();
        }

        //[HttpPut("UpdateOrderStatusAsync/{orderId}")]
        //public async Task<ActionResult> UpdateOrderStatus(int orderId)
        //{
        //    var result = await _repository.UpdateOrderStatusAsync(orderId);
        //    if (result == null)
        //    {
        //        return BadRequest("CargoOrder not found or update status failed");
        //    }
        //    return Ok();
        //}


    }
}
