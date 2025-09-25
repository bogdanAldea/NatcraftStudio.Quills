using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Artefacts;

public class Artefact : IEntity<ArtefactId>
{
    public ArtefactId Id { get; init; }
    
    public AssetId AssetId { get; init; }

    public DocumentableId DocumentableId { get; init; }
}