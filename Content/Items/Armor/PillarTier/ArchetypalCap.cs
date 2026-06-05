using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Common.Players.SetBonuses;

namespace UnboundReverie.Content.Items.Armor.PillarTier
{
    // This class shows an example of making a tall helmet using ArmorIDs.Head.Sets.IsTallHat.
    // Tall helmets like the Wizard Hat are drawn with slightly different logic, so be sure to consult an existing Head animation sprite.
    // If the drawing logic of IsTallHat is insufficient, modders can make a custom PlayerDrawLayer to manually draw instead.
    [AutoloadEquip(EquipType.Head)]
    public class ArchetypalCap : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
            // Setting IsTallHat is the only special thing this item does.
            ArmorIDs.Head.Sets.IsTallHat[Item.headSlot] = true;

            SetBonusText = this.GetLocalization("SetBonus").WithFormatArgs(CriticalDamageIncreasePercent, ManaCostIncreasePercent);
        }
        public static LocalizedText SetBonusText { get; private set; }

        public static readonly float ManaCostIncreasePercent = 100f;
        public static readonly float CriticalDamageIncreasePercent = 200f;
        public static readonly float genericPercentCritChanceUp = 150f;
        public static readonly float genericPercentAttackRateUp = 75f;
        public static readonly int reverieRegenUp = 30000;

        public static readonly object[] TooltipValues =
            {
            genericPercentCritChanceUp, genericPercentAttackRateUp,
            reverieRegenUp,
            ManaCostIncreasePercent, CriticalDamageIncreasePercent
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);

        // UpdateArmorSet allows you to give set bonuses to the armor.
        public override void UpdateArmorSet(Player player)
        {
            // This is the Setbonus tooltip:
            //   Double tap or hold DOWN/UP to toggle various armor shadow effects
            //   Doubles mana cost
            //   200% increased critical damage (triple damage)
            //   Halves Reverie Hitbox size
            
            player.manaCost += ManaCostIncreasePercent/100f; // Doubles mana cost
            player.GetModPlayer<ArchSetBonus>().ArchSet = true;
            player.GetModPlayer<BuffPlayer>().criticalDamageBonus += CriticalDamageIncreasePercent / 100f;//  200% increased critical damage (triple damage)
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            var tooltipLines = new TooltipLine(Mod, "SetBonus", $"{ManaCostIncreasePercent}% increased mana cost\n{CriticalDamageIncreasePercent}% increased critical damage");
            tooltips.Add(tooltipLines);
        }
        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawShadow = true;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs) //tier 5 armor set
        {
            return body.type == ModContent.ItemType<ArchetypalScales>() && legs.type == ModContent.ItemType<ArchetypalGreaves>();
        }
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 24;
            Item.value = Item.sellPrice(platinum: 1);
            Item.rare = ItemRarityID.Red;
            Item.masterOnly = true;
            Item.defense = 50;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<GenericDamageClass>() += genericPercentCritChanceUp/100f;
            player.GetAttackSpeed<GenericDamageClass>() += genericPercentAttackRateUp/100f;
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.ReverieRegen += reverieRegenUp;

            // Headset immunities
            player.buffImmune[BuffID.Confused] = true;
            player.buffImmune[BuffID.Silenced] = true;
            player.buffImmune[BuffID.Horrified] = true;
            player.buffImmune[BuffID.Blackout] = true;
            player.buffImmune[BuffID.ChaosState] = true;
            player.buffImmune[BuffID.Obstructed] = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.LunarBar, 1);
            recipe.AddIngredient(ItemID.FragmentStardust, 1);
            recipe.AddIngredient(ItemID.FragmentVortex, 1);
            recipe.AddIngredient(ItemID.FragmentNebula, 1);
            recipe.AddIngredient(ItemID.FragmentSolar, 1);
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }
}
