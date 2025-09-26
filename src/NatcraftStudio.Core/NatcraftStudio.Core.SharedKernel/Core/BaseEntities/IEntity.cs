namespace NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

public interface IEntity<TIdentifier>
{ 
    public TIdentifier Id { get; init; }
}