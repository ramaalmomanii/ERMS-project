using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERMS.Core.Entities
{
    public class ExpenseAttachment
    {
        public int Id { get; set; }

        public int ExpenseRequestId { get; set; }

        public string FilePath { get; set; } = null!;

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ExpenseRequest ExpenseRequest { get; set; } = null!;
    }
}
