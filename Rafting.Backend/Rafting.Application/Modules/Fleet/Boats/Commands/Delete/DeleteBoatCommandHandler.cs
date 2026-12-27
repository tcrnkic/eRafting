namespace Rafting.Application.Modules.Fleet.Boats.Commands.Delete;

public sealed class DeleteBoatCommandHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<DeleteBoatCommand, Unit>
{
    public async Task<Unit> Handle(DeleteBoatCommand request, CancellationToken ct)
    {
        if (!user.IsManager)
            throw new RaftingForbiddenException("Samo vlasnik agencije može brisati čamce.");

        var boat = await ctx.Boats
            .ScopedToOwnAgency(user)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new RaftingNotFoundException($"Čamac (ID={request.Id}) nije pronađen.");

        // Soft delete: DatabaseContext pretvori Remove u IsDeleted = true, red ostaje u bazi.
        // TODO (B8): kad postoji dodjela čamca terminu, ovdje zabraniti brisanje čamca s budućim dodjelama.
        ctx.Boats.Remove(boat);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}