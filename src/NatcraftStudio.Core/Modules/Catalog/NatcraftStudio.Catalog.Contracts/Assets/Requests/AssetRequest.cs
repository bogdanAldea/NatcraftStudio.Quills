using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;

namespace NatcraftStudio.Catalog.Contracts.Assets.Requests;

public record AssetRequest
{
    public required string Name { get; init; }

    public IApplicationFile? PictureFile { get; init; }

    public required IReadOnlyCollection<string> Tags { get; init; }

    public required int Publication { get; init; }

    public required Guid LibraryId { get; init; }

    public required Guid AssetDefinitionId { get; init; }

    public required Guid AssetTemplateId { get; init; }
}