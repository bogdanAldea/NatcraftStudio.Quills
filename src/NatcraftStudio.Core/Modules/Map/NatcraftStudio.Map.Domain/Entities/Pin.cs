using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Map.Domain.Common;
using NatcraftStudio.Map.Domain.Enums;

namespace NatcraftStudio.Map.Domain.Entities;

public class Pin : IEntity<PinId>
{
    public static EnumVerbose<AssetCode>[] AssetCodes =>
    [
        new EnumVerbose<AssetCode>() { Name = "Artefact", Value = AssetCode.Artefact },
        new EnumVerbose<AssetCode>() { Name = "Character", Value = AssetCode.Character },
        new EnumVerbose<AssetCode>() { Name = "Faction", Value = AssetCode.Faction },
        new EnumVerbose<AssetCode>() { Name = "Location", Value = AssetCode.Location },
    ];
    
    public PinId Id { get; init; }

    public AssetId AssetId { get; init; }

    public AssetCode AssetCode { get; init; }

    public double XPosition { get; init; }

    public double YPosition { get; init; }
}