namespace NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

public abstract record BaseProgressModel<TStepCode>
{
    public required string SessionId { get; init; }
    
    public required TStepCode ValidatingStep { get; set; }
    
    public required TStepCode NextStep { get; set; }
    
    public required List<TStepCode> CompletedSteps { get; set; }
    
    public required bool IsComplete { get; set; }
}