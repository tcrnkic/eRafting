using Rafting.Application.Modules.Fleet.Boats.Commands.Create;
using Rafting.Application.Modules.Fleet.Equipment.Commands.Create;
using Rafting.Domain.Entities.Fleet;

namespace Rafting.Tests.FleetTests;

public class FleetValidatorUnitTests
{
    private static CreateBoatCommand ValidBoat() => new()
    {
        Name = "Una 1",
        Type = BoatType.Raft,
        Capacity = 8,
        Condition = BoatCondition.Operational
    };

    private static CreateEquipmentCommand ValidEquipment() => new()
    {
        Category = EquipmentCategory.LifeJacket,
        Size = "M",
        Quantity = 10,
        Condition = EquipmentCondition.Good
    };

    // Pravilo domene: kapacitet čamca je od 1 do 8 (maksimum grupe po čamcu je 8).
    [Theory]
    [InlineData(1, true)]
    [InlineData(8, true)]
    [InlineData(0, false)]
    [InlineData(9, false)]
    [InlineData(-3, false)]
    public void Boat_Capacity_MustBeBetween1And8(int capacity, bool expectedValid)
    {
        var cmd = ValidBoat();
        cmd.Capacity = capacity;

        var result = new CreateBoatCommandValidator().Validate(cmd);

        Assert.Equal(expectedValid, result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Boat_Name_IsRequired(string name)
    {
        var cmd = ValidBoat();
        cmd.Name = name;

        Assert.False(new CreateBoatCommandValidator().Validate(cmd).IsValid);
    }

    [Fact]
    public void Boat_Name_TooLong_IsRejected()
    {
        var cmd = ValidBoat();
        cmd.Name = new string('a', BoatEntity.Constraints.NameMaxLength + 1);

        Assert.False(new CreateBoatCommandValidator().Validate(cmd).IsValid);
    }

    // Pravilo iz issuea B4: količina opreme nije negativna; nula je dozvoljena.
    [Theory]
    [InlineData(0, true)]
    [InlineData(25, true)]
    [InlineData(-1, false)]
    public void Equipment_Quantity_CannotBeNegative(int quantity, bool expectedValid)
    {
        var cmd = ValidEquipment();
        cmd.Quantity = quantity;

        var result = new CreateEquipmentCommandValidator().Validate(cmd);

        Assert.Equal(expectedValid, result.IsValid);
    }

    [Fact]
    public void Equipment_Size_IsOptional()
    {
        var cmd = ValidEquipment();
        cmd.Size = null;

        Assert.True(new CreateEquipmentCommandValidator().Validate(cmd).IsValid);
    }

    [Fact]
    public void Equipment_UnknownCategory_IsRejected()
    {
        var cmd = ValidEquipment();
        cmd.Category = (EquipmentCategory)99;

        Assert.False(new CreateEquipmentCommandValidator().Validate(cmd).IsValid);
    }
}