using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Invites.Requests;

namespace NatcraftStudio.Game.Contracts.Invites.Services;

public interface IInvitesService
{
    Task<Result<Guid>> AcceptInviteAsync(InviteStatusChangeRequest request, CancellationToken cancellationToken);
    Task<Result<Guid>> DeclineInviteAsync(InviteStatusChangeRequest request, CancellationToken cancellationToken);
    Task<Result<Guid>> RetractInviteAsync(InviteStatusChangeRequest request, CancellationToken cancellationToken);
    Task<Result<Guid>> ResendInviteAsync(InviteStatusChangeRequest request, CancellationToken cancellationToken);
    Task<Result<Guid>> SendInviteAsync(SendInviteRequest request, CancellationToken cancellationToken);
}