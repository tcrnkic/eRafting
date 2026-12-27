namespace Rafting.Application.Modules.Fleet.Equipment.Queries.Get;

public sealed class GetEquipmentQuery : IRequest<GetEquipmentQueryDto>
{
    public required int Id { get; set; }
}