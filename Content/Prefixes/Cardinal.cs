using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Prefixes
{
	// This class serves as an example for declaring item 'prefixes', or 'modifiers' in other words.
	public class Cardinal : ModPrefix
	{
		// We declare a custom *virtual* property here, so that another type, ExampleDerivedPrefix, could override it and change the effective power for itself.
		public virtual float Power => 1f;
		public virtual float RollLuck => 1f;

		// Change your category this way, defaults to PrefixCategory.Custom. Affects which items can get this prefix.
		public override PrefixCategory Category => PrefixCategory.AnyWeapon;

		// See documentation for vanilla weights and more information.
		// In case of multiple prefixes with similar functions this can be used with a switch/case to provide different chances for different prefixes
		// Note: a weight of 0f might still be rolled. See CanRoll to exclude prefixes.
		// Note: if you use PrefixCategory.Custom, actually use ModItem.ChoosePrefix instead.
		public override float RollChance(Item item)
		{
			return RollLuck*0.66f;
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
			knockbackMult *= 1f + 2f * Power;
			//scaleMult *= 1f + 0.6f * Power;
			useTimeMult *= 1f - 0.25f * Power;
			shootSpeedMult *= 1f + 0.8f * Power;
			damageMult *= 1f + 1.3f * Power;
			critBonus += 50 * (int)Power;
			scaleMult *= 1f + 1.3f * Power;
		}

		// Modify the cost of items with this modifier with this function.
		public override void ModifyValue(ref float valueMult)
		{
			valueMult *= 1f + 1f * Power;
		}

		// This is used to modify most other stats of items which have this modifier.
		public override void Apply(Item item)
		{
			item.ArmorPenetration += 50 + (int)(100 * Power);
		}

		// This prefix doesn't affect any non-standard stats, so these additional tooltiplines aren't actually necessary, but this pattern can be followed for a prefix that does affect other stats.
		public override IEnumerable<TooltipLine> GetTooltipLines(Item item)
		{
			// Due to inheritance, this code runs for ExamplePrefix and ExampleDerivedPrefix. We add 2 tooltip lines, the first is the typical prefix tooltip line showing the stats boost, while the other is just some additional flavor text.

			// The localization key for Mods.ExampleMod.Prefixes.PowerTooltip uses a special format that will automatically prefix + or - to the value.
			// This shared localization is formatted with the Power value, resulting in different text for ExamplePrefix and ExampleDerivedPrefix.
			// This results in "+1 Power" for ExamplePrefix and "+2 Power" for ExampleDerivedPrefix.
			// Power isn't an actual stat, the effects of Power are already shown in the "+X% damage" tooltip, so this example is purely educational.

			yield return new TooltipLine(Mod, "PrefixArmorPierce", Pierce.Format(item.ArmorPenetration))
			{
				IsModifier = true, // Sets the color to the positive modifier color.
			};


			// If possible and suitable, try to reuse the name identifier and translation value of Terraria prefixes. For example, this code uses the vanilla translation for the word defense, resulting in "-5 defense". Note that IsModifierBad is used for this bad modifier.
			/*yield return new TooltipLine(Mod, "PrefixAccDefense", "-5" + Lang.tip[25].Value) {
				IsModifier = true,
				IsModifierBad = true,
			};*/
		}

		// PowerTooltip is shared between ExamplePrefix and ExampleDerivedPrefix. 
		public static LocalizedText Pierce { get; private set; }


		// AdditionalTooltip shows off how to do the inheritable localized properties approach. This is necessary this this example uses inheritance and we want different translations for each inheriting class. https://github.com/tModLoader/tModLoader/wiki/Localization#inheritable-localized-properties

		public override void SetStaticDefaults()
		{
			// this.GetLocalization is not used here because we want to use a shared key
			Pierce = Mod.GetLocalization($"{LocalizationCategory}.{nameof(Pierce)}");
			// This seemingly useless code is required to properly register the key for AdditionalTooltip
			_ = Pierce;
			
		}
	}
}
