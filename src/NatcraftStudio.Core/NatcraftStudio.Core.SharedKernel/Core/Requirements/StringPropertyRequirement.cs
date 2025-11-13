namespace NatcraftStudio.Core.SharedKernel.Core.Requirements;

public class StringPropertyRequirement 
    : AbstractPropertyRequirement<StringPropertyRequirement, string>
{
    public Requirement<int> MinimumLength { get; private set; } = new();

    public Requirement<int> MaximumLength { get; private set; } = new();
    
    public Requirement<string> EmailAddress { get; private set; } = new();

    public StringPropertyRequirement WithMinimumLength(int length, string error)
    {
        MinimumLength = new Requirement<int>()
            .WithValue(length)
            .WithErrorMessage(error);
        
        return this;
    }
    
    public StringPropertyRequirement WithMaximumLength(int length, string errorMessage)
    {
        MaximumLength = new Requirement<int>()
            .WithValue(length)
            .WithErrorMessage(errorMessage);
        
        return this;
    }

    public StringPropertyRequirement AsEmailAddress(string errorMessage)
    {
        EmailAddress = new Requirement<string>()
            .WithErrorMessage(errorMessage);
        
        return this;
    }
}