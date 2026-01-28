using ERMS.Core.Interfaces.Services;
using ERMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERMS.Core.DTOs.Users;
using ERMS.Core.Entities;
using ERMS.Core.Exceptions;



namespace ERMS.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Implement IUserService methods here
        public async Task<List<ViewUserDto>> GetAllAsync()
        {
            return await _context.Users
                .Select(x => new ViewUserDto
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    Role = x.Role,
                    IsActive = x.IsActive,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();

        }

        public async Task<ViewUserDto?> GetByIdAsync(int id)
        {
            var user = await _context.Users
                .Where(x => x.Id == id)
                .Select(x => new ViewUserDto
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    Role = x.Role,
                    IsActive = x.IsActive,
                    CreatedAt = x.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (user == null)
                throw new NotFoundException(
                    "USER_NOT_FOUND",
                    $"User with id {id} was not found"
                );

            return user;
        }


        public async Task<ViewUserDto?> GetByEmailAsync(string email)
        {
          
            return await _context.Users
                .Where(x => x.Email == email)
                .Select(x => new ViewUserDto
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    Role = x.Role,
                    IsActive = x.IsActive,
                    CreatedAt = x.CreatedAt
                })
                .FirstOrDefaultAsync();

        }

        public async Task<int> CreateAsync(CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new BusinessException(
                    "EMAIL_REQUIRED",
                    "Email cannot be null or empty"
                );
            }

            var emailExists = await _context.Users
        .AnyAsync(x => x.Email == dto.Email);

            if (emailExists)
                throw new BusinessException(
                    "EMAIL_ALREADY_EXISTS",
                    "Email is already registered"
                );
            

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user.Id;
        }

        public async Task<bool> UpdateAsync(UpdateUserDto dto)
        {

            var user = await _context.Users.FindAsync(dto.Id);
            if (user == null)
                throw new NotFoundException(
                    "USER_NOT_FOUND",
                    $"User with id {dto.Id} was not found"
                );
            var emailTaken = await _context.Users
        .AnyAsync(x => x.Email == dto.Email && x.Id != dto.Id);

            if (emailTaken)
                throw new BusinessException("EMAIL_ALREADY_EXISTS", "New email is already taken by another user");

            user.FullName = dto.FullName;
            user.Role = dto.Role;
            user.IsActive = dto.IsActive;
            user.Email = dto.Email;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                throw new NotFoundException(
                    "USER_NOT_FOUND",
                    $"User with id {id} was not found"
                );

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }


    }
}
