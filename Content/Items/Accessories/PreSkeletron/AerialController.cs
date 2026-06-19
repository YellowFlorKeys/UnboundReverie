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

namespace UnboundReverie.Content.Items.Accessories.PreSkeletron
{
    public class AerialController : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 6500;
            Item.rare = ItemRarityID.Orange;
            Item.accessory = true;

            Item.defense = 3;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public static readonly int jumpSpeedUp = 14;
        public static readonly int fallSpeedUp = 24;
        public static readonly int blockRangeMulti = 10;
        public static readonly float whipRangeMulti = 100f;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(jumpSpeedUp, fallSpeedUp, blockRangeMulti, whipRangeMulti);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += jumpSpeedUp;
            player.maxFallSpeed += fallSpeedUp;
            player.blockRange *= blockRangeMulti;
            player.shimmerImmune = true;
            player.lavaImmune = true;
            player.whipRangeMultiplier += whipRangeMulti/100f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.ShadowScale, 1);
            recipe.AddIngredient(ItemID.Cloud, 1);
            recipe.AddIngredient(ItemID.RainCloud, 1);
            recipe.AddIngredient(ItemID.Feather, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}



