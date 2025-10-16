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
        new VerboseRequired<CampaignCreationStepCode>() { Name = "Settings", Value = CampaignCreationStepCode.Settings, IsRequired = true },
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
            Activity = ActivityCode.InProgress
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
        PictureUrl = model.PictureUrl;
        Title = model.Title;
        Synopsis = model.Synopsis;
        Mode = model.Mode;
        Publication = model.Publication;
        
        return this;
    }

    public Member AddGameMasterMemberAsync(string emailAddress, UserIdentityId userIdentityId)
    {
        var hasGameMasterWithEmailAddress = _members.Any(member => 
            member.EmailAddress == emailAddress 
            && member.Role == MemberRoleCode.GameMaster);
        
        if (hasGameMasterWithEmailAddress)
            throw new DomainException($"A member with the email address '{emailAddress}' already exists.");
        
        var gameMasterMember = Member.CreateGameMasterMember(Id, userIdentityId, emailAddress);
        
        _members.Add(gameMasterMember);
        
        return gameMasterMember;
    }
    
    public Member AddPlayerMemberAsync(string emailAddress, UserIdentityId userIdentityId)
    {
        var hasPlayerWithEmailAddress = _members.Any(member => 
            member.EmailAddress == emailAddress && 
            member.Role == MemberRoleCode.Player);
        
        if (hasPlayerWithEmailAddress)
            throw new DomainException($"A member with the email address '{emailAddress}' already exists.");
       
        var gameMasterMember = Member.CreatePlayerMember(Id, userIdentityId, emailAddress);
        
        _members.Add(gameMasterMember);
        
        return gameMasterMember;
    }
}