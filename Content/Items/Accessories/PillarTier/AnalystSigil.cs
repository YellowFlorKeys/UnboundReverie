using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Items.Accessories.PillarTier
{
    public class AnalystSigil : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 9000000;
            Item.rare = ItemRarityID.Red;
            Item.accessory = true;

            Item.defense = 10;
            Item.masterOnly = true;
        }

        public static readonly float attackSpeedDown = 0.25f;
        public static readonly float damageMulti = 4f;

        public static readonly object[] tooltipValues =
        {
            attackSpeedDown, damageMulti
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(tooltipValues);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<GenericDamageClass>() *= damageMulti;
            player.GetAttackSpeed<GenericDamageClass>() *= attackSpeedDown;

            // Increases damage by 300% but reduces attack speed by 75%, ideal for burst damage setups and for less fps drops
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(Mod, "TechnicianSeal");
            recipe.AddIngredient(ItemID.LunarBar, 1);
            recipe.AddIngredient(ItemID.ChlorophyteBar, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}


