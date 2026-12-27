using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Equipment.Commands.Create;

public sealed class CreateEquipmentCommandHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<CreateEquipmentCommand, int>
{
    public async Task<int> Handle(CreateEquipmentCommand request, CancellationToken ct)
    {
        if (!user.IsManager || user.AgencyId is not int agencyId)
            throw new RaftingForbiddenException("Samo vlasnik agencije može dodavati opremu.");

        var item = new EquipmentEntity
        {
            AgencyId = agencyId,
            Category = request.Category,
            Size = request.Size.TrimToNull(), // prazno polje u formi se sprema kao null, ne kao ""
            Quantity = request.Quantity,
            Condition = request.Condition
        };

        ctx.Equipment.Add(item);
        await ctx.SaveChangesAsync(ct);

        return item.Id;
    }
}