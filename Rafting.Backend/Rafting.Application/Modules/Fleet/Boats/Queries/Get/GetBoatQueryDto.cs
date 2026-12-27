using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Boats.Queries.Get;

public sealed class GetBoatQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required BoatType Type { get; init; }
    public required int Capacity { get; init; }
    public required BoatCondition Condition { get; init; }
}