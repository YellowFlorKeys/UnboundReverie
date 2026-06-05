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
    public class NukeAura : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 32;
            Item.value = 30000;
            Item.rare = ItemRarityID.Orange;
            Item.accessory = true;

            Item.defense = 18;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }

        public static readonly int jumpSpeedUp = 12;
        public static readonly int jumpHeightUp = 33;
        public static readonly float runSlowdownUp = 60f;
        public static readonly float moveSpeedUp = 7.5f;
        public static readonly float pickRateDown = 90f;

        public static readonly int lifeRegenUp = 8;
        public static readonly int lifeRegenCountUp = 90;
        public static readonly float lifeRegenTimeMulti = 2.5f;
        public static readonly int lifeMaxUp = 100;
        public static readonly float enduranceUp = 10f;

        public static readonly int manaRegenUp = 15;
        public static readonly int manaRegenCountUp = 135;
        public static readonly int manaMaxUp = 100;

        public static readonly int tileSpeedMulti = 2;

        public static readonly float reveriePercentDamageUp = 30f;
        public static readonly float reveriePercentAttackSpeedUp = 25f;
        public static readonly float reveriePercentCritChanceUp = 35f;
        public static readonly float genericPercentDamageUp = 15f;
        public static readonly float genericPercentCritChanceUp = 20f;
        public static readonly float genericPercentAttackSpeedUp = 60f;
        public static readonly long reverieMaxUp = 30000;
        public static readonly int reverieRegenUp = 75;

        /// <summary>
        /// Array de valores de los atributos de mejora para mostrar en la descripción del objeto.
        /// </summary>
        /// 
        public static readonly object[] TooltipValues =
        {
            jumpSpeedUp, jumpHeightUp, runSlowdownUp, moveSpeedUp, pickRateDown, lifeRegenUp, //5
            lifeRegenCountUp, lifeRegenTimeMulti, lifeMaxUp, enduranceUp, manaRegenUp, manaRegenCountUp, //11
            manaMaxUp, tileSpeedMulti, reveriePercentDamageUp, reveriePercentAttackSpeedUp, reveriePercentCritChanceUp, genericPercentDamageUp, //17
            genericPercentCritChanceUp, genericPercentAttackSpeedUp, reverieMaxUp, reverieRegenUp //21
        };
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += jumpSpeedUp;
            Player.jumpHeight += jumpHeightUp;
            player.runSlowdown += runSlowdownUp / 100f;
            player.moveSpeed += moveSpeedUp;
            player.pickSpeed -= pickRateDown;

            player.lifeRegen += lifeRegenUp;
            player.lifeRegenCount += lifeRegenCountUp;
            player.lifeRegenTime *= lifeRegenTimeMulti;
            player.manaRegen += lifeMaxUp;
            player.manaRegenCount += manaRegenUp;
            player.statLifeMax2 += manaRegenCountUp;
            player.statManaMax2 += manaMaxUp;
            player.endurance += enduranceUp / 100f;

            player.autoReuseAllWeapons = true;

            player.GetDamage<ReverieDamageClass>() += reveriePercentDamageUp/100f;
            player.GetAttackSpeed<ReverieDamageClass>() += reveriePercentAttackSpeedUp / 100f;
            player.GetCritChance<ReverieDamageClass>() += reveriePercentCritChanceUp;
            player.GetDamage<GenericDamageClass>() += genericPercentDamageUp / 100f;
            player.GetCritChance<GenericDamageClass>() += genericPercentCritChanceUp;
            player.GetAttackSpeed<GenericDamageClass>() += genericPercentAttackSpeedUp / 100f;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += reverieMaxUp;
            modPlayer.ReverieRegen += reverieRegenUp;

            player.buffImmune[BuffID.Confused] = true;

            player.tileSpeed *= tileSpeedMulti;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.EaterofWorldsMasterTrophy);
            recipe.AddIngredient(Mod, "MetalPowerAura");
            recipe.AddIngredient(Mod, "FieryPedant");
            recipe.AddIngredient(Mod, "PlasmaCrystal");
            recipe.AddIngredient(Mod, "BoomBeads");
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
