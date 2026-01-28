using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERMS.Core.Exceptions
{
    public class ForbiddenException : Exception
    {
        public string ErrorCode { get; set; }

        public ForbiddenException( string message, string errorCode="FORBIDDEN" ) : base( message )
        {
            ErrorCode = errorCode;
        }
    }
}
