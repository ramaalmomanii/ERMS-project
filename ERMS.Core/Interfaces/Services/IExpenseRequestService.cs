using ERMS.Core.DTOs.ExpenseRequest;
using ERMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERMS.Core.Interfaces.Services
{
    public interface IExpenseRequestService
    {
        // crud 
        Task<List<ViewExpenseRequestDto>> GetAllAsync();

        Task<ViewExpenseRequestDto?> GetByIdAsync(int id);

        Task<int> CreateAsync(CreateExpenseRequestDto dto);

        Task<bool> UpdateAsync(UpdateExpenseRequestDto dto);

        Task DeleteAsync(int id);
    }
}
