using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Boats.Commands.Update;

/// <summary>Mijenja čamac agencije prijavljenog vlasnika. Id dolazi iz adrese (PUT /Boats/{id}), ne iz tijela zahtjeva.</summary>
public sealed class UpdateBoatCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public BoatType Type { get; set; }
    public int Capacity { get; set; }
    public BoatCondition Condition { get; set; }
}