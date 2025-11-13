using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.BuildModels;
using NatcraftStudio.Game.Domain.Campaigns.Enums;
using NatcraftStudio.Game.Domain.Campaigns.Events;
using NatcraftStudio.Game.Domain.Campaigns.ValueObjects;
using NatcraftStudio.Game.Domain.Stories.Entities;

namespace NatcraftStudio.Game.Domain.Campaigns.Entities;

public class Campaign : AggregateRoot, IEntity<CampaignId>
{
    private readonly List<Member> _members = new();
    private readonly List<Invite> _invites = new();
    private readonly List<CampaignTag> _tags = new();

    public static VerboseRequired<CampaignCreationStepCode>[] CreationStepCodes =>
    [
        new VerboseRequired<CampaignCreationStepCode>() { Name = "Profile", Value = CampaignCreationStepCode.Profile, IsRequired = true },
        new VerboseRequired<CampaignCreationStepCode>() { Name = "Picture", Value = CampaignCreationStepCode.Picture, IsRequired = true },
        new VerboseRequired<CampaignCreationStepCode>() { Name = "None", Value = CampaignCreationStepCode.None, IsRequired = true },
    ];

    public static EnumVerbose<ModeCode>[] ModeCodes =>
    [
        new EnumVerbose<ModeCode>() { Name = "Campaign Mode", Value = ModeCode.CampaignMode },
        new EnumVerbose<ModeCode>() { Name = "Singleplayer Mode", Value = ModeCode.SingleplayerMode },
        new EnumVerbose<ModeCode>() { Name = "Multiplayer Mode", Value = ModeCode.MultiplayerMode },
    ];

    public static EnumVerbose<PublicationCode>[] PublicationCodes =>
    [
        new EnumVerbose<PublicationCode>() { Name = "To Draft", Value = PublicationCode.ToDraft },
        new EnumVerbose<PublicationCode>() { Name = "To Published", Value = PublicationCode.ToPublished }
    ];

    public static EnumVerbose<ActivityCode>[] ActivityCodes =>
    [
        new EnumVerbose<ActivityCode>() { Name = "In Progress", Value = ActivityCode.InProgress },
        new EnumVerbose<ActivityCode>() { Name = "Completed", Value = ActivityCode.Completed },
        new EnumVerbose<ActivityCode>() { Name = "Cancelled", Value = ActivityCode.Cancelled },
        new EnumVerbose<ActivityCode>() { Name = "Deleted", Value = ActivityCode.Deleted },
    ];
    
    public IReadOnlyCollection<Member> Members => _members;

    public IReadOnlyCollection<Invite> Invites => _invites;

    public IReadOnlyCollection<CampaignTag> Tags => _tags;

    public CampaignId Id { get; init; }
    
    public string Title { get; private set; } = null!;
    
    public string? Synopsis { get; private set; }
    
    public string PictureUrl { get; private set; } = null!;

    public ActivityCode Activity { get; private set; }

    public PublicationCode Publication { get; private set; }

    public ModeCode Mode { get; private set; }

    public static Campaign Create(CampaignBuildModel model)
    {
        var newCampaign = new Campaign
        {
            Id = new CampaignId(Guid.NewGuid()),
            PictureUrl = model.PictureUrl,
            Title = model.Title,
            Synopsis = model.Synopsis,
            Mode = model.Mode,
            Publication = model.Publication,
            Activity = ActivityCode.InProgress,
        };

        var tags = model.Tags
            .Select(value => new CampaignTag { OwnerId = newCampaign.Id, Value = value });
        
        newCampaign._tags.AddRange(tags);
        
        newCampaign.AddDomainEvent(new CampaignCreatedEvent
        {
            EventId = DomainEventIds.CampaignCreatedId,
            OccurredOn = DateTime.Now,
            CampaignId = newCampaign.Id
        });
        
        return newCampaign;
    }

    public Campaign Update(CampaignBuildModel model)
    {
        if (Publication == PublicationCode.ToPublished && model.Publication == PublicationCode.ToDraft)
            throw new DomainInvariantException("A campaign that has already been published cannot be changed to Draft.");
        
        var tags = model.Tags
            .Select(value => new CampaignTag { OwnerId = Id, Value = value });
        
        PictureUrl = model.PictureUrl;
        Title = model.Title;
        Synopsis = model.Synopsis;
        Mode = model.Mode;
        Publication = model.Publication;
        
        _tags.Clear();
        _tags.AddRange(tags);
        
        return this;
    }

    public Campaign ChangeActivityStatus(ActivityCode activity)
    {
        if (activity == ActivityCode.Deleted)
            throw new DomainInvariantException("Cannot change activity status to Deleted.");
        
        Activity = activity;
        return this;
    }

    public Campaign SoftDelete()
    {
        Activity = ActivityCode.Deleted;
        return this;
    }

    public Member AddGameMasterMemberAsync(MemberBuildModel model)
    {
        if (_members.Any(m => string.Equals(m.EmailAddress, model.EmailAddress, StringComparison.OrdinalIgnoreCase)))
            throw new DomainInvariantException($"A member with the email address '{model.EmailAddress}' already exists in this campaign.");
        
        if (model.MemberRoleCode == MemberRoleCode.GameMaster && _members.Any(member => member.Role == MemberRoleCode.GameMaster))
            throw new DomainInvariantException("This campaign already has a Game Master.");
        
        var gameMasterMember = Member.CreateAsync(model);
        
        _members.Add(gameMasterMember);
        
        return gameMasterMember;
    }
    
    public Member AddPlayerMemberAsync(MemberBuildModel model)
    {
        if (_members.Any(member => string.Equals(member.EmailAddress, model.EmailAddress, StringComparison.OrdinalIgnoreCase)))
            throw new DomainInvariantException(
                $"A member with the email address '{model.EmailAddress}' already exists in this campaign.");
       
        var playerMember = Member.CreateAsync(model);
        
        _members.Add(playerMember);
        
        return playerMember;
    }

    public Invite SendInviteForUser(InviteBuildModel model)
    {
        if (Mode == ModeCode.SingleplayerMode)
        {
            throw new DomainInvariantException("You cannot send an invite for this campaign that is a Singleplayer mode.");
        }

        if (Mode == ModeCode.MultiplayerMode
            && (model.MemberRoleCode == MemberRoleCode.GameMaster ||
                model.MemberRoleCode == MemberRoleCode.CoGameMaster))
        {
            throw new DomainInvariantException("Multiplayer Campaigns cannot have Game Masters.");
        }
        
        var invite = Invite.Create(model);
        _invites.Add(invite);
        
        return invite;
    }

    public Invite AcceptInvite(InviteId inviteId)
    {
        var inviteToAccept = _invites.Single(invite => invite.Id == inviteId);
        inviteToAccept.Accept();
        
        return inviteToAccept;
    }

    public Invite DeclineInvite(InviteId inviteId)
    {
        var inviteToAccept = _invites.Single(invite => invite.Id == inviteId);
        inviteToAccept.Decline();
        
        return inviteToAccept;
    }
    
    public Invite RetractInvite(InviteId inviteId)
    {
        var inviteToAccept = _invites.Single(invite => invite.Id == inviteId);
        inviteToAccept.Retract();
        
        return inviteToAccept;
    }
    
    public Invite ResendInvite(InviteId inviteId)
    {
        var inviteToAccept = _invites.Single(invite => invite.Id == inviteId);
        inviteToAccept.Resend();
        
        return inviteToAccept;
    }
}