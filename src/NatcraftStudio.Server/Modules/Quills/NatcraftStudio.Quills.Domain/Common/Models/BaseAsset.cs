using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Enums;

namespace NatcraftStudio.Quills.Domain.Common.Models;

public abstract class BaseAsset : IFolderItem, IDocumentable
{
    private readonly List<BaseTag> _tags = new();
    
    public static EnumVerbose<PublicationSettingCode>[] PublicationCodes =
    [
        new() { Name = "Published", Value = PublicationSettingCode.Published },
        new() { Name = "Draft", Value = PublicationSettingCode.Draft },
    ];
    
    public AssetId AssetId { get; init; }
    
    public FolderItemId FolderItemId { get; init; }
    public DocumentableId DocumentableId { get; init; }
    
    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }
    
    public string PictureUrl { get; set; } = null!;
    
    public PublicationSettingCode Publication { get; init; }
    
    public IReadOnlyCollection<BaseTag> Tags => _tags;
}