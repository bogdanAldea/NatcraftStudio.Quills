using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Requirements;

namespace NatcraftStudio.Catalog.Contracts.Libraries.Responses;

public record LibraryRequirementsResponse
{
    public required StringPropertyRequirement NameRequirement { get; init; }
    public required CollectionPropertyRequirement<IntVerbose> PrivacyRequirement { get; init; }
    public required CollectionPropertyRequirement<IntVerbose> PublicationRequirement { get; init; }
    public required CollectionPropertyRequirement<LibraryPermissionResponse> PermissionsRequirement { get; init; }
}