using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Equipment.Queries.List;

public sealed class ListEquipmentQueryDto
{
    public required int Id { get; init; }
    public required EquipmentCategory Category { get; init; }
    public string? Size { get; init; }
    public required int Quantity { get; init; }
    public required EquipmentCondition Condition { get; init; }
}