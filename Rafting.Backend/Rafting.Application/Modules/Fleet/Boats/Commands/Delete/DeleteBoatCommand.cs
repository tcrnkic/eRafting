namespace Rafting.Application.Modules.Fleet.Boats.Commands.Delete;

public sealed class DeleteBoatCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}