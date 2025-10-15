using NatcraftStudio.Core.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Library.Application.Feature.Libraries.CreateInitialLibrary;

public record CreateInitialLibraryCommand : IBaseCommand<Guid>
{
    public required Guid CampaignId { get; set; }
}