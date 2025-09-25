using NatcraftStudio.Gallery.Domain.Common;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Gallery.Domain.Pictures;

public class Picture : BasePicture, IEntity<PictureId>
{
    public PictureId Id { get; init; }
}