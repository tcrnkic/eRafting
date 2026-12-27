using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Boats.Queries.List;

public sealed class ListBoatsQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required BoatType Type { get; init; }
    public required int Capacity { get; init; }
    public required BoatCondition Condition { get; init; }

    /// <summary>Može li se čamac dodijeliti terminu (samo ispravan).</summary>
    public required bool CanBeAssigned { get; init; }
}