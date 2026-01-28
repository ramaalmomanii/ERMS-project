using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERMS.Core.DTOs
{
    public class ApprovalActionDto
    {
        public int ActionByUserId { get; set; } // we will remove this property later and get it from the logged in user context
        public string? Comment { get; set; }
    }
}
