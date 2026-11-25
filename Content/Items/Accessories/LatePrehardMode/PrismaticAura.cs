using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using UnboundReverie.Common.Players;
using UnboundReverie.Common.Players.Parrys;
using UnboundReverie.Common.Players.Grazes;

namespace UnboundReverie.Content.Items.Accessories.LatePrehardMode
{
    public class PrismaticAura : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 200000;
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;

            Item.defense = 22;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }


        // 34 atributos de mejora
        public static readonly int jumpSpeedUp = 15;
        public static readonly int jumpHeightUp = 40;
        public static readonly float runSlowdownUp = 40f;
        public static readonly float moveSpeedUp = 10f;
        public static readonly float pickRateDown = 90f;
        public static readonly int maxFallSpeedUp = 25;
        public static readonly int blockRangeUp = 50;

        public static readonly int lifeRegenUp = 12;
        public static readonly int lifeRegenCountUp = 105;
        public static readonly float lifeRegenTimeMulti = 3f;
        public static readonly int lifeMaxUp = 150;
        public static readonly int thornsUp = 15;
        public static readonly int enduranceUp = 20;
        public static readonly float lifeStealUp = 25f;

        public static readonly float manaCostDown = 50f;
        public static readonly int manaRegenUp = 30;
        public static readonly int manaRegenCountUp = 120;
        public static readonly int manaMaxUp = 150;

        public static readonly int tileSpeedMulti = 2;
        public static readonly int immuneTimeUp = 2;
        public static readonly float whipRangeUp = 100f;
        public static readonly int maxMinionsUp = 2;
        public static readonly int maxTurretsUp = 3;

        public static readonly float summonPercentDamageUp = 15f;
        public static readonly float reveriePercentDamageUp = 25f;
        public static readonly float reveriePercentAttackSpeedUp = 40f;
        public static readonly float reveriePercentCritChanceUp = 60f;
        public static readonly float genericPercentDamageUp = 15f;
        public static readonly float genericPercentCritChanceUp = 40f;
        public static readonly float genericPercentAttackSpeedUp = 80f;
        public static readonly int armorPierceMulti = 4;

        public static readonly long reverieMaxUp = 270000;
        public static readonly int reverieRegenUp = 560;

        public static readonly int parryDurationBonusUp = 45;
        public static readonly int parryCooldownDrop = 3;

        public static readonly int parryResourceBonusUp = 20;
        public static readonly int parryResourceMaxUp = 200;
        public static readonly int DreamOsmoticForceUp = 50;
        public static readonly int DreamOverdrivenForceUp = 100;

        public static readonly float grazeRadiusBonusUp = 12f;
        public static readonly float grazePowerRaise = 0.5f;
        /// <summary>
        /// Arreglo de valores de los atributos de mejora para mostrar en la descripción del objeto.
        /// </summary>
        public static readonly object[] TooltipValues =
        {
        jumpSpeedUp, jumpHeightUp, runSlowdownUp, moveSpeedUp, pickRateDown, //4
        maxFallSpeedUp, blockRangeUp, lifeRegenUp, lifeRegenCountUp, lifeRegenTimeMulti, //9
        lifeMaxUp, lifeStealUp, enduranceUp, thornsUp, manaRegenUp, manaRegenCountUp, //15
        manaMaxUp, tileSpeedMulti, reveriePercentDamageUp, reveriePercentAttackSpeedUp, reveriePercentCritChanceUp, //20
        genericPercentDamageUp, genericPercentCritChanceUp, genericPercentAttackSpeedUp, //23
        summonPercentDamageUp, armorPierceMulti, maxMinionsUp, maxTurretsUp, whipRangeUp, //28
        reverieMaxUp, reverieRegenUp, parryDurationBonusUp, parryCooldownDrop, parryResourceBonusUp, //33
        parryResourceMaxUp, DreamOsmoticForceUp, DreamOverdrivenForceUp //36
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += jumpSpeedUp;
            Player.jumpHeight += jumpHeightUp;
            player.runSlowdown += runSlowdownUp/100f;
            player.runAcceleration *= 2f;
            player.moveSpeed += moveSpeedUp;
            player.pickSpeed -= pickRateDown/100f;
            player.maxFallSpeed += maxFallSpeedUp;
            player.blockRange += blockRangeUp;

            player.lifeRegen += lifeRegenUp;
            player.lifeRegenCount += lifeRegenCountUp;
            player.lifeRegenTime *= lifeRegenTimeMulti;
            player.manaCost -= manaCostDown/100f;
            player.manaRegen += manaRegenUp;
            player.manaRegenCount += manaRegenCountUp;
            player.statLifeMax2 += lifeMaxUp;
            player.statManaMax2 += manaMaxUp;
            player.thorns += thornsUp;
            player.endurance += enduranceUp/100f;
            player.lifeSteal += lifeStealUp/100f;

            player.whipRangeMultiplier += whipRangeUp/100f;
            player.maxMinions += maxMinionsUp;
            player.maxTurrets += maxTurretsUp;
            player.GetDamage<SummonDamageClass>() += summonPercentDamageUp/100f;


            player.shimmerImmune = true;
            player.lavaImmune = true;
            player.noKnockback = true;
            player.autoReuseAllWeapons = true;
            player.waterWalk2 = true;
            player.buffImmune[BuffID.Confused] = true;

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

            player.tileSpeed *= tileSpeedMulti;

            // Mejora del parry
            // Obtiene la instancia del mod player DreamParry:
            var parryPlayer = player.GetModPlayer<DreamParry>();
            // Aumenta la duración del parry en Ticks
            parryPlayer.ParryDurationBonus += parryDurationBonusUp;
            // Reduce el cooldown en Ticks:
            parryPlayer.ParryCooldownBonus -= parryCooldownDrop;
            // Aumenta el daño reflejado (según mana máxima)
            parryPlayer.ReflectDamageBonus += (player.statManaMax2 + (int)player.thorns)*2;

            var parryCharge = player.GetModPlayer<DreamParryCharge>();
            parryCharge.ParryResourceBonus += parryResourceBonusUp;
            parryCharge.MaxParryResource += parryResourceMaxUp;
            parryCharge.DreamOsmoticForce += DreamOsmoticForceUp;
            parryCharge.DreamOverdrivenForce += DreamOverdrivenForceUp;

            var grazePlayer = player.GetModPlayer<GrazingPlayer>();
            grazePlayer.grazeRadiusBonus += grazeRadiusBonusUp;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.ShadowKey);
            recipe.AddIngredient(Mod, "TidalAura");
            recipe.AddIngredient(Mod, "ShadeMaker");
            recipe.AddIngredient(Mod, "LightPlate");
            recipe.AddIngredient(Mod, "HeatDisk");
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

