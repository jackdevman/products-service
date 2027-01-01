using FluentValidation;
using MediatR;

namespace Products.Application.Common
{
    public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
        where TResponse : IFailable<TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            foreach (var validator in validators)
            {
                var validation = await validator.ValidateAsync(request, cancellationToken);

                if (!validation.IsValid)
                {
                    var message = string.Join(" ", validation.Errors.Select(e => e.ErrorMessage));
                    return TResponse.Failure(Error.Validation(message));
                }
            }

            return await next();
        }
    }
}
