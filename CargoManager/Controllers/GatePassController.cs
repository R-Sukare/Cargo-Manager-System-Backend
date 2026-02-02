using CargoManager.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CargoManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GatePassController : ControllerBase
    {
        private readonly IGatePass _repository;
        public GatePassController(IGatePass repository)
        {
            _repository = repository;
        }

        [Authorize(Roles = "admin, employee")]
        [HttpGet("get-gatepass-id/{gatePassId}")]
        public async Task<ActionResult<GatePass>> GetGatePassById(int gatePassId)
        {
            var gatePass = await _repository.GetByIdAsync(gatePassId);
            if (gatePass == null)
            {
                return NotFound("GatePass not found.");
            }
            return Ok(gatePass);
        }

        [Authorize(Roles = "admin, employee")]
        [HttpGet("order/{orderId}")]
        public async Task<ActionResult<IEnumerable<GatePass>>> GetGatePassesByOrderId(int orderId)
        {
            var gatePasses = await _repository.GetGatePassesByOrderIdAsync(orderId);
            if (!gatePasses.Any())
            {
                return NotFound("No GatePasses found for the given Order ID.");
            }
            return Ok(gatePasses);
        }

        [Authorize(Roles = "admin, employee")]
        [HttpPost]
        public async Task<ActionResult<GatePass>> AddGatePass([FromBody] GatePass gatePass)
        {
            var result = await _repository.AddAsync(gatePass);
            if (!result)
            {
                return BadRequest("Could not add GatePass.");
            }
            return CreatedAtAction(nameof(GetGatePassById), new { gatePassId = gatePass.GatePassId }, gatePass);
        }

        [Authorize(Roles = "admin, employee")]
        [HttpPut("{gatePassId}/mark-in")]
        public async Task<IActionResult> MarkGatePassIn(int gatePassId)
        {
            var result = await _repository.MarkGatePassInAsync(gatePassId);
            if (!result)
            {
                return BadRequest("Failed to update GatePass.");
            }
            return Ok(new { message = "GatePass successfully marked as IN." });
        }

        [Authorize(Roles = "admin, employee")]
        [HttpPut("{gatePassId}/mark-out")]
        public async Task<IActionResult> MarkGatePassOut(int gatePassId)
        {
            var result = await _repository.MarkGatePassOutAsync(gatePassId);
            if (!result)
            {
                return BadRequest("Failed to update GatePass.");
            }
            return Ok(new { message = "GatePass successfully marked as OUT." });
        }

    }
}