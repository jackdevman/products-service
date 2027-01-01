namespace Products.Application.Common
{
    public enum ErrorType { NotFound, Conflict, Validation }
    public record Error(ErrorType Type, string Message)
    {
        public static Error NotFound(string message) => new(ErrorType.NotFound, message);
        public static Error Conflict(string message) => new(ErrorType.Conflict, message);
        public static Error Validation(string message) => new(ErrorType.Validation, message);
    }
}
