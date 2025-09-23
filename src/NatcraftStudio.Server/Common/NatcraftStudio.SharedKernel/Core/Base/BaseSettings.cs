using NatcraftStudio.SharedKernel.Core.Enums;

namespace NatcraftStudio.SharedKernel.Core.Base;

public record BaseSettings
{
    public static EnumVerbose<PublicationSettingCode>[] PublicationCodes =
    [
        new() { Name = "Published", Value = PublicationSettingCode.Published },
        new() { Name = "Draft", Value = PublicationSettingCode.Draft },
    ];
    public PublicationSettingCode Publication { get; init; }
}