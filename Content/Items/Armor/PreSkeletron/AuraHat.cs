using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Steamworks;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Common.Players.SetBonuses;

namespace UnboundReverie.Content.Items.Armor.PreSkeletron
{
    // This class shows an example of making a tall helmet using ArmorIDs.Head.Sets.IsTallHat.
    // Tall helmets like the Wizard Hat are drawn with slightly different logic, so be sure to consult an existing Head animation sprite.
    // If the drawing logic of IsTallHat is insufficient, modders can make a custom PlayerDrawLayer to manually draw instead.
    [AutoloadEquip(EquipType.Head)]
    public class AuraHat : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
            // Setting IsTallHat is the only special thing this item does.
            ArmorIDs.Head.Sets.IsTallHat[Item.headSlot] = true;
        }

        
        public static LocalizedText SetBonusText { get; private set; }

        // UpdateArmorSet allows you to give set bonuses to the armor.

        public static readonly float ManaCostIncreasePercent = 10f;
        public static readonly float CriticalDamageIncreasePercent = 20f;
        public static readonly float genericPercentCritChanceUp = 20f;
        public static readonly float genericPercentAttackRateUp = 20f;
        public static readonly int reverieRegenUp = 50;

        public static readonly object[] TooltipValues = 
            {
            genericPercentCritChanceUp, genericPercentAttackRateUp,
            reverieRegenUp,
            ManaCostIncreasePercent, CriticalDamageIncreasePercent
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);

        public override void UpdateArmorSet(Player player)
        {
            // This is the Setbonus tooltip:
            //  10% increased mana cost
            //  5% increased critical damage
            player.manaCost += ManaCostIncreasePercent / 100f; // Increases mana cost by 10%
            player.GetModPlayer<AuraSetBonus>().AuraSet = true;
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
            // También se genera una estela de dust alrededor del jugador.
            if (Main.rand.NextFloat() < 0.1f) // Aproximadamente un 10% de probabilidad cada frame.
            {
                // Los parámetros: posición, dimensiones, tipo de dust, velocidad, transparencia, escala.
                Dust.NewDust(
                    player.position,
                    player.width,
                    player.height,
                    DustID.SailfishBoots,
                    player.velocity.X * 2f,
                    player.velocity.Y * 2f,
                    192,
                    new Color(90, 255, 255),
                    0.1f);
            }
        }
        public override bool IsArmorSet(Item head, Item body, Item legs) //tier 1 armor set
        {
            return body.type == ModContent.ItemType<AuraPlate>() && legs.type == ModContent.ItemType<AuraLeggings>();
        }
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 24;
            Item.value = Item.sellPrice(gold: 2);
            Item.rare = ItemRarityID.Green;
            Item.defense = 9;
            Item.masterOnly = true;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<GenericDamageClass>() += genericPercentCritChanceUp/100f;
            player.GetAttackSpeed<GenericDamageClass>() += genericPercentAttackRateUp/100f;
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.ReverieRegen += reverieRegenUp;

            //Headset immunities
            player.buffImmune[BuffID.Confused] = true;
            player.buffImmune[BuffID.Silenced] = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.ShadowScale, 1);
            recipe.AddIngredient(ItemID.HellstoneBar, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
