using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

public abstract record BaseProgressModel<TStepCode> where TStepCode : Enum
{
    public required string SessionId { get; init; }
    
    public required TStepCode ValidatingStep { get; set; }
    
    public required TStepCode NextStep { get; set; }
    
    public required List<EnumVerbose<TStepCode>> CompletedSteps { get; set; }
    
    public required List<EnumVerboseRequired<TStepCode>> RequiredSteps { get; set; }
    
    public required bool IsComplete { get; set; }
}