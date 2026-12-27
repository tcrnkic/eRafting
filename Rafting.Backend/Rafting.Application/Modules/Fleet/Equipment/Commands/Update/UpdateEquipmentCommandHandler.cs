namespace Rafting.Application.Modules.Fleet.Equipment.Commands.Update;

public sealed class UpdateEquipmentCommandHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<UpdateEquipmentCommand, Unit>
{
    public async Task<Unit> Handle(UpdateEquipmentCommand request, CancellationToken ct)
    {
        if (!user.IsManager)
            throw new RaftingForbiddenException("Samo vlasnik agencije može mijenjati opremu.");

        var item = await ctx.Equipment
            .ScopedToOwnAgency(user)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new RaftingNotFoundException($"Oprema (ID={request.Id}) nije pronađena.");

        item.Category = request.Category;
        item.Size = request.Size.TrimToNull();
        item.Quantity = request.Quantity;
        item.Condition = request.Condition;

        await ctx.SaveChangesAsync(ct);
        return Unit.Value;
    }
}