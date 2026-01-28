using ERMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERMS.Core.Interfaces.Services
{
    public interface IExpenseApprovalService
    {
        // role + status + add approvalhistory
        Task ApproveAsync(int expenseRequestId, int managerId, string? comment);

        Task RejectAsync(int expenseRequestId, int managerId, string? comment);

        Task MarkAsPaidAsync(int expenseRequestId, int financeUserId, string? comment);

    }
}
