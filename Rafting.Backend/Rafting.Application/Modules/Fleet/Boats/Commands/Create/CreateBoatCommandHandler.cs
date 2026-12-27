using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Boats.Commands.Create;

public sealed class CreateBoatCommandHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<CreateBoatCommand, int>
{
    public async Task<int> Handle(CreateBoatCommand request, CancellationToken ct)
    {
        // Oblik zahtjeva provjerava CreateBoatCommandValidator.
        // Čamce dodaje samo vlasnik agencije, i to uvijek u SVOJU agenciju (iz tokena).
        if (!user.IsManager || user.AgencyId is not int agencyId)
            throw new RaftingForbiddenException("Samo vlasnik agencije može dodavati čamce.");

        var boat = new BoatEntity
        {
            AgencyId = agencyId,
            Name = request.Name.Trim(),
            Type = request.Type,
            Capacity = request.Capacity,
            Condition = request.Condition
        };

        ctx.Boats.Add(boat);
        await ctx.SaveChangesAsync(ct);

        return boat.Id;
    }
}