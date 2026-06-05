using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Common.Players.Grazes;
using UnboundReverie.Common.Players.Parrys;

namespace UnboundReverie.Content.Items.Accessories.PillarTier
{
    public class DreamDeityAura : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 10000000;
            Item.rare = ItemRarityID.Purple;
            Item.accessory = true;

            Item.defense = 252;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }

        public static readonly float jumpSpeedUp = 25;
        public static readonly int jumpHeightUp = 45;
        public static readonly float runSlowdownMulti = 7.5f;
        public static readonly float runAccelerationMulti = 11f;
        public static readonly float moveSpeedUp = 12f;
        public static readonly float pickRateDown = 90f;
        public static readonly float maxFallSpeedUp = 27;

        public static readonly int blockRangeUp = 60;
        public static readonly float tileSpeedMulti = 2f;

        public static readonly int lifeRegenUp = 100;
        public static readonly int lifeRegenCountUp = 3000;
        public static readonly float lifeRegenTimeMulti = 15f;
        public static readonly float manaCostDown = 67f;
        public static readonly int manaRegenUp = 690;
        public static readonly int manaRegenCountUp = 9600;
        public static readonly int lifeMaxUp = 500;
        public static readonly int manaMaxUp = 300;
        public static readonly float enduranceUp = 50f;
        public static readonly float lifeStealUp = 250f;
        public static readonly int thornsUp = 9000;

        public static readonly float whipRangeUp = 100f;
        public static readonly int maxMinionsUp = 9;
        public static readonly int maxTurretsUp = 11;
        public static readonly float summonPercentDamageUp = 25f;
        public static readonly float summonArmorPierceUp = 65535;

        public static readonly float reverieDamageUp = 2f;
        public static readonly float reverieAttackSpeedUp = 1.67f;
        public static readonly float reverieCritChanceUp = 2f;
        public static readonly float genericDamageUp = 1.25f;
        public static readonly float genericCritChanceUp = 1.5f;
        public static readonly float genericAttackSpeedUp = 2.5f;
        public static readonly float genericArmorPierceMulti = 1000;
        public static readonly int maxReverieUp = 9000000;
        public static readonly int reverieRegenUp = 45000;
        public static readonly int reverieRegenMulti = 2;
        public static readonly int parryDurationUp = 150;
        public static readonly int parryCooldownDown = 12;
        public static readonly int immuneTimeUp = 5;

        public static readonly int parryResourceBonusUp = 100;
        public static readonly int parryResourceMaxUp = 2400;
        public static readonly int DreamOsmoticForceUp = 900;
        public static readonly int DreamOverdrivenForceUp = 1400;

        public static readonly int grazeRadiusBonusUp = 24;
        public static readonly float grazePowerRaise = 4f;

        public static readonly object[] TooltipValue =
        {
            jumpSpeedUp, jumpHeightUp, runSlowdownMulti, runAccelerationMulti, moveSpeedUp, pickRateDown, maxFallSpeedUp, blockRangeUp, // 8
            tileSpeedMulti, lifeRegenUp, lifeRegenCountUp, lifeRegenTimeMulti, manaCostDown, manaRegenUp, manaRegenCountUp, lifeMaxUp, // 16
            manaMaxUp, enduranceUp, lifeStealUp, thornsUp, whipRangeUp, maxMinionsUp, maxTurretsUp, summonPercentDamageUp, summonArmorPierceUp, // 25
            reverieDamageUp, reverieAttackSpeedUp, reverieCritChanceUp, genericDamageUp, genericCritChanceUp, genericAttackSpeedUp, genericArmorPierceMulti, // 32
            maxReverieUp, reverieRegenUp, reverieRegenMulti, parryDurationUp, parryCooldownDown
        }; // 

        public override Terraria.Localization.LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValue);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += jumpSpeedUp;
            Player.jumpHeight += jumpHeightUp;

            player.moveSpeed += moveSpeedUp;
            player.pickSpeed -= pickRateDown/100f;
            player.maxFallSpeed += maxFallSpeedUp;
            player.blockRange += blockRangeUp;
            player.tileSpeed += tileSpeedMulti;
            player.tileSpeed *= tileSpeedMulti;

            player.lifeRegen += lifeRegenUp;
            player.lifeRegenCount += lifeRegenCountUp;
            player.lifeRegenTime *= lifeRegenTimeMulti;
            player.manaCost -= manaCostDown/100f;
            player.manaRegen += manaRegenUp;
            player.manaRegenCount += manaRegenCountUp;
            player.statLifeMax2 += lifeMaxUp;
            player.statManaMax2 += manaMaxUp;
            player.endurance += enduranceUp/100f;
            player.lifeSteal += lifeStealUp;
            player.thorns += thornsUp;

            player.whipRangeMultiplier += whipRangeUp/100f;
            player.maxMinions += maxMinionsUp;
            player.maxTurrets += maxTurretsUp;
            player.GetDamage<SummonDamageClass>() += summonPercentDamageUp/100f;
            player.GetArmorPenetration<SummonDamageClass>() += summonArmorPierceUp;

            player.GetDamage<ReverieDamageClass>() += reverieDamageUp;
            player.GetAttackSpeed<ReverieDamageClass>() += reverieAttackSpeedUp;
            player.GetCritChance<ReverieDamageClass>() *= reverieCritChanceUp;

            player.GetDamage<GenericDamageClass>() += genericDamageUp;
            player.GetCritChance<GenericDamageClass>() *= genericCritChanceUp;
            player.GetAttackSpeed<GenericDamageClass>() += genericAttackSpeedUp;
            player.GetArmorPenetration<GenericDamageClass>() *= genericArmorPierceMulti;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += maxReverieUp;
            modPlayer.ReverieRegen += reverieRegenUp;



            // Mejora del parry
            // Obtiene la instancia del mod player DreamParry:
            var parryPlayer = player.GetModPlayer<DreamParry>();
            // Aumenta la duración del parry en Ticks
            parryPlayer.ParryDurationBonus += parryDurationUp;
            // Reduce el cooldown en Ticks: 
            parryPlayer.ParryCooldownBonus -= parryCooldownDown;
            // Aumenta el daño reflejado (según vida máxima y demás)
            parryPlayer.ReflectDamageBonus += (player.statLifeMax2*2 + (int)player.thorns*16 + player.statManaMax2*4 + player.statDefense * 9) * 3;

            //player.immuneTime += immuneTimeUp;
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
            player.meleeScaleGlove = true;
            player.yoyoGlove = true;
            player.yoyoString = true;
            player.kbGlove = true;
            player.ammoCost80 = true;
            player.magicQuiver = true;
        }

        public static void PostUpdateRunSpeeds(Player player)
        {

            player.runSlowdown *= runSlowdownMulti;

            player.runSlowdown += runSlowdownMulti;
            player.runAcceleration *= runAccelerationMulti;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.MoonLordMasterTrophy);
            recipe.AddIngredient(Mod, "NightmareAura");
            recipe.AddIngredient(Mod, "NebulaStar");
            recipe.AddIngredient(Mod, "SolarBasher");
            recipe.AddIngredient(Mod, "StardustEnsemble");
            recipe.AddIngredient(Mod, "VortexMauler");
            recipe.AddIngredient(Mod, "DreamPlate");
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }
}

