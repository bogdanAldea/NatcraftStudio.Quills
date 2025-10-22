using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Catalog.Domain.__Common;

public record struct AssetId(Guid Value) : IGuidId;

public record struct AssetDefinitionId(Guid Value) : IGuidId;

public record struct AssetPropertyId(Guid Value) : IGuidId;

public record struct AssetTemplateId(Guid Value) : IGuidId;

public record struct CampaignId(Guid Value) : IGuidId;

public record struct FolderId(Guid Value) : IGuidId;

public record struct FolderItemId(Guid Value) : IGuidId;

public record struct LibraryId(Guid Value) : IGuidId;

public record struct MemberId(Guid Value) : IGuidId;

public record struct PropertyDefinitionId(Guid Value) : IGuidId;