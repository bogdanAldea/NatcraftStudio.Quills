using NatcraftStudio.Campaign.Domain.Campaigns.BuildModels;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Campaign.Domain.Campaigns.Validators;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Campaign.Domain.Campaigns.Entities;

public class Campaign : AggregateRoot, IEntity<CampaignId>
{
    private readonly List<Member> _members = new();

    public static VerboseRequired<CreationStepCode>[] CreationStepCodes =>
    [
        new VerboseRequired<CreationStepCode>() { Name = "Profile", Value = CreationStepCode.Profile, IsRequired = true },
        new VerboseRequired<CreationStepCode>() { Name = "Picture", Value = CreationStepCode.Picture, IsRequired = true },
        new VerboseRequired<CreationStepCode>() { Name = "Settings", Value = CreationStepCode.Settings, IsRequired = true },
        new VerboseRequired<CreationStepCode>() { Name = "None", Value = CreationStepCode.None, IsRequired = true },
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

    public static async Task<Campaign> CreateAsync(CampaignBuildModel model, CancellationToken cancellationToken)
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

        await new CampaignValidator()
            .ValidateDomainModelAsync(newCampaign, cancellationToken);
        
        return newCampaign;
    }

    public async Task<Campaign> UpdateAsync(CampaignBuildModel model, CancellationToken cancellationToken)
    {
        PictureUrl = model.PictureUrl;
        Title = model.Title;
        Synopsis = model.Synopsis;
        Mode = model.Mode;
        Publication = model.Publication;
        
        await new CampaignValidator()
            .ValidateDomainModelAsync(this, cancellationToken);

        return this;
    }

    public async Task<Campaign> AddGameMasterMemberAsync(string emailAddress, CancellationToken cancellationToken)
    {
        var campaignValidator = new CampaignValidator();

        await campaignValidator
            .ValidateUniqueGameMasterMember()
            .ValidateDomainModelAsync(this, cancellationToken);
        
        var gameMasterMember = await Member.CreateGameMasterMember(Id, emailAddress, cancellationToken);
        
        _members.Add(gameMasterMember);
        
        await campaignValidator
            .ValidateDomainModelAsync(this, cancellationToken);

        return this;
    }
    
    public async Task<Member> AddPlayerMemberAsync(string emailAddress, CancellationToken cancellationToken)
    {
        var campaignValidator = new CampaignValidator();
        
        await campaignValidator
            .ValidateUniquePlayerMember(emailAddress)
            .ValidateDomainModelAsync(this, cancellationToken);
        
        var gameMasterMember = await Member.CreatePlayerMember(Id, emailAddress, cancellationToken);
        
        _members.Add(gameMasterMember);
        
        await campaignValidator
            .ValidateDomainModelAsync(this, cancellationToken);

        return gameMasterMember;
    }
}