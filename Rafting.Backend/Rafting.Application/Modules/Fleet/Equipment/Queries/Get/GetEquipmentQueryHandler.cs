namespace Rafting.Application.Modules.Fleet.Equipment.Queries.Get;

public sealed class GetEquipmentQueryHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<GetEquipmentQuery, GetEquipmentQueryDto>
{
    public async Task<GetEquipmentQueryDto> Handle(GetEquipmentQuery request, CancellationToken ct)
    {
        var dto = await ctx.Equipment
            .AsNoTracking()
            .ScopedToOwnAgency(user)
            .Where(x => x.Id == request.Id)
            .Select(x => new GetEquipmentQueryDto
            {
                Id = x.Id,
                Category = x.Category,
                Size = x.Size,
                Quantity = x.Quantity,
                Condition = x.Condition
            })
            .FirstOrDefaultAsync(ct);

        return dto ?? throw new RaftingNotFoundException($"Oprema (ID={request.Id}) nije pronađena.");
    }
}