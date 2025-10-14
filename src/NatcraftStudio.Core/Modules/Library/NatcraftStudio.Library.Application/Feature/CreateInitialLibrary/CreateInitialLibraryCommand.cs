using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Library.Domain.Common;

namespace NatcraftStudio.Library.Application.Feature.CreateInitialLibrary;

public record CreateInitialLibraryCommand : IBaseCommand<Guid>
{
    public required Guid CampaignId { get; set; }
}