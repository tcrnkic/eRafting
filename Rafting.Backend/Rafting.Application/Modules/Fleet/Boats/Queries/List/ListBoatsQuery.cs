using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Boats.Queries.List;

public sealed class ListBoatsQuery : BasePagedQuery<ListBoatsQueryDto>
{
    /// <summary>Dio naziva čamca (nije bitna veličina slova). (opcionalno)</summary>
    public string? Search { get; init; }

    /// <summary>Samo čamci tog tipa. (opcionalno)</summary>
    public BoatType? Type { get; init; }

    /// <summary>Samo čamci u tom stanju. (opcionalno)</summary>
    public BoatCondition? Condition { get; init; }
}