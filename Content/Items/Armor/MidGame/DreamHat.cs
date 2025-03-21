using Microsoft.Xna.Framework;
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
        }
        public static LocalizedText SetBonusText { get; private set; }

        // UpdateArmorSet allows you to give set bonuses to the armor.
        public override void UpdateArmorSet(Player player)
        {
            // This is the Setbonus tooltip:
            //  Double tap or hold DOWN/UP to toggle various armor shadow effects
            //  Increases mana cost by 40%
            //  25% increased critical damage
            
            player.manaCost +=  40f/ 100f; // Increases mana cost by 40%
            player.GetModPlayer<DreamSetBonus>().DreamSet = true;

            player.GetModPlayer<BuffPlayer>().criticalDamageBonus += 0.5f;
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
                    new Color(255, 70, 255),
                    1f);
            }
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
            player.GetCritChance<GenericDamageClass>() += 0.22f;
            player.GetAttackSpeed<GenericDamageClass>() += 0.22f;
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.ReverieRegen += 200;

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
