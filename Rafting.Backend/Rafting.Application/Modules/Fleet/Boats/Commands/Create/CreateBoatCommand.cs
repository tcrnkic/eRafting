using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Boats.Commands.Create;

/// <summary>Dodaje čamac u agenciju prijavljenog vlasnika. Agencija se uzima iz tokena, ne iz zahtjeva.</summary>
public sealed class CreateBoatCommand : IRequest<int>
{
    public string Name { get; set; } = string.Empty;
    public BoatType Type { get; set; } = BoatType.Raft;

    /// <summary>Broj mjesta za goste (1 do 8).</summary>
    public int Capacity { get; set; }

    public BoatCondition Condition { get; set; } = BoatCondition.Operational;
}