using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERMS.Core.DTOs.ExpenseAttachment
{
    public class CreateExpenseAttachmentDto
    {
        public int ExpenseRequestId { get; set; }

        public string FilePath { get; set; } = null!;
    }
}
