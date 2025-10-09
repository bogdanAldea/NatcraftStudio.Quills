using NatcraftStudio.Campaign.Application.Contracts.Invites.Responses;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Campaign.Application.Features.Invites.GetInvitesOfUser;

public record GetInvitesOfUserQuery : IBaseCollectionQuery<InviteResponse>;