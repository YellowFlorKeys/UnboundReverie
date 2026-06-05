using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.Basic
{
    public class FieryPedant : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 5000;
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;

            Item.defense = 2;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public static readonly int jumpSpeedUp = 16;
        public static readonly int jumpHeightUp = 12;
        public static readonly float moveSpeedUp = 1.5f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(jumpSpeedUp, jumpHeightUp, moveSpeedUp);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.moveSpeed += moveSpeedUp;
            Player.jumpSpeed += jumpSpeedUp;
            Player.jumpHeight += jumpHeightUp;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DemoniteBar, 3);
            recipe.AddIngredient(ItemID.Fireblossom, 1);
            recipe.AddIngredient(ItemID.Obsidian, 1);
            recipe.AddIngredient(ItemID.CrispyHoneyBlock, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}


