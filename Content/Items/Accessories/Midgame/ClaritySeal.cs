using rail;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Items.Accessories.Midgame
{
    public class ClaritySeal : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 90000;
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;

            Item.defense = 10;
            Item.lifeRegen = lifeRegenUp;
            Item.masterOnly = true;
        }

        public static readonly float MoveSpeedDown = 0.5f;
        public static readonly int lifeRegenUp = 60; // 30 per second

        public static readonly object[] tooltipValues =
        {
            MoveSpeedDown, lifeRegenUp
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(tooltipValues);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.moveSpeed *= MoveSpeedDown; // Reduces movement speed by 50%, useful for precise platforming
        }

        public static void PostUpdateRunSpeeds(Player player)
        {
            player.runAcceleration *= 2; // Makes the acceleration to be doubled to compensate for the move speed reduction
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.GoldBar, 1);
            recipe.AddIngredient(ItemID.SoulofFlight, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}


