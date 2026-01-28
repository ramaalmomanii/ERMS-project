using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERMS.Core.Entities;
using ERMS.Core.Enums;

namespace ERMS.Core.Entities
{
    public class ApprovalHistory
    {
        public int Id { get; set; }

        public int ExpenseRequestId { get; set; }

        public int ActionByUserId { get; set; }

        public ApprovalAction Action { get; set; }

        public string? Comment { get; set; }

        public DateTime ActionDate { get; set; } = DateTime.UtcNow;

        // Navigation
        public ExpenseRequest ExpenseRequest { get; set; } = null!;
        public User ActionByUser { get; set; } = null!;
    }
}
