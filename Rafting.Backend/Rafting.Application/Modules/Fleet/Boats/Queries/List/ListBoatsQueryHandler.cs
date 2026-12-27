using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Boats.Queries.List;

public sealed class ListBoatsQueryHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<ListBoatsQuery, PageResult<ListBoatsQueryDto>>
{
    public async Task<PageResult<ListBoatsQueryDto>> Handle(ListBoatsQuery request, CancellationToken ct)
    {
        // Uvijek samo čamci vlastite agencije; to nije filter koji bira korisnik.
        var q = ctx.Boats.AsNoTracking().ScopedToOwnAgency(user);

        // Opcionalni filteri: svaki se doda samo ako je zadan, a uzastopni Where se lijepe sa I.
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            q = q.Where(x => x.Name.Contains(search));
        }

        if (request.Type is { } type)
            q = q.Where(x => x.Type == type);

        if (request.Condition is { } condition)
            q = q.Where(x => x.Condition == condition);

        // Stabilan redoslijed (naziv, pa Id) da straničenje ne preskače i ne ponavlja redove.
        var projected = q
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Select(x => new ListBoatsQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Type = x.Type,
                Capacity = x.Capacity,
                Condition = x.Condition,
                // CanBeAssigned iz entiteta se ne može prevesti u SQL, pa isti uslov pišemo ovdje.
                CanBeAssigned = x.Condition == BoatCondition.Operational
            });

        return await PageResult<ListBoatsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}