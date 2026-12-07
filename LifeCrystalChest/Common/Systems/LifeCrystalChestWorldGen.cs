using Terraria;
using Terraria.ModLoader;
using LifeCrystalChest.Content.Tiles;

namespace LifeCrystalChest.Common.Systems;

// Places exactly one Life Crystal chest per world, in the cavern layer above the underworld.
public class LifeCrystalChestWorldGen : ModSystem
{
    public override void PostWorldGen()
    {
        ushort chestTile = (ushort)ModContent.TileType<LifeCrystalChestTile>();

        int minY = (int)Main.rockLayer + 20;
        int maxY = Main.maxTilesY - 200 - 40;
        if (maxY <= minY)
        {
            return;
        }

        for (int attempt = 0; attempt < 20000; attempt++)
        {
            int x = WorldGen.genRand.Next(80, Main.maxTilesX - 80);
            int y = WorldGen.genRand.Next(minY, maxY);
            if (WorldGen.AddBuriedChest(x, y, 0, false, 0, false, chestTile))
            {
                return;
            }
        }

        Mod.Logger.Warn("LifeCrystalChest: failed to place the world-gen chest after many attempts.");
    }
}
