using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.Exception
{
    public class ValidationException : System.Exception
    {
        public ValidationException() : base("Validation failed.")
        {
        }

        public ValidationException(string message) : base(message)
        {
        }
    }
}
