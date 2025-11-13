using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Players.Entities;

namespace NatcraftStudio.Game.Dal.Configurations;

public class CharacterConfiguration : IEntityTypeConfiguration<Character>
{
    public void Configure(EntityTypeBuilder<Character> builder)
    {
        builder.ToTable("Characters");
        
        builder.HasKey(character => character.Id);

        builder.ConfigureEntityId<Character, CharacterId>();
        
        builder.Property(character => character.PlayerId)
            .HasConversion(id => id.Value, id => new PlayerId(id));
    }
}