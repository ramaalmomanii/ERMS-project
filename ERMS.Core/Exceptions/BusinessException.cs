using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERMS.Core.Exceptions
{
    public  class BusinessException : Exception
    {
        public string ErrorCode { get; }

        public BusinessException(string message, string errorCode) : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}



