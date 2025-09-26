using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;

public static class IdConversionExtension
{
    public static EntityTypeBuilder<TEntity> ConfigureEntityId<TEntity, TId>(
        this EntityTypeBuilder<TEntity> builder)
        where TEntity : class, IEntity<TId>
        where TId : struct, IGuidId
    {
        builder
            .HasKey(entity => entity.Id);
        
        builder.Property(entity => entity.Id)
            .HasConversion(
                id => id.Value,
                value => (TId)Activator.CreateInstance(typeof(TId), value)!);
        
        return builder;
    }
    
    public static EntityTypeBuilder<TEntity> ConfigureAggregateId<TEntity, TId>(
        this EntityTypeBuilder<TEntity> builder)
        where TEntity : AggregateRoot<TId>
        where TId : struct, IGuidId
    {
        builder
            .HasKey(entity => entity.Id);
        
        builder.Property(entity => entity.Id)
            .HasConversion(
                id => id.Value,
                value => (TId)Activator.CreateInstance(typeof(TId), value)!);
        
        return builder;
    }
}