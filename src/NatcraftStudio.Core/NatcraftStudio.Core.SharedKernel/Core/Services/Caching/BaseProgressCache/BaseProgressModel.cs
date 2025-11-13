using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;

public abstract record BaseProgressModel<TStepCode> where TStepCode : Enum
{
    public required string SessionId { get; init; }
    
    public required TStepCode ValidatingStep { get; set; }
    
    public required TStepCode NextStep { get; set; }
    
    public required List<TStepCode> CompletedSteps { get; set; }
    
    public required List<IntVerbose> RequiredSteps { get; set; }
    
    public required bool IsComplete { get; set; }
}