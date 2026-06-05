using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Items.Accessories.PillarTier
{
    public class LucidSigil : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 9000000;
            Item.rare = ItemRarityID.Red;
            Item.accessory = true;

            Item.defense = 135;
            Item.lifeRegen = LifeRegenUp;
            Item.masterOnly = true;
        }

        public static readonly float MoveSpeedDown = 0.2f;
        public static readonly float AccelerationUp = 5f;
        public static readonly int LifeRegenUp = 1000; // 500 per second

        public static readonly object[] tooltipValues =
        {
            MoveSpeedDown, LifeRegenUp, AccelerationUp
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(tooltipValues);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.moveSpeed *= MoveSpeedDown; // Reduces movement speed by 80%, useful for precise platforming
        }

        public static void PostUpdateRunSpeeds(Player player)
        {
            player.runAcceleration *= 5; // Makes the acceleration to be quintupled to compensate for the move speed reduction
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(Mod, "ClaritySeal");
            recipe.AddIngredient(ItemID.FragmentSolar, 1);
            recipe.AddIngredient(ItemID.FragmentVortex, 1);
            recipe.AddIngredient(ItemID.FragmentNebula, 1);
            recipe.AddIngredient(ItemID.FragmentStardust, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}


