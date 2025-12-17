using Microsoft.AspNetCore.Http;

namespace NatcraftStudio.Catalog.Endpoints.Assets.Requests;

public record AssetApiRequest
{
    public IFormFile? PictureFile { get; init; }

    public required string Name { get; init; }
    
    public required int Publication { get; init; }
    
    public required int AssetCode { get; init; }
    
    public required Guid LibraryId { get; init; }
    
    public required Guid AssetDefinitionId { get; init; }
    
    public required Guid AssetTemplateId { get; init; }

    public required IReadOnlyCollection<string> Tags { get; init; }
}