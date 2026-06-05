using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.PillarTier
{
    public class DreamPlate : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 750000;
            Item.rare = ItemRarityID.Red;
            Item.accessory = true;

            Item.defense = 8;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }

        public static readonly float reverieAttackRateUp = 75;
        public static readonly float reverieDamageUp = 60;
        public static readonly float reverieCritChanceUp = 90;
        public static readonly int reverieArmorPierceUp = 1200;
        public static readonly int lifeStealUp = 20;
        public static readonly long reverieRegenMulti = 2;

        public static readonly object[] TooltipValue = 
        {
        reverieAttackRateUp, reverieDamageUp,
        reverieCritChanceUp, reverieArmorPierceUp, 
        lifeStealUp, reverieRegenMulti
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValue);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed<ReverieDamageClass>() += reverieAttackRateUp/100f;
            player.GetDamage<ReverieDamageClass>() += reverieDamageUp/100f;
            player.GetCritChance<ReverieDamageClass>() += reverieCritChanceUp;
            player.GetArmorPenetration<ReverieDamageClass>() += reverieArmorPierceUp;
            player.lifeSteal += lifeStealUp;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.ReverieRegen *= reverieRegenMulti;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.LunarBar, 1);
            recipe.AddIngredient(ItemID.ChlorophyteBar, 1);
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }
}

