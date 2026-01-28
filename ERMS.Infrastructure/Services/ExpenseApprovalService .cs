using ERMS.Core.DTOs.ApprovalHistory;
using ERMS.Core.Entities;
using ERMS.Core.Enums;
using ERMS.Core.Interfaces.Services;
using ERMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERMS.Infrastructure.Services
{
    public class ExpenseApprovalService: IExpenseApprovalService
    {
        readonly private ApplicationDbContext _context;
        readonly private IApprovalHistoryService _approvalHistoryService;
        public ExpenseApprovalService(
            ApplicationDbContext context,
            IApprovalHistoryService approvalHistoryService)

        {
            _context = context;
            _approvalHistoryService = approvalHistoryService;
        }

        public async Task ApproveAsync(int expenseRequestId, int managerId, string? comment)
        {
            var request = await _context.ExpenseRequests
                .FirstOrDefaultAsync(r => r.Id == expenseRequestId);

            if (request == null)
                throw new KeyNotFoundException("Expense request not found");

            if (request.Status != ExpenseStatus.Pending)
                throw new InvalidOperationException("Only pending requests can be approved");

            request.Status = ExpenseStatus.Approved;
            request.ActionDate = DateTime.UtcNow;

            await _approvalHistoryService.CreateAsync(new CreateApprovalHistoryDto
            {
                ExpenseRequestId = expenseRequestId,
                ActionByUserId = managerId,
                Action = ApprovalAction.Approved,
                Comment = comment
            });

            await _context.SaveChangesAsync();
        }


        public async Task RejectAsync(int expenseRequestId, int managerId, string? comment)
        {
            var request = await _context.ExpenseRequests
                .FirstOrDefaultAsync(r => r.Id == expenseRequestId);

            if (request == null)
                throw new KeyNotFoundException("Expense request not found");

            if (request.Status != ExpenseStatus.Pending)
                throw new InvalidOperationException("Only pending requests can be rejected");

            request.Status = ExpenseStatus.Rejected;
            request.ActionDate = DateTime.UtcNow;

            await _approvalHistoryService.CreateAsync(new CreateApprovalHistoryDto
            {
                ExpenseRequestId = expenseRequestId,
                ActionByUserId = managerId,
                Action = ApprovalAction.Rejected,
                Comment = comment
            });

            await _context.SaveChangesAsync();
        }


        public async Task MarkAsPaidAsync(int expenseRequestId, int financeUserId, string? comment)
        {
            var request = await _context.ExpenseRequests
                .FirstOrDefaultAsync(r => r.Id == expenseRequestId);

            if (request == null)
                throw new KeyNotFoundException("Expense request not found");

            if (request.Status != ExpenseStatus.Approved)
                throw new InvalidOperationException("Only approved requests can be marked as paid");

            request.Status = ExpenseStatus.Paid;
            request.ActionDate = DateTime.UtcNow;

            await _approvalHistoryService.CreateAsync(new CreateApprovalHistoryDto
            {
                ExpenseRequestId = expenseRequestId,
                ActionByUserId = financeUserId,
                Action = ApprovalAction.MarkedAsPaid,
                Comment = comment
            });

            await _context.SaveChangesAsync();
        }
    }
}
