namespace Rafting.Domain.Entities.Fleet;

/// <summary>Stanje čamca. Dodijeliti se može samo ispravan (Operational).</summary>
public enum BoatCondition { Operational = 1, InService = 2, Retired = 3 }