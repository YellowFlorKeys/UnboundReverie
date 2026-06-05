using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Items.Accessories.Midgame
{
    public class TechnicianSeal : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 90000;
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;

            Item.defense = 6;
            Item.masterOnly = true;
        }

        public static readonly float attackSpeedDown = 0.5f;
        public static readonly float damageMulti = 2f;

        public static readonly object[] tooltipValues =
        {
            attackSpeedDown, damageMulti
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(tooltipValues);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<GenericDamageClass>() *= damageMulti;
            player.GetAttackSpeed<GenericDamageClass>() *= attackSpeedDown;

            // Increases damage by 100% but reduces attack speed by 50%, ideal for burst damage setups and for less fps drops
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SoulofLight, 1);
            recipe.AddIngredient(ItemID.SoulofNight, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}


