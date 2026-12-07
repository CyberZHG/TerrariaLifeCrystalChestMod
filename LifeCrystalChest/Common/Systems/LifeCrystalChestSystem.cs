using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace LifeCrystalChest.Common.Systems;

public class LifeCrystalChestSystem : ModSystem
{
    public const byte MsgSettleRequest = 1;

    // 5 minutes of gameplay time, at 60 ticks/second.
    private const long ProductionIntervalTicks = 5L * 60L * 60L;

    private long worldTick;

    private readonly Dictionary<Point16, long> lastSettle = new();

    public static LifeCrystalChestSystem Instance => ModContent.GetInstance<LifeCrystalChestSystem>();

    public long WorldTick => worldTick;

    public override void PostUpdateTime()
    {
        // Server-authoritative; clients receive crystals via chest sync, not by counting time.
        if (Main.netMode != NetmodeID.MultiplayerClient)
        {
            worldTick++;
        }
    }

    public void RequestSettleAndOpen(int left, int top)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write(MsgSettleRequest);
            packet.Write((short)left);
            packet.Write((short)top);
            packet.Send();
        }
        else
        {
            Settle(left, top);
        }
    }

    public void Settle(int left, int top)
    {
        int chestIndex = Chest.FindChest(left, top);
        if (chestIndex < 0)
        {
            return;
        }

        Chest chest = Main.chest[chestIndex];
        if (chest == null)
        {
            return;
        }

        var origin = new Point16(left, top);

        // First open just starts the clock.
        if (!lastSettle.TryGetValue(origin, out long last))
        {
            lastSettle[origin] = worldTick;
            return;
        }

        long elapsed = worldTick - last;
        if (elapsed < ProductionIntervalTicks)
        {
            return;
        }

        long intervals = elapsed / ProductionIntervalTicks;
        int want = intervals > int.MaxValue ? int.MaxValue : (int)intervals;
        AddLifeCrystals(chest, chestIndex, want);

        lastSettle[origin] = last + intervals * ProductionIntervalTicks;
    }

    public void OnChestRemoved(Point16 origin)
    {
        lastSettle.Remove(origin);
    }

    private static int AddLifeCrystals(Chest chest, int chestIndex, int want)
    {
        if (want <= 0)
        {
            return 0;
        }

        int type = ItemID.LifeCrystal;
        int maxStack = ContentSamples.ItemsByType[type].maxStack;
        int added = 0;

        for (int slot = 0; slot < Chest.maxItems && added < want; slot++)
        {
            Item item = chest.item[slot];
            if (item == null)
            {
                item = new Item();
                chest.item[slot] = item;
            }

            if (item.IsAir)
            {
                int give = Math.Min(want - added, maxStack);
                item.SetDefaults(type);
                item.stack = give;
                added += give;
                SyncSlot(chestIndex, slot);
            }
            else if (item.type == type && item.stack < maxStack)
            {
                int give = Math.Min(want - added, maxStack - item.stack);
                item.stack += give;
                added += give;
                SyncSlot(chestIndex, slot);
            }
        }

        return added;
    }

    private static void SyncSlot(int chestIndex, int slot)
    {
        if (Main.netMode == NetmodeID.Server)
        {
            NetMessage.SendData(MessageID.SyncChestItem, -1, -1, null, chestIndex, slot);
        }
    }

    public override void SaveWorldData(TagCompound tag)
    {
        tag["worldTick"] = worldTick;

        var xs = new List<int>();
        var ys = new List<int>();
        var ticks = new List<long>();
        foreach (KeyValuePair<Point16, long> pair in lastSettle)
        {
            xs.Add(pair.Key.X);
            ys.Add(pair.Key.Y);
            ticks.Add(pair.Value);
        }
        tag["chestX"] = xs;
        tag["chestY"] = ys;
        tag["chestTick"] = ticks;
    }

    public override void LoadWorldData(TagCompound tag)
    {
        worldTick = tag.GetLong("worldTick");

        lastSettle.Clear();
        IList<int> xs = tag.GetList<int>("chestX");
        IList<int> ys = tag.GetList<int>("chestY");
        IList<long> ticks = tag.GetList<long>("chestTick");
        int count = Math.Min(xs.Count, Math.Min(ys.Count, ticks.Count));
        for (int k = 0; k < count; k++)
        {
            lastSettle[new Point16((short)xs[k], (short)ys[k])] = ticks[k];
        }
    }

    public override void OnWorldUnload()
    {
        worldTick = 0;
        lastSettle.Clear();
    }
}
