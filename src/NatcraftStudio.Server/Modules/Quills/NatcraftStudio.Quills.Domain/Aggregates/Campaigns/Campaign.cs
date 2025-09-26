using NatcraftStudio.Quills.Domain.BuildModel.Campaigns;
using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.Quills.Domain.Validators;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Enums;

namespace NatcraftStudio.Quills.Domain.Aggregates.Campaigns;

public class Campaign : AggregateRoot<CampaignId>
{
    private readonly List<BaseTag> _tags = new();
    private readonly List<Participant> _participants = new();
    
    public static EnumVerboseRequired<CampaignStepCode>[] Steps =>
    [
        new EnumVerboseRequired<CampaignStepCode> { Name = "Profile", Value = CampaignStepCode.Profile, IsRequired = true },
        new EnumVerboseRequired<CampaignStepCode> { Name = "Picture", Value = CampaignStepCode.Picture, IsRequired = true },
        new EnumVerboseRequired<CampaignStepCode> { Name = "Settings", Value = CampaignStepCode.Settings, IsRequired = true },
        new EnumVerboseRequired<CampaignStepCode> { Name = "None", Value = CampaignStepCode.None, IsRequired = false },
    ];

    public static EnumVerbose<CampaignModeCode>[] Modes =>
    [
        new EnumVerbose<CampaignModeCode> { Name = "Campaign Mode", Value = CampaignModeCode.CampaignMode },
        new EnumVerbose<CampaignModeCode> { Name = "Multi Mode", Value = CampaignModeCode.MultiMode },
        new EnumVerbose<CampaignModeCode> { Name = "Single", Value = CampaignModeCode.SingleMode }
    ];

    public static EnumVerbose<PublicationSettingCode>[] Publications =>
    [
        new EnumVerbose<PublicationSettingCode>() { Name = "Draft", Value = PublicationSettingCode.Draft },
        new EnumVerbose<PublicationSettingCode>() { Name = "Published", Value = PublicationSettingCode.Published },
    ];
    
    public static EnumVerbose<CampaignCompletionCode>[] CampaignCompletions =>
    [
        new EnumVerbose<CampaignCompletionCode> { Name = "In Progress", Value = CampaignCompletionCode.InProgress },
        new EnumVerbose<CampaignCompletionCode> { Name = "Completed", Value = CampaignCompletionCode.Completed },
        new EnumVerbose<CampaignCompletionCode> { Name = "Cancelled", Value = CampaignCompletionCode.Cancelled },
    ]; 
    
    public string Title { get; private set; } = null!;
    
    public string? Synopsis { get; private set; }
    
    public string PictureUrl { get; private set; } = null!;

    public PublicationSettingCode Publication { get; private set; }
    
    public CampaignCompletionCode Completion { get; private set; }
    
    public CampaignModeCode Mode { get; private set; }

    public IReadOnlyCollection<BaseTag> Tags => _tags;

    public IReadOnlyCollection<Participant> Participants => _participants;
    
    public static async Task<Campaign> Create(ICampaignBuildModel model, CancellationToken cancellationToken)
    {
        var newCampaign = new Campaign
        {
            Id = new CampaignId(Guid.NewGuid()),
            PictureUrl = model.Picture.Url,
            Title = model.Title,
            Synopsis = model.Synopsys,
            Mode = model.Mode.Value,
            Publication = model.Publication.Value,
            Completion = CampaignCompletionCode.InProgress,
        };
        
        newCampaign._tags.AddRange(model.Tags.Select(data => new BaseTag(data)).ToList());

        await new CampaignValidator()
            .ValidateDomainModelAsync(newCampaign, cancellationToken);
        
        return newCampaign;
    }
    
    public async Task<Campaign> Update(ICampaignBuildModel model, CancellationToken cancellationToken)
    {
        PictureUrl = model.Picture.Url;
        Title = model.Title;
        Synopsis = model.Synopsys;
        Mode = model.Mode.Value;
        Publication = model.Publication.Value;
        Completion = CampaignCompletionCode.InProgress;
        
        _tags.AddRange(model.Tags.Select(data => new BaseTag(data)).ToList());

        await new CampaignValidator()
            .ValidateDomainModelAsync(this, cancellationToken);
        
        return this;
    }
}