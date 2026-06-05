using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Prefixes
{
	// This class serves as an example for declaring item 'prefixes', or 'modifiers' in other words.
	public class Capital : ModPrefix
	{
		// We declare a custom *virtual* property here, so that another type, ExampleDerivedPrefix, could override it and change the effective power for itself.
		public virtual float Power => 1f;
		public virtual float RollLuck => 1f;

		// Change your category this way, defaults to PrefixCategory.Custom. Affects which items can get this prefix.
		public override PrefixCategory Category => PrefixCategory.Accessory;

		// See documentation for vanilla weights and more information.
		// In case of multiple prefixes with similar functions this can be used with a switch/case to provide different chances for different prefixes
		// Note: a weight of 0f might still be rolled. See CanRoll to exclude prefixes.
		// Note: if you use PrefixCategory.Custom, actually use ModItem.ChoosePrefix instead.
		public override float RollChance(Item item)
		{
			return RollLuck * 0.66f;
		}


		// Determines if it can roll at all.
		// Use this to control if a prefix can be rolled or not.
		public override bool CanRoll(Item item)
		{
			return true;
		}

		// Use this function to modify these stats for items which have this prefix:
		// Damage Multiplier, Knockback Multiplier, Use Time Multiplier, Scale Multiplier (Size), Shoot Speed Multiplier, Mana Multiplier (Mana cost), Crit Bonus.
		public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
		{
			// Note: these multipliers do nothing else than show the changes from ApplyAccessoryEffects in the tooltip
			// damageMult += 0.05f + 0.05f * Power;
			useTimeMult += 1f - 0.09f * Power;
			critBonus += 10 + (int)(10 * Power);
		}

		// Modify the cost of items with this modifier with this function.
		public override void ModifyValue(ref float valueMult)
		{
			valueMult *= 1f + 1.5f * Power;
		}

		public override void ApplyAccessoryEffects(Player player)
		{
			player.moveSpeed += 0.15f + 0.05f * Power;
			player.GetAttackSpeed(DamageClass.Generic) += 0.1f + 0.1f * Power;
			player.GetDamage(DamageClass.Generic) += 0.05f + 0.05f * Power;
			player.GetCritChance(DamageClass.Generic) += 10 + 10 * (int)Power;

		}

		// This is used to modify most other stats of items which have this modifier.
		public override void Apply(Item item)
		{
		   item.defense += 6 + (int)(6 * Power);
		}

		// This prefix doesn't affect any non-standard stats, so these additional tooltiplines aren't actually necessary, but this pattern can be followed for a prefix that does affect other stats.
		public override IEnumerable<TooltipLine> GetTooltipLines(Item item)
		{
			// Due to inheritance, this code runs for ExamplePrefix and ExampleDerivedPrefix. We add 2 tooltip lines, the first is the typical prefix tooltip line showing the stats boost, while the other is just some additional flavor text.
		   Player player = Main.LocalPlayer;
			// The localization key for Mods.ExampleMod.Prefixes.PowerTooltip uses a special format that will automatically prefix + or - to the value.
			// This shared localization is formatted with the Power value, resulting in different text for ExamplePrefix and ExampleDerivedPrefix.
			// This results in "+1 Power" for ExamplePrefix and "+2 Power" for ExampleDerivedPrefix.
			// Power isn't an actual stat, the effects of Power are already shown in the "+X% damage" tooltip, so this example is purely educational.

			// This localization is not shared with the inherited classes. ExamplePrefix and ExampleDerivedPrefix have their own translations for this line.
			// If possible and suitable, try to reuse the name identifier and translation value of Terraria prefixes. For example, this code uses the vanilla translation for the word defense, resulting in "-5 defense". Note that IsModifierBad is used for this bad modifier.
			/*yield return new TooltipLine(Mod, "PrefixAccDefense", "-5" + Lang.tip[25].Value) {
				IsModifier = true,
				IsModifierBad = true,
			};*/

			yield return new TooltipLine(Mod, "PrefixAccesoryDefense", Defense.Format(item.defense))
			{
				IsModifier = true, // Sets the color to the positive modifier color.
			};

			yield return new TooltipLine(Mod, "PrefixAccesoryMove", Move.Format(0.15f + 0.05f * Power))
			{
				IsModifier = true,
			};

			yield return new TooltipLine(Mod, "PrefixAccesoryDamage", Damage2.Format(0.05f + 0.05f * Power))
			{
				IsModifier = true, // Sets the color to the positive modifier color.
			};
		}

		// PowerTooltip is shared between ExamplePrefix and ExampleDerivedPrefix. 

		public static LocalizedText Defense { get; private set; }

		public static LocalizedText Move { get; private set; }

		public static LocalizedText Damage2 { get; private set; }

		// AdditionalTooltip shows off how to do the inheritable localized properties approach. This is necessary this this example uses inheritance and we want different translations for each inheriting class. https://github.com/tModLoader/tModLoader/wiki/Localization#inheritable-localized-properties

		public override void SetStaticDefaults()
		{
			// this.GetLocalization is not used here because we want to use a shared key

			Defense = Mod.GetLocalization($"{LocalizationCategory}.{nameof(Defense)}");

			Move = Mod.GetLocalization($"{LocalizationCategory}.{nameof(Move)}");

			Damage2 = Mod.GetLocalization($"{ LocalizationCategory}.{nameof(Damage2)}");

			// This seemingly useless code is required to properly register the key for AdditionalTooltip
			_ = Move;

			_ = Damage2;

		}
	}
}
