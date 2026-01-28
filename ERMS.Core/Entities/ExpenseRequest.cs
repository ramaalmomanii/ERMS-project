using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERMS.Core.Enums;

namespace ERMS.Core.Entities
{
    public class ExpenseRequest
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public ExpenseCategory Category { get; set; }

        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public decimal Amount { get; set; }

        public DateTime? ActionDate { get; set; }

        public ExpenseStatus Status { get; set; } = ExpenseStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User User { get; set; } = null!;
        public ICollection<ExpenseAttachment> Attachments { get; set; } = new List<ExpenseAttachment>();
        public ICollection<ApprovalHistory> ApprovalHistories { get; set; } = new List<ApprovalHistory>();
    }

}
