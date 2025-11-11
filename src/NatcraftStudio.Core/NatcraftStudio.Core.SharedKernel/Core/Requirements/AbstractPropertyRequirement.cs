namespace NatcraftStudio.Core.SharedKernel.Core.Requirements;

public class AbstractPropertyRequirement<TRequirement, TValue> 
    where TRequirement : AbstractPropertyRequirement<TRequirement, TValue>
{
    public TValue? Value { get; private set; }
    
    public Requirement<bool> IsRequired { get; private set; } = new();

    public Requirement<bool> IsDisabled { get; private set; } = new();

    public TRequirement WithValue(TValue value)
    {
        Value = value;
        return (TRequirement)this;
    }
    
    public TRequirement Optional()
    {
        IsRequired = new Requirement<bool>()
            .WithValue(false);
        
        return (TRequirement)this;
    }
    
    public TRequirement Required(string error)
    {
        IsRequired = new Requirement<bool>()
            .WithValue(true)
            .WithErrorMessage(error);
        
        return (TRequirement)this;
    }

    public TRequirement Disabled(bool isDisabled = true)
    {
        IsDisabled = new Requirement<bool>()
            .WithValue(isDisabled);
        
        return (TRequirement)this;
    }
}