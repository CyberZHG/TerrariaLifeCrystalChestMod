// Mod config disabled: the production interval is hardcoded to 5 minutes in
// LifeCrystalChestSystem (ProductionIntervalTicks). To make it configurable again, uncomment
// this file and restore `LifeCrystalChestConfig.IntervalTicks` usage in LifeCrystalChestSystem.Settle.
/*
using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace LifeCrystalChest.Common.Config;

public class LifeCrystalChestConfig : ModConfig
{
    // Production interval is gameplay authoritative, so it belongs on the server side in multiplayer.
    public override ConfigScope Mode => ConfigScope.ServerSide;

    // How many minutes of real gameplay time pass between each produced Life Crystal.
    [Range(1, 1440)]
    [Increment(1)]
    [DefaultValue(5)]
    public int ProductionMinutes;

    public static int Minutes
    {
        get
        {
            LifeCrystalChestConfig config = ModContent.GetInstance<LifeCrystalChestConfig>();
            return config?.ProductionMinutes ?? 5;
        }
    }

    // Terraria updates the world 60 times per second, so one gameplay minute is 60 * 60 ticks.
    public static long IntervalTicks
    {
        get
        {
            long ticks = (long)Minutes * 60L * 60L;
            return ticks < 1 ? 1 : ticks;
        }
    }
}
*/
