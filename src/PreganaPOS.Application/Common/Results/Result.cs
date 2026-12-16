using System;
using System.Collections.Generic;


namespace PreganaPOS.Application.Common.Results
{
    /// <summary>
    /// Represents the outcome of an operation, indicating success or failure.
    /// </summary>
    /// <remarks>Use the Success and Failure methods to create instances of Result.</remarks>
    public class Result
    {
        public bool IsSuccess { get; }
        public string? Error { get; }

        protected Result(bool isSuccess, string? error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success() => new(true, null);
        public static Result Failure(string error) => new(false, error);
    }

    /// <summary>
    /// //  Represents the outcome of an operation that returns a value, indicating success or failure.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public sealed class Result<T> : Result
    {
        public T? Value { get; }

        private Result(bool isSuccess, T? value, string? error)
            : base(isSuccess, error)
        {
            Value = value;
        }

        public static Result<T> Success(T value) => new(true, value, null);
        public static new Result<T> Failure(string error) => new(false, default, error);
    }
}
