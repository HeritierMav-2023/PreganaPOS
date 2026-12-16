using System;
using System.Collections.Generic;


namespace PreganaPOS.Application.Common.Exceptions
{
    public sealed class ValidationException : ApplicationException
    {
        public IReadOnlyDictionary<string, string[]> Errors { get; }

        public ValidationException(IReadOnlyDictionary<string, string[]> errors)
            : base("One or more validation errors occurred.")
        {
            Errors = errors;
        }
    }
}
