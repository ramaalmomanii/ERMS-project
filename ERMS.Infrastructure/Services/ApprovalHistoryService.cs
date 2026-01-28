using ERMS.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERMS.Infrastructure.Data;
using ERMS.Core.DTOs.ApprovalHistory;
using ERMS.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERMS.Infrastructure.Services
{
    public class ApprovalHistoryService :IApprovalHistoryService
    {
        private readonly ApplicationDbContext _context;
        
        public ApprovalHistoryService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<int> CreateAsync(CreateApprovalHistoryDto dto)
        {
            var approvalHistory = new ApprovalHistory
            {
                ExpenseRequestId = dto.ExpenseRequestId,
                ActionByUserId = dto.ActionByUserId,
                Action = dto.Action,
                Comment = dto.Comment,
                ActionDate = DateTime.UtcNow
            };
            _context.ApprovalHistories.Add(approvalHistory);
            await _context.SaveChangesAsync();
            return approvalHistory.Id;
        }

        public async Task<List<ViewApprovalHistoryDto>> GetByExpenseRequestIdAsync(int expenseRequestId)
        {
            return await _context.ApprovalHistories
                .Where(h => h.ExpenseRequestId == expenseRequestId)
                .OrderByDescending(h => h.ActionDate)
                .Select(h => new ViewApprovalHistoryDto
                {
                    Id = h.Id,
                    ExpenseRequestId = h.ExpenseRequestId,
                    ActionByUserId = h.ActionByUserId,
                    Action = h.Action,
                    Comment = h.Comment,
                    ActionDate = h.ActionDate
                })
                .ToListAsync();
        }

        public async Task<ViewApprovalHistoryDto?> GetByIdAsync(int id)
        {
            return await _context.ApprovalHistories
                .Where(h => h.Id == id)
                .Select(h => new ViewApprovalHistoryDto
                {
                    Id = h.Id,
                    ExpenseRequestId = h.ExpenseRequestId,
                    ActionByUserId = h.ActionByUserId,
                    Action = h.Action,
                    Comment = h.Comment,
                    ActionDate = h.ActionDate
                })
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(UpdateApprovalHistoryDto dto)
        {
            var approvalHistory = await _context.ApprovalHistories.FindAsync(dto.Id);
            if (approvalHistory != null)
            {
                approvalHistory.Action = dto.Action;
                approvalHistory.Comment = dto.Comment;
                // Note: Typically, ActionDate would not be updated on an update operation.
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var approvalHistory = await _context.ApprovalHistories.FindAsync(id);
            if (approvalHistory != null)
            {
                _context.ApprovalHistories.Remove(approvalHistory);
                await _context.SaveChangesAsync();
            }
        }

    }


}

