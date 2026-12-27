namespace Rafting.Application.Modules.Fleet.Equipment.Commands.Delete;

public sealed class DeleteEquipmentCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}