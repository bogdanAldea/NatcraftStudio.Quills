using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Common.Models;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Artefacts;

public class Artefact : BaseAsset, IEntity<ArtefactId>
{
    public ArtefactId Id { get; init; }
}