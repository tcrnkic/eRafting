using Rafting.Domain.Entities.Fleet;

namespace Rafting.Infrastructure.Database.Configurations.Fleet;

public sealed class EquipmentConfiguration : IEntityTypeConfiguration<EquipmentEntity>
{
    public void Configure(EntityTypeBuilder<EquipmentEntity> builder)
    {
        builder.ToTable("Equipment", t => t.HasCheckConstraint(
            "CK_Equipment_Quantity", "[Quantity] >= 0"));

        builder.Property(x => x.Size)
            .HasMaxLength(EquipmentEntity.Constraints.SizeMaxLength);

        builder.HasIndex(x => x.AgencyId);

        builder.HasOne(x => x.Agency)
            .WithMany()
            .HasForeignKey(x => x.AgencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}