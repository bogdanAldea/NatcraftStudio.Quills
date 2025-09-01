using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.SharedKernel.DataAccess.Extensions;

public static class EntityIdConversionExtensions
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
}