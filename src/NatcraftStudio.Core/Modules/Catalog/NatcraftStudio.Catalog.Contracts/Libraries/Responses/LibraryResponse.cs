using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Contracts.Libraries.Responses;

public record LibraryResponse
{
    public required Guid Id { get; init; }
    public required Guid CampaignId { get; init; }
    public required string Name { get; init; }
    public required IntVerbose Publication { get; init; }
    public required IntVerbose Activity { get; init; }
}

public record LibraryPermissionResponse
{
    public required Guid LibraryId { get; init; }
    public required Guid MemberId { get; init; }
    public required IntVerbose PermissionCode { get; init; }
}