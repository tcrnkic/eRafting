using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Equipment.Queries.List;

public sealed class ListEquipmentQuery : BasePagedQuery<ListEquipmentQueryDto>
{
    /// <summary>Samo oprema te kategorije. (opcionalno)</summary>
    public EquipmentCategory? Category { get; init; }

    /// <summary>Samo oprema u tom stanju. (opcionalno)</summary>
    public EquipmentCondition? Condition { get; init; }

    /// <summary>Dio veličine, npr. "M" ili "4". (opcionalno)</summary>
    public string? Size { get; init; }
}