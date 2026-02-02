using CargoManager.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace CargoManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProduct _repository;
        public ProductController(IProduct repository)
        {
            _repository = repository;
        }

        [Authorize(Roles = "admin, employee, Customer")
        [HttpGet("GetProductById/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null || product.ProductId == 0)
            {
                return NotFound("Product not found");
            }
            return Ok(product);
        }

        [Authorize(Roles = "admin, employee, Customer")]
        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetProductsByOrderId(int orderId)
        {
            var products = await _repository.GetProductsByOrderIdAsync(orderId);
            if (products == null)
            {
                return NotFound("No products found for this order");
            }
            return Ok(products);
        }

        [Authorize(Roles = "admin, employee")]
        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct([FromBody] Product product)
        {
            if (product == null)
            {
                return BadRequest("Invalid product data");
            }

            var isAdded = await _repository.AddAsync(product);
            if (!isAdded)
            {
                return StatusCode(500, "Product could not be added");
            }

            return CreatedAtAction(nameof(GetProductById), new { id = product.ProductId }, product);
        }

        [Authorize(Roles = "admin, employee")]
        [HttpPut("UpdateProduct")]
        public async Task<IActionResult> UpdateProduct([FromBody] Product product)
        {
            if (product == null || product.ProductId == 0)
            {
                return BadRequest("Invalid product data");
            }
            var isUpdated = await _repository.UpdateAsync(product);
            if (!isUpdated)
            {
                return NotFound("Product not found");
            }
            return NoContent();
        }

        [Authorize(Roles = "admin, employee")]
        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var isDeleted = await _repository.DeleteAsync(id);
            if (!isDeleted)
            {
                return NotFound("Product not found");
            }
            return NoContent();
        }
    }
}
