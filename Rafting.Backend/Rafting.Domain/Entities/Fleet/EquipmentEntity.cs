using Rafting.Domain.Common;
using Rafting.Domain.Entities.Agencies;

namespace Rafting.Domain.Entities.Fleet;

/// <summary>
/// Stavka opreme agencije (npr. 20 prsluka veličine M). Zaduživanje po čamcu je u B9.
/// </summary>
public class EquipmentEntity : BaseEntity, IAgencyOwned
{
    public int AgencyId { get; set; }
    public AgencyEntity? Agency { get; set; }

    public EquipmentCategory Category { get; set; }

    /// <summary>Veličina (npr. S, M, L, 42). Prazno za opremu bez veličine (npr. vesla).</summary>
    public string? Size { get; set; }

    /// <summary>Ukupna količina u agenciji. Ne može biti negativna.</summary>
    public int Quantity { get; set; }

    public EquipmentCondition Condition { get; set; } = EquipmentCondition.Good;

    public static class Constraints
    {
        public const int SizeMaxLength = 20;
    }
}