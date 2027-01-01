using System.Diagnostics.CodeAnalysis;

namespace Products.Application.Common
{
    public class Result<T> : IFailable<Result<T>>
    {
        private readonly T? _value;

        private Result(T value)
        {
            _value = value;
            IsSuccess = true;
        }

        private Result(Error error) => Error = error;

        [MemberNotNullWhen(false, nameof(Error))]
        public bool IsSuccess { get; }
        public Error? Error { get; }
        public T Value => IsSuccess ? _value! : throw new InvalidOperationException("A failed result has no value.");
        public static Result<T> Failure(Error error) => new(error);
        public static implicit operator Result<T>(T value) => new(value);
        public static implicit operator Result<T>(Error error) => new(error);
    }
}
