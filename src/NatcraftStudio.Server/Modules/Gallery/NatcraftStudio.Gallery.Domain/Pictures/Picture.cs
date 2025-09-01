using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Identifiers;

namespace NatcraftStudio.Gallery.Domain.Pictures;

public class Picture : BasePicture, IEntity<PictureId>
{
    public PictureId Id { get; init; }
}