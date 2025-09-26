using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Campaign.Domain.Identifiers;

public record struct CampaignId(Guid Value) : IGuidId;

public record struct InviteId(Guid Value) : IGuidId;

public record struct MemberId(Guid Value) : IGuidId;