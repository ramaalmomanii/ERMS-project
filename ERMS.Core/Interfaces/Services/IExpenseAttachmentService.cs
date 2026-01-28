using ERMS.Core.DTOs.ExpenseAttachment;
using ERMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERMS.Core.Interfaces.Services
{
    public interface IExpenseAttachmentService
    {
        Task<List<ViewExpenseAttachmentDto>> GetByExpenseRequestIdAsync(int expenseRequestId);

        Task<int> CreateAsync(CreateExpenseAttachmentDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
