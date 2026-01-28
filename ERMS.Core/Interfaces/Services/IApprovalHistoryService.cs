using ERMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERMS.Core.DTOs.ApprovalHistory;

namespace ERMS.Core.Interfaces.Services
{
    public interface IApprovalHistoryService
    {
        // crud + query

        Task<List<ViewApprovalHistoryDto>> GetByExpenseRequestIdAsync(int expenseRequestId);

        Task<ViewApprovalHistoryDto?> GetByIdAsync(int id);

        Task<int> CreateAsync(CreateApprovalHistoryDto dto);

        Task UpdateAsync(UpdateApprovalHistoryDto dto);

        Task DeleteAsync(int id);
    }
}
