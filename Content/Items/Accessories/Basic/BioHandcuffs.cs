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
    public class BioHandcuffs : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 1500;
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;

            Item.defense = 1;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.maxFallSpeed += 0.20f;
            player.moveSpeed += 0.33f;

            player.manaRegen += 2;
            player.statManaMax2 += 50;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.MudBlock, 9);
            recipe.AddIngredient(ItemID.Daybloom, 2);
            recipe.AddIngredient(ItemID.Sunflower, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

