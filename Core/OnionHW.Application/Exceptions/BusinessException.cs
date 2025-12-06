using System;

namespace OnionHW.Application.Exceptions
{

    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message)
        {
        }
    }
}


