using ERMS.Core.DTOs.Users;
using ERMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERMS.Core.Interfaces.Services
{
    public interface IUserService
    {
        Task<List<ViewUserDto>> GetAllAsync();

        Task<ViewUserDto?> GetByIdAsync(int id);

        Task<ViewUserDto?> GetByEmailAsync(string email);

        Task<int> CreateAsync(CreateUserDto dto);

        Task<bool> UpdateAsync(UpdateUserDto dto);

        Task<bool> DeleteAsync(int id);
    }

}
