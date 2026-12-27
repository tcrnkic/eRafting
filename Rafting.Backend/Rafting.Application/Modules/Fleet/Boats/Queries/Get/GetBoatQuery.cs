namespace Rafting.Application.Modules.Fleet.Boats.Queries.Get;

public sealed class GetBoatQuery : IRequest<GetBoatQueryDto>
{
    public required int Id { get; set; }
}