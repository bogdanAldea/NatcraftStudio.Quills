using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Player.Domain.Common;

public record struct CampaignId(Guid Value) : IGuidId;

public record struct CharacterId(Guid Value) : IGuidId;

public record struct PlayerId(Guid Value) : IGuidId;