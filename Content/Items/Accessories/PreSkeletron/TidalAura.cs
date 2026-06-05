using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Common.Players.Parrys;

namespace UnboundReverie.Content.Items.Accessories.PreSkeletron
{
    public class TidalAura : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 50000;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;

            Item.defense = 30;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }

        // 31 atributos de mejora
        public static readonly int jumpSpeedUp = 14;
        public static readonly int jumpHeightUp = 36;
        public static readonly float runSlowdownUp = 30f;
        public static readonly float moveSpeedUp = 8.4f;
        public static readonly float pickRateDown = 90f;
        public static readonly int maxFallSpeedUp = 24;

        public static readonly int blockRangeUp = 40;

        public static readonly int lifeRegenUp = 10;
        public static readonly int lifeRegenCountUp = 90;
        public static readonly float lifeRegenTimeMulti = 4f;
        public static readonly int lifeMaxUp = 100;
        public static readonly int enduranceUp = 20;
        public static readonly int thornsUp = 20;

        public static readonly int manaRegenUp = 25;
        public static readonly int manaRegenCountUp = 105;
        public static readonly int manaMaxUp = 100;

        public static readonly int tileSpeedMulti = 2;

        public static readonly float reveriePercentDamageUp = 35f;
        public static readonly float reveriePercentAttackSpeedUp = 30f;
        public static readonly float reveriePercentCritChanceUp = 40f;
        public static readonly float genericPercentDamageUp = 20f;
        public static readonly float genericPercentCritChanceUp = 25f;
        public static readonly float genericPercentAttackSpeedUp = 70f;
        public static readonly float summonPercentDamageUp = 20f;
        public static readonly int maxMinionsUp = 3;
        public static readonly int maxTurretsUp = 3;
        public static readonly float whipRangeUp = 100f;
        public static readonly long reverieMaxUp = 70000;
        public static readonly int reverieRegenUp = 160;
        public static readonly int parryDurationBonusUp = 20;
        public static readonly int parryCooldownDrop = 3;

        /// <summary>
        /// Arreglo de valores de los atributos de mejora para mostrar en la descripción del objeto.
        /// </summary>
        public static readonly object[] TooltipValues =
        {
        jumpSpeedUp, jumpHeightUp, runSlowdownUp, moveSpeedUp, pickRateDown, //4
        maxFallSpeedUp, blockRangeUp, lifeRegenUp, lifeRegenCountUp, lifeRegenTimeMulti, //9
        lifeMaxUp, enduranceUp, thornsUp, manaRegenUp, manaRegenCountUp, //14
        manaMaxUp, tileSpeedMulti, reveriePercentDamageUp, reveriePercentAttackSpeedUp, reveriePercentCritChanceUp, //19
        genericPercentDamageUp, genericPercentCritChanceUp, genericPercentAttackSpeedUp, //22
        summonPercentDamageUp, maxMinionsUp, maxTurretsUp, whipRangeUp, //26
        reverieMaxUp, reverieRegenUp, parryDurationBonusUp, parryCooldownDrop //30
        };
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += jumpSpeedUp;
            Player.jumpHeight += jumpHeightUp;
            player.runSlowdown += runSlowdownUp/100f;
            player.moveSpeed += moveSpeedUp;
            player.pickSpeed -= pickRateDown/100f;
            player.maxFallSpeed += maxFallSpeedUp;
            player.blockRange += blockRangeUp;

            player.lifeRegen += lifeRegenUp;
            player.lifeRegenCount += lifeRegenCountUp;
            player.lifeRegenTime *= lifeRegenTimeMulti;
            player.manaRegen += manaRegenUp;
            player.manaRegenCount += manaRegenCountUp;
            player.statLifeMax2 += lifeMaxUp;
            player.statManaMax2 += manaMaxUp;
            player.endurance += enduranceUp / 100f;
            player.thorns += thornsUp;

            player.whipRangeMultiplier += whipRangeUp / 100f;
            player.maxMinions += maxMinionsUp;
            player.maxTurrets += maxTurretsUp;
            player.GetDamage<SummonDamageClass>() += summonPercentDamageUp/100f;


            player.shimmerImmune = true;
            player.lavaImmune = true;
            player.noKnockback = true;
            player.autoReuseAllWeapons = true;

            player.GetDamage<ReverieDamageClass>() += reveriePercentDamageUp/100f;
            player.GetAttackSpeed<ReverieDamageClass>() += reveriePercentAttackSpeedUp/100f;
            player.GetCritChance<ReverieDamageClass>() += reveriePercentCritChanceUp;
            player.GetDamage<GenericDamageClass>() += genericPercentDamageUp / 100f;
            player.GetCritChance<GenericDamageClass>() += genericPercentCritChanceUp;
            player.GetAttackSpeed<GenericDamageClass>() += genericPercentAttackSpeedUp / 100f;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += reverieMaxUp;
            modPlayer.ReverieRegen += reverieRegenUp;

            player.buffImmune[BuffID.Confused] = true;

            player.tileSpeed *= tileSpeedMulti;
            // Mejora del parry
            // Obtiene la instancia del mod player DreamParry:
            var parryPlayer = player.GetModPlayer<DreamParry>();
            // Aumenta la duración del parry en Ticks
            parryPlayer.ParryDurationBonus += parryDurationBonusUp;
            // Reduce el cooldown en Ticks:
            parryPlayer.ParryCooldownBonus -= parryCooldownDrop;
            // Aumenta el daño reflejado (según mana máxima y espinas)
            parryPlayer.ReflectDamageBonus += player.statManaMax2 + (int)player.thorns;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.QueenBeeMasterTrophy);
            recipe.AddIngredient(Mod, "NukeAura");
            recipe.AddIngredient(Mod, "AerialController");
            recipe.AddIngredient(Mod, "SupportCircle");
            recipe.AddIngredient(Mod, "WaveStopper");
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

