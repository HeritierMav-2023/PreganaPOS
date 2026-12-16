using System;
using System.Collections.Generic;


namespace PreganaPOS.Application.Common.Exceptions
{
    public sealed class NotFoundException : ApplicationException
    {
        public NotFoundException(string resourceName, object key)
            : base($"{resourceName} with identifier '{key}' was not found.")
        {
        }
    }
}
