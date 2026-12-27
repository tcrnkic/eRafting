using Microsoft.Extensions.Time.Testing;
using Rafting.Application.Abstractions;

namespace Rafting.Tests.FleetTests;

/// <summary>Zajednički pomoćnici za testove čamaca i opreme.</summary>
internal static class FleetTestHelpers
{
    /// <summary>Svaki test dobija svoju praznu InMemory bazu (Guid kao ime).</summary>
    public static DatabaseContext NewDb()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new DatabaseContext(options, new FakeTimeProvider(new DateTimeOffset(2026, 10, 19, 12, 0, 0, TimeSpan.Zero)));
    }

    public static IAppCurrentUser Manager(int agencyId) => new TestUser(IsManager: true, AgencyId: agencyId);
    public static IAppCurrentUser Skipper(int agencyId) => new TestUser(IsEmployee: true, AgencyId: agencyId);

    private sealed record TestUser(
        bool IsAdmin = false,
        bool IsManager = false,
        bool IsEmployee = false,
        int? AgencyId = null) : IAppCurrentUser
    {
        public int? UserId => 1;
        public string? Email => null;
        public bool IsAuthenticated => true;
    }
}