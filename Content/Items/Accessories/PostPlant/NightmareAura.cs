using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Common.Players.Grazes;
using UnboundReverie.Common.Players.Parrys;

namespace UnboundReverie.Content.Items.Accessories.PostPlant
{
    public class NightmareAura : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 3000000;
            Item.rare = ItemRarityID.Cyan;
            Item.accessory = true;

            Item.defense = 46;
            Item.lifeRegen = 10;
            Item.masterOnly = true;
        }

        // Atributos de mejora
        public static readonly float jumpSpeedUp = 15;
        public static readonly int jumpHeightUp = 40;
        public static readonly float runSlowdownMulti = 5.4f;
        public static readonly float runAccelerationMulti = 6.9f;
        public static readonly float moveSpeedUp = 13f;
        public static readonly float pickRateDown = 90f;
        public static readonly float maxFallSpeedUp = 26;

        public static readonly int blockRangeUp = 50;

        public static readonly int lifeRegenUp = 50;
        public static readonly int lifeRegenCountUp = 540;
        public static readonly float lifeRegenTimeMulti = 9f;
        public static readonly int lifeMaxUp = 250;
        public static readonly int thornsUp = 150;
        public static readonly float enduranceUp = 30;
        public static readonly float lifeStealUp = 100f;

        public static readonly float manaCostDown = 50f;
        public static readonly int manaRegenUp = 270;
        public static readonly int manaRegenCountUp = 240;
        public static readonly int manaMaxUp = 150;

        public static readonly float tileSpeedMulti = 2;

        public static readonly int immuneTimeUp = 4;

        public static readonly float whipRangeUp = 100f;
        public static readonly int maxMinionsUp = 7;
        public static readonly int maxTurretsUp = 9;
        public static readonly float summonPercentDamageUp = 35f;

        public static readonly float reveriePercentDamageUp = 60f;
        public static readonly float reveriePercentAttackSpeedUp = 90f;
        public static readonly float reveriePercentCritChanceUp = 100f;
        public static readonly float genericPercentDamageUp = 55f;
        public static readonly float genericPercentCritChanceUp = 70f;
        public static readonly float genericPercentAttackSpeedUp = 170f;
        public static readonly float armorPierceMulti = 25;
        public static readonly long reverieMaxUp = 1500000;
        public static readonly int reverieRegenUp = 3000;
        public static readonly int parryDurationBonusUp = 120;
        public static readonly int parryCooldownDrop = 9;

        public static readonly int parryResourceBonusUp = 110;
        public static readonly int parryResourceMaxUp = 900;
        public static readonly int DreamOsmoticForceUp = 200;
        public static readonly int DreamOverdrivenForceUp = 400;

        public static readonly int grazeRadiusBonusUp = 21;
        public static readonly float grazePowerRaise = 2f;

        public static readonly object[] tooltipValues = { //35
            jumpSpeedUp, jumpHeightUp,
            runSlowdownMulti, runAccelerationMulti,
            moveSpeedUp, pickRateDown,
            maxFallSpeedUp, blockRangeUp,
            lifeRegenUp, lifeRegenCountUp,
            lifeRegenTimeMulti, lifeMaxUp,
            thornsUp, enduranceUp,
            lifeStealUp, manaCostDown,
            manaRegenUp, manaRegenCountUp,
            manaMaxUp, tileSpeedMulti,
            whipRangeUp,
            maxMinionsUp, maxTurretsUp,
            summonPercentDamageUp, reveriePercentDamageUp,
            reveriePercentAttackSpeedUp, reveriePercentCritChanceUp,
            genericPercentDamageUp, genericPercentCritChanceUp,
            genericPercentAttackSpeedUp, armorPierceMulti,
            reverieMaxUp, reverieRegenUp,
            parryDurationBonusUp, parryCooldownDrop //till index 34
            };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(tooltipValues);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += jumpSpeedUp;
            Player.jumpHeight += jumpHeightUp;

            player.moveSpeed += moveSpeedUp;
            player.pickSpeed -= pickRateDown/100f;
            player.maxFallSpeed += maxFallSpeedUp;
            player.blockRange += blockRangeUp;
            player.tileSpeed += tileSpeedMulti;

            player.lifeRegen += lifeRegenUp;
            player.lifeRegenCount += lifeRegenCountUp;
            player.lifeRegenTime *= lifeRegenTimeMulti;
            player.manaCost -= manaCostDown/100f;
            player.manaRegen += manaRegenUp;
            player.manaRegenCount += manaRegenCountUp;
            player.statLifeMax2 += manaMaxUp;
            player.statManaMax2 += manaMaxUp;
            player.endurance += enduranceUp/100f;
            player.lifeSteal += lifeStealUp;
            player.thorns += thornsUp;

            player.tileSpeed *= tileSpeedMulti;

            player.whipRangeMultiplier += whipRangeUp / 100f;
            player.maxMinions += maxMinionsUp;
            player.maxTurrets += maxTurretsUp;
            player.GetDamage<SummonDamageClass>() += summonPercentDamageUp / 100f;
            player.GetArmorPenetration<SummonDamageClass>() += thornsUp;

            player.GetDamage<ReverieDamageClass>() += reveriePercentDamageUp/100f;
            player.GetAttackSpeed<ReverieDamageClass>() += reveriePercentAttackSpeedUp/100f;
            player.GetCritChance<ReverieDamageClass>() += reveriePercentCritChanceUp;
            player.GetDamage<GenericDamageClass>() += genericPercentDamageUp / 100f;
            player.GetCritChance<GenericDamageClass>() += genericPercentCritChanceUp;
            player.GetAttackSpeed<GenericDamageClass>() += genericPercentAttackSpeedUp / 100f;
            player.GetArmorPenetration<GenericDamageClass>() *= armorPierceMulti;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += reverieMaxUp;
            modPlayer.ReverieRegen += reverieRegenUp;

            player.buffImmune[BuffID.Confused] = true;

            // Mejora del parry
            // Obtiene la instancia del mod player DreamParry:
            var parryPlayer = player.GetModPlayer<DreamParry>();
            // Aumenta la duración del parry en Ticks
            parryPlayer.ParryDurationBonus += parryDurationBonusUp;
            // Reduce el cooldown en Ticks:
            parryPlayer.ParryCooldownBonus -= parryCooldownDrop;
            // Aumenta el daño reflejado
            parryPlayer.ReflectDamageBonus += (player.statLifeMax2 + player.statManaMax2*2 + (int)player.thorns*3) * 2;

            var parryCharge = player.GetModPlayer<DreamParryCharge>();
            parryCharge.ParryResourceBonus += parryResourceBonusUp;
            parryCharge.MaxParryResource += parryResourceMaxUp;
            parryCharge.DreamOsmoticForce += DreamOsmoticForceUp;
            parryCharge.DreamOverdrivenForce += DreamOverdrivenForceUp;

            var grazePlayer = player.GetModPlayer<GrazingPlayer>();
            grazePlayer.grazeRadiusBonus += grazeRadiusBonusUp;

            player.shimmerImmune = true;
            player.lavaImmune = true;
            player.noKnockback = true;
            player.autoReuseAllWeapons = true;
            player.waterWalk2 = true;
            player.buffImmune[BuffID.Confused] = true;
        }
        public static void PostUpdateRunSpeeds(Player player)
        {

            player.runAcceleration *= runAccelerationMulti;

            player.runSlowdown += runSlowdownMulti;
            player.runSlowdown *= runSlowdownMulti;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.GolemMasterTrophy);
            recipe.AddIngredient(Mod, "DreamcatcherAura");
            recipe.AddIngredient(Mod, "HellWaters");
            recipe.AddIngredient(Mod, "ShadowLight");
            recipe.AddIngredient(Mod, "DarkFlare");
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}

