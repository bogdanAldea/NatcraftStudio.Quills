using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.BuildModels;
using NatcraftStudio.Game.Domain.Campaigns.Enums;
using NatcraftStudio.Game.Domain.Campaigns.Events;

namespace NatcraftStudio.Game.Domain.Campaigns.Entities;

public class Campaign : AggregateRoot, IEntity<CampaignId>
{
    private readonly List<Member> _members = new();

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

    public CampaignId Id { get; init; }

    public IReadOnlyCollection<Member> Members => _members;
    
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
            throw new DomainValidationException("A campaign that has already been published cannot be changed to Draft.");
        
        PictureUrl = model.PictureUrl;
        Title = model.Title;
        Synopsis = model.Synopsis;
        Mode = model.Mode;
        Publication = model.Publication;
        
        return this;
    }

    public Member AddGameMasterMemberAsync(string emailAddress, MemberRoleCode memberRoleCode, UserIdentityId userIdentityId)
    {
        if (_members.Any(m => string.Equals(m.EmailAddress, emailAddress, StringComparison.OrdinalIgnoreCase)))
            throw new DomainValidationException($"A member with the email address '{emailAddress}' already exists in this campaign.");
        
        if (memberRoleCode == MemberRoleCode.GameMaster && _members.Any(member => member.Role == MemberRoleCode.GameMaster))
            throw new DomainValidationException("This campaign already has a Game Master.");
        
        var gameMasterMember = Member.CreateGameMasterMember(Id, userIdentityId, memberRoleCode, emailAddress);
        
        _members.Add(gameMasterMember);
        
        return gameMasterMember;
    }
    
    public Member AddPlayerMemberAsync(string emailAddress, UserIdentityId userIdentityId)
    {
        if (string.IsNullOrWhiteSpace(emailAddress))
            throw new DomainValidationException("Email address is required.");
        
        if (_members.Any(m => string.Equals(m.EmailAddress, emailAddress, StringComparison.OrdinalIgnoreCase)))
            throw new DomainValidationException($"A member with the email address '{emailAddress}' already exists in this campaign.");
       
        var playerMember = Member.CreatePlayerMember(Id, userIdentityId, emailAddress);
        
        _members.Add(playerMember);
        
        return playerMember;
    }
}