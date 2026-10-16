using FluentValidation;
using MediatR;
using Unitra.SharedKernel.Results;

namespace Unitra.Application.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(x => x.ValidateAsync(context, cancellationToken)));

        var errors = validationResults
            .SelectMany(x => x.Errors)
            .Where(x => x is not null)
            .Select(x => $"{x.PropertyName}: {x.ErrorMessage}")
            .ToArray();

        if (errors.Length == 0)
            return await next(cancellationToken);

        var error = new Error("Validation.Failed", string.Join("; ", errors));

        var responseType = typeof(TResponse);

        if (responseType.IsGenericType &&
            responseType.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var valueType = responseType.GetGenericArguments()[0];
            var failureMethod = typeof(Result<>)
                .MakeGenericType(valueType)
                .GetMethod(nameof(Result<object>.Failure), [typeof(Error)]);

            return (TResponse)failureMethod!.Invoke(null, [error])!;
        }

        throw new ValidationException(string.Join("; ", errors));
    }
}