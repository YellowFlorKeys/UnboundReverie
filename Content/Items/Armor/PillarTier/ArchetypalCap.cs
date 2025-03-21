using Microsoft.Xna.Framework;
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
        }
        public static LocalizedText SetBonusText { get; private set; }

        // UpdateArmorSet allows you to give set bonuses to the armor.
        public override void UpdateArmorSet(Player player)
        {
            // This is the Setbonus tooltip:
            //   Double tap or hold DOWN/UP to toggle various armor shadow effects
            //   Doubles mana cost
            //   100% increased critical damage (quadruple damage)
            //   Halves Reverie Hitbox size
            
            player.manaCost += 1; // Doubles mana cost
            player.GetModPlayer<ArchSetBonus>().ArchSet = true;
            player.GetModPlayer<BuffPlayer>().criticalDamageBonus += 1f;//  100% increased critical damage (quadruple damage)
        }

        public override void ArmorSetShadows(Player player)
        {
            // En lugar de utilizar las sombras integradas (que entran en conflicto con otros mods),
            // se genera una estela de dust alrededor del jugador.
            if (Main.rand.NextFloat() < 0.3f) // Aproximadamente un 30% de probabilidad cada frame.
            {
                // Los parámetros: posición, dimensiones, tipo de dust, velocidad, transparencia, escala.
                Dust.NewDust(
                    player.position,
                    player.width,
                    player.height,
                    DustID.HallowedTorch,
                    player.velocity.X * 0.2f,
                    player.velocity.Y * 0.2f,
                    150,
                    new Color(180, 0, 0),
                    1f);
            }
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
            Item.defense = 65;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<GenericDamageClass>() += 0.5f;
            player.GetAttackSpeed<GenericDamageClass>() += 0.5f;
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.ReverieRegen += 10000;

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
