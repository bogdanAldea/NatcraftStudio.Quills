using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Map.Domain.Common;

public record struct AssetId(Guid Value) : IGuidId;

public record struct LocationId(Guid Value) : IGuidId;

public record struct MapId(Guid Value) : IGuidId;

public record struct PinId(Guid Value) : IGuidId;