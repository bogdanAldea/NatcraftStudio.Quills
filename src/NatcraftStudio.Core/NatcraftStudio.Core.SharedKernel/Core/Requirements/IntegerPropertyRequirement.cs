namespace NatcraftStudio.Core.SharedKernel.Core.Requirements;

public class IntegerPropertyRequirement 
    : AbstractPropertyRequirement<IntegerPropertyRequirement, int>
{
    public Requirement<int> Min { get; private set; } = new();

    public Requirement<int> Max { get; private set; } = new();
    
    public IntegerPropertyRequirement WithMinimum(int min, string error)
    {
        Min = new Requirement<int>()
            .WithValue(min)
            .WithErrorMessage(error);
        
        return this;
    }
    
    public IntegerPropertyRequirement WithMaximum(int max, string error)
    {
        Min = new Requirement<int>()
            .WithValue(max)
            .WithErrorMessage(error);
        
        return this;
    }
}