using ERMS.API.Authorization.Policies;
using ERMS.Core.DTOs;
using ERMS.Core.DTOs.ExpenseRequest;
using ERMS.Core.Interfaces.Services;
using ERMS.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERMS.API.Controllers
{
    [Authorize(Policy = FinancePolicy.Name)]
    [ApiController]
    [Route("api/expense-approvals")]
    public class ExpenseApprovalsController :ControllerBase
    {
        private readonly IExpenseApprovalService _approvalService;

        public ExpenseApprovalsController(IExpenseApprovalService approvalService)
        {
            _approvalService = approvalService;
        }

        // manager 
        [HttpPost("{expenseRequestId:int}/approve")]
        public async Task<IActionResult> Approve(int expenseRequestId, [FromBody] ApprovalActionDto  dto )
        {
            await _approvalService.ApproveAsync(expenseRequestId,dto.ActionByUserId,dto.Comment);
            return NoContent();

        }
        // manager
        [HttpPost("{expenseRequestId:int}/reject")]
        public async Task<IActionResult> Reject(int expenseRequestId, [FromBody] ApprovalActionDto dto)
        {
           await _approvalService.RejectAsync(expenseRequestId,dto.ActionByUserId,dto.Comment);
              return NoContent();
        }

        // finance
        [HttpPost("{expenseRequestId:int}/pay")]
        public async Task<IActionResult> Pay(int expenseRequestId, [FromBody] ApprovalActionDto dto)
        {
           await _approvalService.MarkAsPaidAsync(expenseRequestId,dto.ActionByUserId,dto.Comment);
              return NoContent();
        }
    }
}
