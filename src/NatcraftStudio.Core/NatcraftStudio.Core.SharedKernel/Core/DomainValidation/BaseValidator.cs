using System.Text;
using FluentValidation;
using FluentValidation.Results;

namespace NatcraftStudio.Core.SharedKernel.Core.DomainValidation;

public abstract class BaseValidator<TEntity> : AbstractValidator<TEntity>
{
    protected BaseValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode  = CascadeMode.Stop;
    }
    
    public async Task ValidateDomainModelAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        if (entity is null)
            throw new DomainValidationException($"{typeof(TEntity).Name} instance is null.");

        ValidationResult validationResult = await ValidateAsync(entity, cancellationToken);

        if (validationResult.IsValid)
            return;
        
        var stringBuilder = new StringBuilder();
        foreach (var failure in validationResult.Errors)
        {
            stringBuilder.AppendLine($"{failure.PropertyName}: {failure.ErrorMessage}");
        }

        throw new DomainValidationException(
            stringBuilder.ToString().Trim(), 
            new ValidationException(validationResult.Errors));
    }
}