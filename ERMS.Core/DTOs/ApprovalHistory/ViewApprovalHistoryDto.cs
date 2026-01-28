using ERMS.Core.Entities;
using ERMS.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERMS.Core.DTOs.ApprovalHistory
{
    public class ViewApprovalHistoryDto
    {
        public int Id { get; set; }

        public int ExpenseRequestId { get; set; }

        public int ActionByUserId { get; set; }

        public string? ActionByUserName { get; set; }

        public ApprovalAction Action { get; set; }

        public string? Comment { get; set; }

        public DateTime ActionDate { get; set; } = DateTime.UtcNow;

      
    }
}
