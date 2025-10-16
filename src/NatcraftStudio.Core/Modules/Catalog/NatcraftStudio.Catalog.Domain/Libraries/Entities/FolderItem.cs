using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Catalog.Domain.Libraries.Entities;

public class FolderItem : IEntity<FolderItemId>
{
    public FolderItemId Id { get; init; }

    public FolderId FolderId { get; private set; }
}