using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Equipment.Commands.Create;

/// <summary>Dodaje stavku opreme u agenciju prijavljenog vlasnika. Agencija se uzima iz tokena.</summary>
public sealed class CreateEquipmentCommand : IRequest<int>
{
    public EquipmentCategory Category { get; set; }

    /// <summary>Veličina (npr. S, M, L, 42). Prazno za opremu bez veličine.</summary>
    public string? Size { get; set; }

    /// <summary>Ukupna količina u agenciji. Ne može biti negativna.</summary>
    public int Quantity { get; set; }

    public EquipmentCondition Condition { get; set; } = EquipmentCondition.Good;
}