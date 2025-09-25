using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Gallery.Domain.Common;

public record struct PictureId(Guid Value) : IGuidId;