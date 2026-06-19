using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Common.Players.SetBonuses;

namespace UnboundReverie.Content.Items.Armor.MidGame
{
    // This class shows an example of making a tall helmet using ArmorIDs.Head.Sets.IsTallHat.
    // Tall helmets like the Wizard Hat are drawn with slightly different logic, so be sure to consult an existing Head animation sprite.
    // If the drawing logic of IsTallHat is insufficient, modders can make a custom PlayerDrawLayer to manually draw instead.
    [AutoloadEquip(EquipType.Head)]
    public class DreamHat : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
            // Setting IsTallHat is the only special thing this item does.
            ArmorIDs.Head.Sets.IsTallHat[Item.headSlot] = true;

            SetBonusText = this.GetLocalization("SetBonus").WithFormatArgs(CriticalDamageIncreasePercent, ManaCostIncreasePercent);
        }

        public static LocalizedText SetBonusText { get; private set; }

        public static readonly float ManaCostIncreasePercent = 40f;
        public static readonly float CriticalDamageIncreasePercent = 75f;
        public static readonly float genericPercentCritChanceUp = 40f;
        public static readonly float genericPercentAttackRateUp = 50f;
        public static readonly int reverieRegenUp = 400;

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
            //  Double tap or hold DOWN/UP to toggle various armor shadow effects
            //  Increases mana cost by 40%
            //  100% increased critical damage

            // player.setBonus = SetBonusText.Format(Language.GetTextValue(Main.ReversedUpDownArmorSetBonuses ? "Key.UP" : "Key.DOWN"));

            player.manaCost += ManaCostIncreasePercent / 100f; // Increases mana cost by 40%
            player.GetModPlayer<DreamSetBonus>().DreamSet = true;

            player.GetModPlayer<BuffPlayer>().criticalDamageBonus += CriticalDamageIncreasePercent/100f;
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
        public override bool IsArmorSet(Item head, Item body, Item legs) //tier 3 armor set
        {
            return body.type == ModContent.ItemType<DreamBreastplate>() && legs.type == ModContent.ItemType<DreamLeggings>();
        }
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 24;
            Item.value = Item.sellPrice(gold: 9);
            Item.rare = ItemRarityID.Pink;
            Item.defense = 19;
            Item.masterOnly = true;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<GenericDamageClass>() += genericPercentCritChanceUp / 100f;
            player.GetAttackSpeed<GenericDamageClass>() += genericPercentAttackRateUp / 100f;
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.ReverieRegen += reverieRegenUp;

            //Headset immunities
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
            recipe.AddIngredient(ItemID.SoulofLight, 1);
            recipe.AddIngredient(ItemID.SoulofNight, 1);
            recipe.AddIngredient(ItemID.OrichalcumBar, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
