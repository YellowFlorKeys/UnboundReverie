using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Common.Players.Grazes;
using UnboundReverie.Common.Players.Parrys;

namespace UnboundReverie.Content.Items.Accessories.Midgame
{
	public class DreamcatcherAura : ModItem
	{

		public override void SetDefaults()
		{
			Item.width = 32;
			Item.height = 32;
			Item.value = 510000;
			Item.rare = ItemRarityID.Lime;
			Item.accessory = true;

			Item.defense = 31;
			Item.lifeRegen = 1;
			Item.masterOnly = true;
		}
		// Atributos de mejora
		public static readonly float jumpSpeedUp = 15;
		public static readonly int jumpHeightUp = 40;
		public static readonly float runSlowdownMulti = 3f;
		public static readonly float runAccelerationMulti = 4f;
		public static readonly float moveSpeedUp = 11f;
		public static readonly float pickRateDown = 90f;
		public static readonly float maxFallSpeedUp = 27;
		public static readonly int blockRangeUp = 50;

		public static readonly int lifeRegenUp = 20;
		public static readonly int lifeRegenCountUp = 135;
		public static readonly float lifeRegenTimeMulti = 5f;
		public static readonly int lifeMaxUp = 150;

		public static readonly int thornsUp = 25;
		public static readonly float enduranceUp = 20;
		public static readonly float lifeStealUp = 30f;
		public static readonly float manaCostDown = 33f;
		public static readonly int manaRegenUp = 60;
		public static readonly int manaRegenCountUp = 240;
		public static readonly int manaMaxUp = 150;
		public static readonly float tileSpeedMulti = 2;
		public static readonly int immuneTimeUp = 3;
		public static readonly float whipRangeUp = 100f;
		public static readonly int maxMinionsUp = 3;
		public static readonly int maxTurretsUp = 4;
		public static readonly float summonPercentDamageUp = 18f;
		public static readonly float reveriePercentDamageUp = 30f;
		public static readonly float reveriePercentAttackSpeedUp = 70f;
		public static readonly float reveriePercentCritChanceUp = 90f;
		public static readonly float genericPercentDamageUp = 35f;
		public static readonly float genericPercentCritChanceUp = 35f;
		public static readonly float genericPercentAttackSpeedUp = 140f;
		public static readonly float armorPierceMulti = 9;
		public static readonly long reverieMaxUp = 900000;
		public static readonly int reverieRegenUp = 1800;
		public static readonly int parryDurationBonusUp = 90;
		public static readonly int parryCooldownDrop = 5;

		public static readonly int parryResourceBonusUp = 50;
		public static readonly int parryResourceMaxUp = 400;
		public static readonly int DreamOsmoticForceUp = 100;
		public static readonly int DreamOverdrivenForceUp = 200;

		public static readonly int grazeRadiusBonusUp = 18;
		public static readonly float grazePowerRaise = 1f;

		public static readonly object[] tooltipValues = { //37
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
			parryDurationBonusUp, parryCooldownDrop,
			grazePowerRaise, grazeRadiusBonusUp //till index 36
			};

		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(tooltipValues);

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			Player.jumpSpeed += jumpSpeedUp;
			Player.jumpHeight += jumpHeightUp;

			player.moveSpeed += moveSpeedUp;
			player.pickSpeed -= pickRateDown;
			player.maxFallSpeed += maxFallSpeedUp;
			player.blockRange += blockRangeUp;
			player.tileSpeed -= lifeRegenUp;

			player.lifeRegen += lifeRegenUp;
			player.lifeRegenCount += lifeRegenCountUp;
			player.lifeRegenTime *= lifeRegenTimeMulti;
			player.statLifeMax2 += lifeMaxUp;
			player.thorns += thornsUp;
			player.endurance += enduranceUp/100f;
			player.lifeSteal += lifeStealUp;
			player.statManaMax2 += manaMaxUp;
			player.manaCost -= manaCostDown/100f;
			player.manaRegen += manaRegenUp;
			player.manaRegenCount += manaRegenCountUp;

			player.tileSpeed *= tileSpeedMulti;

			player.whipRangeMultiplier += whipRangeUp/100f;
			player.maxMinions += maxMinionsUp;
			player.maxTurrets += maxTurretsUp;
			player.GetDamage<SummonDamageClass>() += summonPercentDamageUp/100f;

			player.GetDamage<ReverieDamageClass>() += reveriePercentDamageUp/100f;
			player.GetAttackSpeed<ReverieDamageClass>() += reveriePercentAttackSpeedUp/100f;
			player.GetCritChance<ReverieDamageClass>() += reveriePercentCritChanceUp;
			player.GetDamage<GenericDamageClass>() += genericPercentDamageUp/100f;
			player.GetCritChance<GenericDamageClass>() += genericPercentCritChanceUp;
			player.GetAttackSpeed<GenericDamageClass>() += genericPercentAttackSpeedUp/100f;
			player.GetArmorPenetration<GenericDamageClass>() *= armorPierceMulti;

			var modPlayer = player.GetModPlayer<ReveriePlayer>();
			modPlayer.MaxReverie2 += reverieMaxUp;
			modPlayer.ReverieRegen += reverieRegenUp;

			// Mejora del parry
			// Obtiene la instancia del mod player DreamParry:
			var parryPlayer = player.GetModPlayer<DreamParry>();
			// Aumenta la duración del parry en Ticks
			parryPlayer.ParryDurationBonus += parryDurationBonusUp;
			// Reduce el cooldown en Ticks:
			parryPlayer.ParryCooldownBonus -= parryCooldownDrop;
			// Aumenta el daño reflejado (según vida y mana máximas, y espinas)
			parryPlayer.ReflectDamageBonus += (player.statManaMax2 + player.statLifeMax2*2 + (int)player.thorns*3) * 9;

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
		/// <summary>
		/// This is called after the player's horizontal speeds are modified, which is sometime after PostUpdateMiscEffects is called, and right before the player's horizontal position is updated. Use this to modify maxRunSpeed, accRunSpeed, runAcceleration, and similar variables before the player moves forwards/backwards.
		/// </summary>
		public static void PostUpdateRunSpeeds(Player player)
		{

			player.runAcceleration *= runAccelerationMulti;
			
			player.runSlowdown += runSlowdownMulti;
			player.runSlowdown *= runSlowdownMulti;
		}
		public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ItemID.SkeletronPrimeMasterTrophy);
			recipe.AddIngredient(Mod, "PrismaticAura");
			recipe.AddIngredient(Mod, "MysticCoin");
			recipe.AddIngredient(Mod, "AuraArtifact");
			recipe.AddIngredient(Mod, "SoulBeads");
			recipe.AddTile(TileID.MythrilAnvil);
			recipe.Register();
		}
	}
}

