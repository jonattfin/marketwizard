using FluentValidation;
using MarketWizard.Contracts.Exceptions;
using MediatR;

namespace MarketWizard.Application.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(new ValidationContext<TRequest>(request), cancellationToken);
            var failure = result.Errors.FirstOrDefault();
            if (failure is not null)
                throw new ApplicationErrorException(failure.ErrorMessage, "BAD_USER_INPUT");
        }

        return await next();
    }
}