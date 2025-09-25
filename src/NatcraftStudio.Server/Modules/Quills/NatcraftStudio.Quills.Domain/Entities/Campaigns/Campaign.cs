using NatcraftStudio.Quills.Domain.BuildModel.Campaigns;
using NatcraftStudio.Quills.Domain.Entities.Invites;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.Quills.Domain.Validators;
using NatcraftStudio.SharedKernel.Core.Base;
using CampaignId = NatcraftStudio.Quills.Domain.Common.CampaignId;
using InviteId = NatcraftStudio.Quills.Domain.Common.InviteId;

namespace NatcraftStudio.Quills.Domain.Entities.Campaigns;

public class Campaign : IEntity<CampaignId>
{
    private readonly List<Invite> _invites = new();
    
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
    
    public Campaign() {}

    public CampaignId Id { get; init; }

    public CampaignProfile Profile { get; set; } = null!;

    public CampaignSettings Settings { get; set; } = null!;

    public string PictureUrl { get; set; } = null!;

    public IReadOnlyList<Invite> Invites => _invites;

    public static async Task<Campaign> Create(ICampaignBuildModel model, CancellationToken cancellationToken)
    {
        var newCampaign = new Campaign
        {
            Id = new CampaignId(Guid.NewGuid()),
            
            PictureUrl = model.Picture.Url,

            Profile = new CampaignProfile
            {
                Title = model.Title,
                Synopsis = model.Synopsys,
                Tags = model.Tags.Select(data => new BaseTag(data)).ToList()
            },

            Settings = new CampaignSettings
            {
                Mode = model.Mode.Value,
                Publication = model.Publication.Value,
                Completion = CampaignCompletionCode.InProgress,
            }
        };

        await new CampaignValidator()
            .ValidateDomainModelAsync(newCampaign, cancellationToken);
        
        return newCampaign;
    }

    public async Task<Campaign> Update(ICampaignBuildModel model, CancellationToken cancellationToken)
    {
        PictureUrl = model.Picture.Url;
        
        Profile = new CampaignProfile
        {
            Title = model.Title,
            Synopsis = model.Synopsys,
            Tags = model.Tags.Select(data => new BaseTag(data)).ToList()
        };

        Settings = new CampaignSettings
        {
            Mode = model.Mode.Value,
            Publication = model.Publication.Value,
            Completion = CampaignCompletionCode.InProgress,
        };
        
        await new CampaignValidator()
            .ValidateDomainModelAsync(this, cancellationToken);

        return this;
    }

    public async Task<Campaign> SendInviteToUser(Invite invite, CancellationToken cancellationToken)
    {
        _invites.Add(invite);
        
        await new CampaignValidator()
            .ValidateInvites()
            .ValidateDomainModelAsync(this, cancellationToken);
        
        return this;
    }

    public async Task<Campaign> AcceptInvite(InviteId inviteId, CancellationToken cancellationToken)
    {
        var inviteToAccept = _invites.Single(invite => invite.Id == inviteId);
        await inviteToAccept.MarkInviteAsAccepted(cancellationToken);
        
        return this;
    }
    
    public async Task<Campaign> DeclineInvite(InviteId inviteId, CancellationToken cancellationToken)
    {
        var inviteToAccept = _invites.Single(invite => invite.Id == inviteId);
        await inviteToAccept.MarkInviteAsDeclined(cancellationToken);
        
        return this;
    }
    
    public async Task<Campaign> RetractInvite(InviteId inviteId, CancellationToken cancellationToken)
    {
        var inviteToAccept = _invites.Single(invite => invite.Id == inviteId);
        await inviteToAccept.MarkInviteAsRetracted(cancellationToken);
        
        return this;
    }
}