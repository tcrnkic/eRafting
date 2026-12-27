namespace Rafting.Application.Modules.Fleet.Equipment.Queries.List;

public sealed class ListEquipmentQueryHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<ListEquipmentQuery, PageResult<ListEquipmentQueryDto>>
{
    public async Task<PageResult<ListEquipmentQueryDto>> Handle(ListEquipmentQuery request, CancellationToken ct)
    {
        var q = ctx.Equipment.AsNoTracking().ScopedToOwnAgency(user);

        // Opcionalni filteri, svaki se doda samo ako je zadan; kombinuju se sa I.
        if (request.Category is { } category)
            q = q.Where(x => x.Category == category);

        if (request.Condition is { } condition)
            q = q.Where(x => x.Condition == condition);

        if (!string.IsNullOrWhiteSpace(request.Size))
        {
            var size = request.Size.Trim();
            q = q.Where(x => x.Size != null && x.Size.Contains(size));
        }

        var projected = q
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Size)
            .ThenBy(x => x.Id)
            .Select(x => new ListEquipmentQueryDto
            {
                Id = x.Id,
                Category = x.Category,
                Size = x.Size,
                Quantity = x.Quantity,
                Condition = x.Condition
            });

        return await PageResult<ListEquipmentQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}