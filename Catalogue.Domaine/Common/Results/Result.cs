using Catalogue.Domaine.Enums;
using System.Data;

namespace Catalogue.Domaine.Common.Results
{
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public Error Error { get; }

        protected Result(bool isSuccess, Error error)
        {
            if (isSuccess && error != Error.None() || !isSuccess && error == Error.None())
                throw new ArgumentException("Invalid error", nameof(error));

            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success() => new(true, Error.None());
        public static Result Fail(Error error) => new(false, error);

        public TOut Match<TOut>(Func<TOut> onSuccess, Func<Error, TOut> onFailure)
        {
            return IsSuccess ? onSuccess() : onFailure(Error);
        }
    }

    public class Result<T> : Result
    {
        public T? Value { get; }

        private Result(bool isSuccess, T? value, Error error) : base(isSuccess, error)
        {
            Value = value;
        }

        public static Result<T> Success(T value) => new(true, value, Error.None());
        public static new Result<T> Fail(Error error) => new(false, default, error);

        // This method is a boundary adapter between Domaine / Application layers and HTTP endpoints 
        // so we can wrap the erros in problem details etc ...
        public TOut Match<TOut>(Func<T, TOut> onSuccess, Func<Error, TOut> onFailure)
        {
            return IsSuccess ? onSuccess(Value!) : onFailure(Error);
        }
    }

}

public record Error(string Code, string Message, ErrorType Type)
{
    public static Error None() => new(string.Empty, string.Empty, ErrorType.Validation);
}