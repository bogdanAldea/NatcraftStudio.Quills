using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Library.Domain.Common;

public record struct CampaignId(Guid Value) : IGuidId;

public record struct FolderId(Guid Value) : IGuidId;

public record struct FolderItemId(Guid Value) : IGuidId;

public record struct LibraryId(Guid Value) : IGuidId;

public record struct MemberId(Guid Value) : IGuidId;