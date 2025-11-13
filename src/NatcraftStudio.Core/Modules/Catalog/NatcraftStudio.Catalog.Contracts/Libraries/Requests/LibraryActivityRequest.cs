namespace NatcraftStudio.Catalog.Contracts.Libraries.Requests;

public record LibraryActivityRequest
{
    public required int ActivityCode { get; init; }
}