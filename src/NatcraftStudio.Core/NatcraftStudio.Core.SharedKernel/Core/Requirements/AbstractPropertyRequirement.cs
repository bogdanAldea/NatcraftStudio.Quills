namespace NatcraftStudio.Core.SharedKernel.Core.Requirements;

public class AbstractPropertyRequirement<TRequirement, TValue> 
    where TRequirement : AbstractPropertyRequirement<TRequirement, TValue>
{
    public Requirement<bool> IsRequired { get; private set; } = new();

    public Requirement<bool> IsDisabled { get; private set; } = new();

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

public abstract class ControlRequirement<T>
{
    public string Kind { get; set; }
    public abstract T Value { get; set; }
    public bool IsRequired { get; set; }
    public string ErrorMessage { get; set; }
    public string ControlName { get; set; }
    public string ControlDescription { get; set; }
    public bool HasControlInfo { get; set; }
    public string ControlInfoMessage { get; set; }
    public bool AllowsOptions { get; set; }
    public List<string> Options { get; set; }
}

