using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERMS.Core.Exceptions
{
    public  class NotFoundException : Exception
    {
        public string ErrorCode { get; }

        public NotFoundException(string message, string errorCode = "NOT_FOUND" ) : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}
