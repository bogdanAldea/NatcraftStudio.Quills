using FluentValidation;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Campaign.Domain.Campaigns.Validators.Validation.RuleFailureMessages;
using NatcraftStudio.Campaign.Domain.Invites.Entities;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;

namespace NatcraftStudio.Campaign.Domain.Invites.Validators;

public class InviteValidator : AbstractDomainValidation<Invite>
{
    public InviteValidator ValidateForStatusChange()
    {
        RuleFor(invite => invite.StatusCode)
            .Equal(InviteStatusCode.Accepted)
                .When(invite => invite.StatusCode == InviteStatusCode.Pending)
                .WithMessage(RuleFailureMessages.InviteStatusCodeForAcceptedInvalid)
            .Equal(InviteStatusCode.Declined)
                .When(invite => invite.StatusCode == InviteStatusCode.Pending)
                .WithMessage(RuleFailureMessages.InviteStatusCodeForDeclinedInvalid)
            .Equal(InviteStatusCode.Retracted)
                .When(invite => invite.StatusCode == InviteStatusCode.Pending)
                .WithMessage(RuleFailureMessages.InviteStatusCodeForRetractedInvalid)
            .Equal(InviteStatusCode.Pending)
                .When(invite => new List<InviteStatusCode>() { InviteStatusCode.Declined, InviteStatusCode.Retracted}.Contains(invite.StatusCode))
                .WithMessage(RuleFailureMessages.InviteStatusCodeForPendingInvalid);
        
        return this;
    }
}