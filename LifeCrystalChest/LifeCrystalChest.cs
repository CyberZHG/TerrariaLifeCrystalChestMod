using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using LifeCrystalChest.Common.Systems;

namespace LifeCrystalChest;

public class LifeCrystalChest : Mod
{
    public override void HandlePacket(BinaryReader reader, int whoAmI)
    {
        byte msg = reader.ReadByte();

        switch (msg)
        {
            case LifeCrystalChestSystem.MsgSettleRequest:
            {
                int left = reader.ReadInt16();
                int top = reader.ReadInt16();
                if (Main.netMode == NetmodeID.Server)
                {
                    LifeCrystalChestSystem.Instance.Settle(left, top);
                }
                break;
            }
            default:
                Logger.Warn($"Unknown LifeCrystalChest packet type: {msg}");
                break;
        }
    }
}
