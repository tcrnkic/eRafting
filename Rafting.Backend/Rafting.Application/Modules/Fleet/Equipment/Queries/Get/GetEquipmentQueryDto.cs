using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Equipment.Queries.Get;

public sealed class GetEquipmentQueryDto
{
    public required int Id { get; init; }
    public required EquipmentCategory Category { get; init; }
    public string? Size { get; init; }
    public required int Quantity { get; init; }
    public required EquipmentCondition Condition { get; init; }
}