using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Assets.Domain.Common;

public record struct AssetId(Guid Value) : IGuidId;

public record struct AssetDefinitionId(Guid Value) : IGuidId;

public record struct CampaignId(Guid Value) : IGuidId;

public record struct LibraryId(Guid Value) : IGuidId;

public record struct PropertyDefinitionId(Guid Value) : IGuidId;
