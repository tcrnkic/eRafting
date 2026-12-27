namespace Rafting.Domain.Entities.Fleet;

/// <summary>Stanje opreme. Damaged se postavlja kad je oprema vraćena oštećena (B9).</summary>
public enum EquipmentCondition { Good = 1, Damaged = 2, Retired = 3 }