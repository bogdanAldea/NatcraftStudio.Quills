using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Library.Domain.Common;

namespace NatcraftStudio.Library.Domain.Libraries.Entities;

public class FolderItem : IEntity<FolderItemId>
{
    public FolderItemId Id { get; init; }

    public FolderId FolderId { get; private set; }
}