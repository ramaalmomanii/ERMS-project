using ERMS.Core.DTOs;
using ERMS.Core.DTOs.ExpenseAttachment;
using ERMS.Core.DTOs.ExpenseRequest;
using ERMS.Core.Interfaces.Services;
using ERMS.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
namespace ERMS.API.Controllers
{
    [ApiController]
    [Route("api/expense-attachments")]
    public class ExpenseAttachmentsController : ControllerBase
    {
        private readonly IExpenseAttachmentService _attachmentService;

        public ExpenseAttachmentsController(IExpenseAttachmentService attachmentService)
        {
            _attachmentService = attachmentService;
        }

        // GET: api/expense-attachments/request/5
        [HttpGet("request/{expenseRequestId:int}")]
        public async Task<IActionResult> GetByExpenseRequestId(int expenseRequestId)
        {
            var attachments = await _attachmentService
                .GetByExpenseRequestIdAsync(expenseRequestId);

            return Ok(attachments);
        }

        // POST: api/expense-attachments
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateExpenseAttachmentDto dto)
        {
            var id = await _attachmentService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetByExpenseRequestId),
                new { expenseRequestId = dto.ExpenseRequestId },
                id
            );
        }

        // DELETE: api/expense-attachments/10
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _attachmentService.DeleteAsync(id);
            return NoContent();
        }

    }
}
