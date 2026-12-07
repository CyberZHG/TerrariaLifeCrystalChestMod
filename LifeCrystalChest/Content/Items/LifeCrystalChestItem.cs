using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using LifeCrystalChest.Content.Tiles;

namespace LifeCrystalChest.Content.Items;

public class LifeCrystalChestItem : ModItem
{
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<LifeCrystalChestTile>());
        Item.width = 28;
        Item.height = 24;
        Item.value = Item.sellPrice(gold: 1);
        Item.rare = ItemRarityID.Green;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.LifeCrystal, 20)
            .AddTile(TileID.WorkBenches)
            .Register();
    }
}
