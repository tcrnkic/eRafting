namespace Rafting.Application.Modules.Fleet.Boats.Queries.Get;

public sealed class GetBoatQueryHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<GetBoatQuery, GetBoatQueryDto>
{
    public async Task<GetBoatQueryDto> Handle(GetBoatQuery request, CancellationToken ct)
    {
        // AsNoTracking: samo čitamo, EF ne mora pratiti promjene (brže).
        var dto = await ctx.Boats
            .AsNoTracking()
            .ScopedToOwnAgency(user)
            .Where(x => x.Id == request.Id)
            .Select(x => new GetBoatQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Type = x.Type,
                Capacity = x.Capacity,
                Condition = x.Condition
            })
            .FirstOrDefaultAsync(ct);

        return dto ?? throw new RaftingNotFoundException($"Čamac (ID={request.Id}) nije pronađen.");
    }
}