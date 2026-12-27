using Rafting.Domain.Common;
using Rafting.Domain.Entities.Agencies;

namespace Rafting.Domain.Entities.Fleet;

/// <summary>
/// Čamac agencije. Dodjeljuje se terminu u B8; ovdje se samo vodi evidencija.
/// </summary>
public class BoatEntity : BaseEntity, IAgencyOwned
{
    public int AgencyId { get; set; }
    public AgencyEntity? Agency { get; set; }

    public string Name { get; set; } = string.Empty;
    public BoatType Type { get; set; } = BoatType.Raft;

    /// <summary>Broj mjesta za goste (najviše 8 po čamcu, pravilo domene).</summary>
    public int Capacity { get; set; }

    public BoatCondition Condition { get; set; } = BoatCondition.Operational;

    /// <summary>
    /// Pravilo iz issuea: čamac u servisu ili ispisan ne može se dodijeliti.
    /// Izračunato svojstvo (bez seta), pa se ne sprema u bazu; koristi ga B8.
    /// </summary>
    public bool CanBeAssigned => Condition == BoatCondition.Operational;

    public static class Constraints
    {
        public const int NameMaxLength = 60;
        public const int MinCapacity = 1;
        public const int MaxCapacity = 8;
    }
}