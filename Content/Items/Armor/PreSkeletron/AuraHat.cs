using Microsoft.Xna.Framework;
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
        public override void UpdateArmorSet(Player player)
        {
            // This is the Setbonus tooltip:
            //  Double tap or hold DOWN/UP to toggle various armor shadow effects
            //  10% increased mana cost
            //  5% increased critical damage

            player.manaCost += 10f / 100f; // Increases mana cost by 10%
            player.GetModPlayer<AuraSetBonus>().AuraSet = true;
            player.GetModPlayer<BuffPlayer>().criticalDamageBonus += 0.1f;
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
                    player.velocity.X * 0.7f,
                    player.velocity.Y * 0.7f,
                    150,
                    new Color(90, 255, 255),
                    1f);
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
            player.GetCritChance<GenericDamageClass>() += 0.1f;
            player.GetAttackSpeed<GenericDamageClass>() += 0.1f;
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.ReverieRegen += 50;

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
