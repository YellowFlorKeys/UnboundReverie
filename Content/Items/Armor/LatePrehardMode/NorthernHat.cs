using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Common.Players.SetBonuses;

namespace UnboundReverie.Content.Items.Armor.LatePrehardMode
{
    // This class shows an example of making a tall helmet using ArmorIDs.Head.Sets.IsTallHat.
    // Tall helmets like the Wizard Hat are drawn with slightly different logic, so be sure to consult an existing Head animation sprite.
    // If the drawing logic of IsTallHat is insufficient, modders can make a custom PlayerDrawLayer to manually draw instead.
    [AutoloadEquip(EquipType.Head)]
    public class NorthernHat : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
            // Setting IsTallHat is the only special thing this item does.
            ArmorIDs.Head.Sets.IsTallHat[Item.headSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 24;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.Orange;
            Item.defense = 13;
            Item.masterOnly = true;
        }
        public static LocalizedText SetBonusText { get; private set; }

        // UpdateArmorSet allows you to give set bonuses to the armor.
        public override void UpdateArmorSet(Player player)
        {
            // This is the Setbonus tooltip:
            //  Double tap or hold DOWN/UP to toggle various armor shadow effects
            //  Increases mana cost by 20%
            //  16% increased critical damage
            
            player.manaCost += 0.2f; // Increases mana cost by 20%
            player.GetModPlayer<NorthSetBonus>().NorthSet = true;
            player.GetModPlayer<BuffPlayer>().criticalDamageBonus += 0.333f; //  16% increased critical damage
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
                    new Color(255, 240, 120),
                    1f);
            }
        }
        public override bool IsArmorSet(Item head, Item body, Item legs) //tier 2 armor set
        {
            return body.type == ModContent.ItemType<NorthernPlate>() && legs.type == ModContent.ItemType<NorthernLeggings>();
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<GenericDamageClass>() += 0.15f;
            player.GetAttackSpeed<GenericDamageClass>() += 0.15f;
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.ReverieRegen += 100;

            //Headset immunities
            player.buffImmune[BuffID.Confused] = true;
            player.buffImmune[BuffID.Silenced] = true;
            player.buffImmune[BuffID.Horrified] = true;
            player.buffImmune[BuffID.Blackout] = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Bone, 1);
            recipe.AddIngredient(ItemID.FallenStar, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
