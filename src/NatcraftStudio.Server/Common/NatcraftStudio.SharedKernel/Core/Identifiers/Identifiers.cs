using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.SharedKernel.Core.Identifiers;

public record struct AccountId(Guid Value) : IGuidId;

public record struct CampaignId(Guid Value) : IGuidId;

public record struct IdentityId(string Value) : IStringId;

public record struct InviteId(Guid Value) : IGuidId;

public record struct RoleId(Guid Value) : IGuidId;

public record struct PictureId(Guid Value) : IGuidId;

public record struct PlayerId(Guid Value) : IGuidId;
public record struct SystemAppId(Guid Value) : IGuidId;