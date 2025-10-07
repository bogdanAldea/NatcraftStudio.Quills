using FluentValidation;

namespace NatcraftStudio.Core.SharedKernel.Core.DomainValidation;

public abstract class AbstractDomainValidation<TEntity> : AbstractValidator<TEntity>
{
    protected AbstractDomainValidation()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
    }
    
    public async Task ValidateDomainModelAsync(TEntity entity, CancellationToken cancellationToken)
    {
        var validationResult = await ValidateAsync(entity, cancellationToken);
        
        if (validationResult.IsValid)
            return;
        
        throw new DomainException(validationResult.Errors[0].ErrorMessage);
    } 
}