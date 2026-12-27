using Rafting.Application.Common;
using Rafting.Application.Common.Exceptions;
using Rafting.Application.Modules.Fleet.Boats.Commands.Create;
using Rafting.Application.Modules.Fleet.Boats.Commands.Delete;
using Rafting.Application.Modules.Fleet.Boats.Commands.Update;
using Rafting.Application.Modules.Fleet.Boats.Queries.List;
using Rafting.Application.Modules.Fleet.Equipment.Commands.Create;
using Rafting.Application.Modules.Fleet.Equipment.Queries.List;
using Rafting.Domain.Entities.Fleet;
using static Rafting.Tests.FleetTests.FleetTestHelpers;

namespace Rafting.Tests.FleetTests;

public class FleetHandlerUnitTests
{
    private static BoatEntity Boat(int agencyId, string name, BoatType type = BoatType.Raft,
        BoatCondition condition = BoatCondition.Operational) => new()
        {
            AgencyId = agencyId,
            Name = name,
            Type = type,
            Capacity = 6,
            Condition = condition
        };

    [Fact]
    public async Task CreateBoat_TakesAgencyIdFromToken_NotFromClient()
    {
        await using var db = NewDb();
        var handler = new CreateBoatCommandHandler(db, Manager(agencyId: 2));

        var id = await handler.Handle(new CreateBoatCommand
        {
            Name = "  Sana  ",
            Type = BoatType.Catamaran,
            Capacity = 6,
            Condition = BoatCondition.Operational
        }, CancellationToken.None);

        var saved = await db.Boats.SingleAsync(x => x.Id == id);
        Assert.Equal(2, saved.AgencyId);
        Assert.Equal("Sana", saved.Name); // razmaci su skinuti
    }

    [Fact]
    public async Task CreateBoat_Skipper_IsForbidden()
    {
        await using var db = NewDb();
        var handler = new CreateBoatCommandHandler(db, Skipper(agencyId: 1));

        await Assert.ThrowsAsync<RaftingForbiddenException>(() =>
            handler.Handle(new CreateBoatCommand { Name = "X", Capacity = 6 }, CancellationToken.None));
    }

    [Fact]
    public async Task ListBoats_ManagerSeesOnlyOwnAgency()
    {
        await using var db = NewDb();
        db.Boats.AddRange(Boat(1, "Una 1"), Boat(1, "Una 2"), Boat(2, "Vrbas 1"));
        await db.SaveChangesAsync();

        var result = await new ListBoatsQueryHandler(db, Manager(1))
            .Handle(new ListBoatsQuery(), CancellationToken.None);

        Assert.Equal(["Una 1", "Una 2"], result.Items.Select(x => x.Name));
    }

    [Fact]
    public async Task ListBoats_FiltersAreCombinedWithAnd()
    {
        await using var db = NewDb();
        db.Boats.AddRange(
            Boat(1, "Una Raft", BoatType.Raft),
            Boat(1, "Una Kayak", BoatType.Kayak),
            Boat(1, "Vrbas Raft", BoatType.Raft));
        await db.SaveChangesAsync();

        var result = await new ListBoatsQueryHandler(db, Manager(1))
            .Handle(new ListBoatsQuery { Search = "Una", Type = BoatType.Raft }, CancellationToken.None);

        // Mora zadovoljiti i pretragu ("Una") i tip (Raft): ostaje samo jedan čamac.
        var only = Assert.Single(result.Items);
        Assert.Equal("Una Raft", only.Name);
    }

    [Fact]
    public async Task ListBoats_CanBeAssigned_OnlyWhenOperational()
    {
        await using var db = NewDb();
        db.Boats.AddRange(
            Boat(1, "A", condition: BoatCondition.Operational),
            Boat(1, "B", condition: BoatCondition.InService),
            Boat(1, "C", condition: BoatCondition.Retired));
        await db.SaveChangesAsync();

        var result = await new ListBoatsQueryHandler(db, Manager(1))
            .Handle(new ListBoatsQuery(), CancellationToken.None);

        // Pravilo issuea: čamac u servisu ili ispisan ne može se dodijeliti.
        Assert.Equal([true, false, false], result.Items.Select(x => x.CanBeAssigned));
    }

    [Fact]
    public async Task UpdateBoat_OfAnotherAgency_IsNotFound()
    {
        await using var db = NewDb();
        var foreign = Boat(2, "Tuđi");
        db.Boats.Add(foreign);
        await db.SaveChangesAsync();

        var handler = new UpdateBoatCommandHandler(db, Manager(1));

        await Assert.ThrowsAsync<RaftingNotFoundException>(() =>
            handler.Handle(new UpdateBoatCommand
            {
                Id = foreign.Id,
                Name = "Hakovan",
                Capacity = 6
            }, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteBoat_IsSoftDelete_RowStaysInDatabase()
    {
        await using var db = NewDb();
        var boat = Boat(1, "Za brisanje");
        db.Boats.Add(boat);
        await db.SaveChangesAsync();

        await new DeleteBoatCommandHandler(db, Manager(1))
            .Handle(new DeleteBoatCommand { Id = boat.Id }, CancellationToken.None);

        Assert.Empty(db.Boats);                                          // global filter ga sakriva
        var raw = await db.Boats.IgnoreQueryFilters().SingleAsync();     // ali red postoji
        Assert.True(raw.IsDeleted);
    }

    [Fact]
    public async Task CreateEquipment_EmptySize_IsStoredAsNull()
    {
        await using var db = NewDb();
        var handler = new CreateEquipmentCommandHandler(db, Manager(1));

        var id = await handler.Handle(new CreateEquipmentCommand
        {
            Category = EquipmentCategory.Paddle,
            Size = "   ",
            Quantity = 5
        }, CancellationToken.None);

        Assert.Null((await db.Equipment.SingleAsync(x => x.Id == id)).Size);
    }

    [Fact]
    public async Task ListEquipment_FiltersByCategoryAndCondition_AndIsolatedByAgency()
    {
        await using var db = NewDb();
        db.Equipment.AddRange(
            new EquipmentEntity { AgencyId = 1, Category = EquipmentCategory.LifeJacket, Size = "M", Quantity = 10, Condition = EquipmentCondition.Good },
            new EquipmentEntity { AgencyId = 1, Category = EquipmentCategory.LifeJacket, Size = "L", Quantity = 4, Condition = EquipmentCondition.Damaged },
            new EquipmentEntity { AgencyId = 1, Category = EquipmentCategory.Helmet, Size = "M", Quantity = 8, Condition = EquipmentCondition.Good },
            new EquipmentEntity { AgencyId = 2, Category = EquipmentCategory.LifeJacket, Size = "M", Quantity = 99, Condition = EquipmentCondition.Good });
        await db.SaveChangesAsync();

        var result = await new ListEquipmentQueryHandler(db, Manager(1)).Handle(new ListEquipmentQuery
        {
            Category = EquipmentCategory.LifeJacket,
            Condition = EquipmentCondition.Good
        }, CancellationToken.None);

        var only = Assert.Single(result.Items);
        Assert.Equal(10, only.Quantity); // ne vidi prsluke druge agencije (99) ni oštećene
    }
}