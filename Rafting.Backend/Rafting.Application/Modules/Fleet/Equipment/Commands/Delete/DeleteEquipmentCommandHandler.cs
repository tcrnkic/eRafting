namespace Rafting.Application.Modules.Fleet.Equipment.Commands.Delete;

public sealed class DeleteEquipmentCommandHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<DeleteEquipmentCommand, Unit>
{
    public async Task<Unit> Handle(DeleteEquipmentCommand request, CancellationToken ct)
    {
        if (!user.IsManager)
            throw new RaftingForbiddenException("Samo vlasnik agencije može brisati opremu.");

        var item = await ctx.Equipment
            .ScopedToOwnAgency(user)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new RaftingNotFoundException($"Oprema (ID={request.Id}) nije pronađena.");

        // Soft delete (IsDeleted = true). TODO (B9): zabraniti brisanje opreme koja je zadužena na čamcu.
        ctx.Equipment.Remove(item);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}