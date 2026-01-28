using ERMS.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERMS.Core.DTOs.ExpenseAttachment;
using ERMS.Core.Entities;
using ERMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERMS.Infrastructure.Services
{
    public class ExpenseAttachmentService : IExpenseAttachmentService
    {
        private readonly ApplicationDbContext _context;


        public ExpenseAttachmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(CreateExpenseAttachmentDto dto)
        {
            var attachment = new ExpenseAttachment
            {
                ExpenseRequestId = dto.ExpenseRequestId,
                FilePath = dto.FilePath,
            };

            _context.ExpenseAttachments.Add(attachment);
            await _context.SaveChangesAsync();

            return attachment.Id;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var attachment = await _context.ExpenseAttachments.FindAsync(id);
            if (attachment == null)
                return false;

            _context.ExpenseAttachments.Remove(attachment);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<ViewExpenseAttachmentDto>> GetByExpenseRequestIdAsync(int expenseRequestId)
        {
            return await _context.ExpenseAttachments
                .Where(x => x.ExpenseRequestId == expenseRequestId)
                .Select(x => new ViewExpenseAttachmentDto
                {
                    Id = x.Id,
                    FilePath = x.FilePath,
                    UploadedAt = x.UploadedAt,
                    ExpenseRequestId = x.ExpenseRequestId
                })
                .ToListAsync();
        }
    


}
}
