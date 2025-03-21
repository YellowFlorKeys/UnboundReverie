using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.PreSkeletron
{
    public class WaveStopper : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 7000;
            Item.rare = ItemRarityID.Orange;
            Item.accessory = true;

            Item.defense = 8;
            Item.lifeRegen = 4;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.endurance += 0.1f;
            player.thorns += 0.5f;
            player.noKnockback = true;
            player.lifeRegenTime *= 1.5f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.ShadowScale, 1);
            recipe.AddIngredient(ItemID.HoneyBlock, 1);
            recipe.AddIngredient(ItemID.Obsidian, 1);
            recipe.AddIngredient(ItemID.Coral, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}




