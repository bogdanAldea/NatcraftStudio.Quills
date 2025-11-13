using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Game.Domain.__Common.Identifiers;

public record struct CampaignId(Guid Value) : IGuidId;

public record struct InviteId(Guid Value) : IGuidId;

public record struct MemberId(Guid Value) : IGuidId;

public record struct CharacterId(Guid Value) : IGuidId;

public record struct PlayerId(Guid Value) : IGuidId;

public record struct ElementId(Guid Value) : IGuidId;

public record struct EdgeId(Guid Value) : IGuidId;

public record struct StoryId(Guid Value) : IGuidId;

public record struct UserIdentityId(string Value) : IStringId;