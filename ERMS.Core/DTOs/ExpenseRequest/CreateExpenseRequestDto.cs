using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERMS.Core.Enums;

namespace ERMS.Core.DTOs.ExpenseRequest
{
    public class CreateExpenseRequestDto
    {
        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public decimal Amount { get; set; }

        public ExpenseCategory Category { get; set; }

        public int UserId { get; set; }
    }
}
