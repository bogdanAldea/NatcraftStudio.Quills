using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Common.Models;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Dal.Extensions;

public static class IdConversionExtensions
{
    public static EntityTypeBuilder<TEntity> ConfigureFolderItemId<TEntity>(
        this EntityTypeBuilder<TEntity> builder)
        where TEntity : class, IFolderItem
    {
        builder.Property(entity => entity.FolderItemId)
            .HasConversion(
                id => id.Value,
                value => new FolderItemId(value));
        
        return builder;
    }
    
    public static EntityTypeBuilder<TEntity> ConfigureDocumentableId<TEntity>(
        this EntityTypeBuilder<TEntity> builder)
        where TEntity : class, IDocumentable
    {
        builder.Property(entity => entity.DocumentableId)
            .HasConversion(
                id => id.Value,
                value => new DocumentableId(value));
        
        return builder;
    }
}