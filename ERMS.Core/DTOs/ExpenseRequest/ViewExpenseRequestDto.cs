using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERMS.Core.Enums;

namespace ERMS.Core.DTOs.ExpenseRequest
{
    public class ViewExpenseRequestDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public decimal Amount { get; set; }

        public ExpenseCategory Category { get; set; }

        public ExpenseStatus Status { get; set; }

        public string UserName { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public DateTime? ActionDate { get; set; }
    }

}
