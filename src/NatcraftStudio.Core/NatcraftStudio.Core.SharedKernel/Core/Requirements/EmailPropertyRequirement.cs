namespace NatcraftStudio.Core.SharedKernel.Core.Requirements;

public class EmailPropertyRequirement
    : AbstractPropertyRequirement<EmailPropertyRequirement, string>
{
    public Requirement<string> EmailAddress { get; private set; } = new();

    public EmailPropertyRequirement AsEmailAddress(string errorMessage)
    {
        EmailAddress = new Requirement<string>()
            .WithErrorMessage(errorMessage);
        
        return this;
    }
}