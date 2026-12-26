using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Tests.TestSupport;

/// <summary>A small fixed inventory.</summary>
internal static class TestToys
{
    public static PlushToy Bear { get; } = new PlushToy.Builder()
        .WithId(1).WithName("Brown Bear").WithManufacturer("SoftPaws")
        .WithPrice(20m).WithQuantity(10).WithMinimumAge(0)
        .WithMaterial("cotton").WithHeightCm(30)
        .Build();

    public static PlushToy Fox { get; } = new PlushToy.Builder()
        .WithId(2).WithName("Red Fox").WithManufacturer("CozyFriends")
        .WithPrice(15.50m).WithQuantity(0).WithMinimumAge(3)
        .WithMaterial("velour").WithHeightCm(25)
        .Build();

    public static BoardGame BearGame { get; } = new BoardGame.Builder()
        .WithId(3).WithName("Bear Race").WithManufacturer("TableTales")
        .WithPrice(30m).WithQuantity(4).WithMinimumAge(6)
        .WithMinPlayers(2).WithMaxPlayers(4).WithDurationMinutes(20)
        .Build();

    public static ToyRobot Robot { get; } = new ToyRobot.Builder()
        .WithId(4).WithName("Robo Dog").WithManufacturer("TechBuddy")
        .WithPrice(75m).WithQuantity(2).WithMinimumAge(5)
        .WithFunctionCount(9).WithBatteryCount(3)
        .Build();
}
