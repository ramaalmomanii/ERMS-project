using ERMS.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERMS.Core.DTOs.Users
{
    public class UpdateUserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
        public string Email { get; set; } = null!;
    }
}
