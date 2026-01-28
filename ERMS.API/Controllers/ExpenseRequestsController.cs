using ERMS.API.Authorization.Policies;
using ERMS.Core.DTOs;
using ERMS.Core.DTOs.ExpenseRequest;
using ERMS.Core.Interfaces.Services;
using ERMS.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERMS.API.Controllers
{
    [ApiController]
    [Route("api/expense-requests")]
    public class ExpenseRequestsController : ControllerBase
    {
        private readonly IExpenseRequestService _service;

        public ExpenseRequestsController(IExpenseRequestService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result= await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if(result==null)
                return NotFound();
            return Ok(result);
        }

        [Authorize(Policy = EmployeePolicy.Name)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateExpenseRequestDto dto)
        {
            var id = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = id }, null);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateExpenseRequestDto dto)
        {
            if (id != dto.Id)
                return BadRequest("Id mismatch");

            var updated = await _service.UpdateAsync(dto);
            if (!updated)
                return BadRequest("Cannot update this request");

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
