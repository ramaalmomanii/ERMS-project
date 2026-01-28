using ERMS.Core.DTOs.ExpenseRequest;
using ERMS.Core.DTOs.Users;
using ERMS.Core.Entities;
using ERMS.Core.Enums;
using ERMS.Core.Exceptions;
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
    public class ExpenseRequestService : IExpenseRequestService
    {
        private readonly ApplicationDbContext _context;

        public ExpenseRequestService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ViewExpenseRequestDto>> GetAllAsync()
        {
            return await _context.ExpenseRequests
                .Include(x => x.User)
                .Select(x => new ViewExpenseRequestDto
                {
                    Id = x.Id,
                    Amount = x.Amount,
                    Title= x.Title,
                    Description = x.Description,
                    Category = x.Category,
                    Status = x.Status,
                    UserName = x.User.FullName,
                    CreatedAt = x.CreatedAt,
                    ActionDate = x.ActionDate
                    
                })
                .ToListAsync();
        }
        public async Task<ViewExpenseRequestDto?> GetByIdAsync(int id)
        {
            var request = await _context.ExpenseRequests
                .Include(x => x.User)
                .Where(x => x.Id == id)
                .Select(x => new ViewExpenseRequestDto
                {
                    Id = x.Id,
                    Amount = x.Amount,
                    Title = x.Title,
                    Description = x.Description,
                    Category = x.Category,
                    Status = x.Status,
                    UserName = x.User.FullName,
                    CreatedAt = x.CreatedAt,
                    ActionDate = x.ActionDate
                })
                .FirstOrDefaultAsync();
            if (request == null)
            {
                throw new NotFoundException(
                    "REQUEST_NOT_FOUND", $"Request with id {id} was not found");

            }
            return request;
        }


        public async Task<int> CreateAsync(CreateExpenseRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                throw new BusinessException(
                    "TIILE_REQUIRED",
                    "Title cannot be null or empty"
                );
            }
            if (dto.Amount <= 0)
            {
                throw new BusinessException(
                    "Amount_Must_be_greater_than_0", "Amount Must be > 0");
            }
            var request = new ExpenseRequest
            {
                Amount = dto.Amount,
                Title = dto.Title,
                Description = dto.Description,
                Category = dto.Category,
                UserId = dto.UserId,
                Status = ExpenseStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.ExpenseRequests.Add(request);
            await _context.SaveChangesAsync();

            return request.Id;
        }

        public async Task<bool> UpdateAsync(UpdateExpenseRequestDto dto)
        {
            var request = await _context.ExpenseRequests.FindAsync(dto.Id);

            if (request == null)
                throw new KeyNotFoundException("Expense request not found");

            if (request.Status != ExpenseStatus.Pending)
                throw new InvalidOperationException("Only pending requests can be updated");


            request.Title = dto.Title;
            request.Amount = dto.Amount;
            request.Description = dto.Description;
            request.Category = dto.Category;

            if (dto.Amount <= 0)
            {
                throw new BusinessException(
                    "Amount_Must_be_greater_than_0", "Amount Must be > 0");
            }

            await _context.SaveChangesAsync();
            return true;
        }

        // edit: soft delete method
        public async Task DeleteAsync(int id)
        {
            var deletereq = await _context.ExpenseRequests.FindAsync(id);
            if (deletereq == null)
                throw new NotFoundException(
                    "Request_NOT_FOUND",
                    $"Request with id {id} was not found"
                );
            if (deletereq != null)
            {
                _context.ExpenseRequests.Remove(deletereq);
                await _context.SaveChangesAsync();
            }

        }


    }
}
