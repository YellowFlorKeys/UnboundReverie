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
    public class EarthBuckler : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 1500;
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;

            Item.defense = 4;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.pickSpeed -= 0.20f;
            player.runSlowdown += 0.3f;

            player.endurance += 0.05f;
            player.statLifeMax2 += 50;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DirtBlock, 9);
            recipe.AddIngredient(ItemID.StoneBlock, 6);
            recipe.AddIngredient(ItemID.SandBlock, 6);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

