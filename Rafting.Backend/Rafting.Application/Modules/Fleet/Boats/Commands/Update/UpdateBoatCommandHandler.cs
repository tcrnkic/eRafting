namespace Rafting.Application.Modules.Fleet.Boats.Commands.Update;

public sealed class UpdateBoatCommandHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<UpdateBoatCommand, Unit>
{
    public async Task<Unit> Handle(UpdateBoatCommand request, CancellationToken ct)
    {
        if (!user.IsManager)
            throw new RaftingForbiddenException("Samo vlasnik agencije može mijenjati čamce.");

        // ScopedToOwnAgency: čamac druge agencije se ne može naći, pa dobijemo 404 (ne otkrivamo da postoji).
        var boat = await ctx.Boats
            .ScopedToOwnAgency(user)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new RaftingNotFoundException($"Čamac (ID={request.Id}) nije pronađen.");

        boat.Name = request.Name.Trim();
        boat.Type = request.Type;
        boat.Capacity = request.Capacity;
        boat.Condition = request.Condition;

        await ctx.SaveChangesAsync(ct);
        return Unit.Value;
    }
}