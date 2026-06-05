using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.Basic
{
    public class MetalPowerAura : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 32;
            Item.value = 5000;
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;

            Item.defense = 8;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }

        // Atributos de mejora
        public static readonly int jumpSpeedUp = 8;
        public static readonly int jumpHeightUp = 21;
        public static readonly float runSlowdownUp = 50f;
        public static readonly float moveSpeedUp = 6.9f;
        public static readonly float pickRateDown = 90f;

        public static readonly int lifeRegenUp = 6;
        public static readonly int lifeRegenCountUp = 90;
        public static readonly float lifeRegenTimeMulti = 2f;
        public static readonly int lifeMaxUp = 50;

        public static readonly int manaRegenUp = 10;
        public static readonly int manaRegenCountUp = 90;
        public static readonly int manaMaxUp = 50;

        public static readonly int tileSpeedMulti = 2;

        public static readonly float reveriePercentDamageUp = 12f;
        public static readonly float reveriePercentAttackSpeedUp = 10f;
        public static readonly float reveriePercentCritChanceUp = 12f;
        public static readonly float genericPercentAttackSpeedUp = 50f;

        public static readonly long reverieMaxUp = 6000;
        public static readonly int reverieRegenUp = 12;

        /// <summary>
        /// Array de valores de los atributos de mejora para mostrar en la descripción del objeto.
        /// </summary>
        /// 
        public static readonly object[] TooltipValues =
        {
        jumpSpeedUp, jumpHeightUp, runSlowdownUp, moveSpeedUp, pickRateDown, lifeRegenUp, lifeRegenCountUp, 
        lifeRegenTimeMulti, lifeMaxUp, manaRegenUp, manaRegenCountUp, manaMaxUp, 
        tileSpeedMulti, reveriePercentDamageUp, reveriePercentAttackSpeedUp, reveriePercentCritChanceUp,
        genericPercentAttackSpeedUp, reverieMaxUp, reverieRegenUp
        };
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += jumpSpeedUp;
            Player.jumpHeight += jumpHeightUp;
            player.runSlowdown += runSlowdownUp/100f;
            player.moveSpeed += moveSpeedUp;
            player.pickSpeed -= pickRateDown;

            player.lifeRegen += lifeRegenUp;
            player.lifeRegenCount += manaRegenUp;
            player.lifeRegenTime *= lifeRegenTimeMulti;
            player.manaRegen += manaRegenUp;
            player.manaRegenCount += manaRegenCountUp;
            player.statLifeMax2 += lifeMaxUp;
            player.statManaMax2 += manaMaxUp;
            player.tileSpeed *= tileSpeedMulti;

            player.autoReuseAllWeapons = true;

            player.GetDamage<ReverieDamageClass>() += reveriePercentDamageUp / 100f;
            player.GetAttackSpeed<ReverieDamageClass>() += reveriePercentAttackSpeedUp / 100f;
            player.GetCritChance<ReverieDamageClass>() += reveriePercentCritChanceUp;
            player.GetAttackSpeed<GenericDamageClass>() += genericPercentAttackSpeedUp / 100f;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += reverieMaxUp;
            modPlayer.ReverieRegen += reverieRegenUp;

            player.buffImmune[BuffID.Confused] = true;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DemoniteBar);
            recipe.AddIngredient(Mod, "AuraSparkRuby");
            recipe.AddIngredient(Mod, "BioHandcuffs");
            recipe.AddIngredient(Mod, "DeathNecklace");
            recipe.AddIngredient(Mod, "EarthBuckler");
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
