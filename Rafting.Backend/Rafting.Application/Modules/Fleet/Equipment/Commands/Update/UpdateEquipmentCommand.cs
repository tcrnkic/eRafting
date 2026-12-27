using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Equipment.Commands.Update;

/// <summary>Mijenja stavku opreme. Id dolazi iz adrese (PUT /Equipment/{id}).</summary>
public sealed class UpdateEquipmentCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }

    public EquipmentCategory Category { get; set; }
    public string? Size { get; set; }
    public int Quantity { get; set; }
    public EquipmentCondition Condition { get; set; }
}