using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.System.Domain.__Common.Identifiers;

public record struct AccountId(Guid Value) : IGuidId;

public record struct UserIdentityId(string Value) : IStringId;