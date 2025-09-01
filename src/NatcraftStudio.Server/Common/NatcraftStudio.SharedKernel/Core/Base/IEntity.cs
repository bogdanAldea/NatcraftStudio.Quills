namespace NatcraftStudio.SharedKernel.Core.Base;

public interface IEntity<TIdentifier>
{ 
    public TIdentifier Id { get; init; }
}