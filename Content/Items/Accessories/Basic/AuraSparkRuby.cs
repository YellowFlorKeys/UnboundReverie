using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.Basic
{
    public class AuraSparkRuby : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 32;
            Item.value = 1000;
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;

            Item.defense = 2;
            Item.masterOnly = true;
        }
        // Atributos de mejora
        public static readonly int jumpSpeedUp = 3;
        public static readonly float runSlowdownUp = 0.9f;
        public static readonly float moveSpeedUp = 5.7f;
        public static readonly float pickRateDown = 75f;
        public static readonly int lifeRegenUp = 4;
        public static readonly int manaRegenUp = 4;
        public static readonly int tileSpeedMulti = 2;

        public static readonly float reveriePercentDamageUp = 10f;
        public static readonly float reveriePercentAttackSpeedUp = 5f;
        public static readonly float reveriePercentCritChanceUp = 9f;
        public static readonly float genericPercentAttackSpeedUp = 33f;

        public static readonly long reverieMaxUp = 1000;
        public static readonly int reverieRegenUp = 2;

        /// <summary>
        /// Array de valores de los atributos de mejora para mostrar en la descripción del objeto.
        /// </summary>
        /// 

        public static readonly object[] TooltipValues =
        {
        jumpSpeedUp, runSlowdownUp, moveSpeedUp, pickRateDown, lifeRegenUp, manaRegenUp,
        tileSpeedMulti, reveriePercentDamageUp, reveriePercentAttackSpeedUp, reveriePercentCritChanceUp,
        genericPercentAttackSpeedUp, reverieMaxUp, reverieRegenUp,
        };
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += jumpSpeedUp;
            player.runSlowdown += runSlowdownUp;
            player.moveSpeed += moveSpeedUp;
            player.pickSpeed -= pickRateDown / 100f;

            player.lifeRegen += lifeRegenUp;
            player.manaRegen += manaRegenUp;
            player.tileSpeed *= tileSpeedMulti;

            player.autoReuseAllWeapons = true;

            player.GetDamage<ReverieDamageClass>() += reveriePercentDamageUp/100f;
            player.GetAttackSpeed<ReverieDamageClass>() += reveriePercentAttackSpeedUp/100f;
            player.GetCritChance<ReverieDamageClass>() += reveriePercentCritChanceUp;
            player.GetAttackSpeed<GenericDamageClass>() += genericPercentAttackSpeedUp/100f;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += reverieMaxUp;
            modPlayer.ReverieRegen += reverieRegenUp;

            player.buffImmune[BuffID.Confused] = true;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DirtBlock, 9);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
