using Rafting.Domain.Entities.Fleet;

namespace Rafting.Infrastructure.Database.Configurations.Fleet;

public sealed class BoatConfiguration : IEntityTypeConfiguration<BoatEntity>
{
    public void Configure(EntityTypeBuilder<BoatEntity> builder)
    {
        builder.ToTable("Boats", t => t.HasCheckConstraint(
            "CK_Boats_Capacity",
            $"[Capacity] BETWEEN {BoatEntity.Constraints.MinCapacity} AND {BoatEntity.Constraints.MaxCapacity}"));

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(BoatEntity.Constraints.NameMaxLength);

        // Sve liste su filtrirane po agenciji, pa je indeks na AgencyId.
        builder.HasIndex(x => x.AgencyId);

        builder.HasOne(x => x.Agency)
            .WithMany()
            .HasForeignKey(x => x.AgencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}