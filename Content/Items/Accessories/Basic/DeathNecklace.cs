using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.Basic
{
    public class DeathNecklace : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 1600;
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;

            Item.defense = 1;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpHeight += 12;
            Player.jumpSpeed += 3;

            player.lifeRegen += 1;
            player.lifeRegenCount += 30;
            player.manaRegenCount += 30;
            player.lifeRegenTime *= 1.5f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Tombstone, 3);
            recipe.AddIngredient(ItemID.Gel, 6);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

