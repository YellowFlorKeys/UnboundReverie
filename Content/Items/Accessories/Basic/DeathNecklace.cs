using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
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
            Item.masterOnly = true;
        }

        public static readonly int jumpHeightUp = 15;
        public static readonly int jumpSpeedUp = 4;
        public static readonly int lifeRegenUp = 2;
        public static readonly int lifeRegenCountUp = 30;
        public static readonly int manaRegenCountUp = 30;
        public static readonly float lifeRegenTimeUp = 150f;


        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(jumpHeightUp, jumpSpeedUp, lifeRegenUp, lifeRegenCountUp, manaRegenCountUp, lifeRegenTimeUp);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpHeight += jumpHeightUp;
            Player.jumpSpeed += jumpSpeedUp;

            player.lifeRegen += lifeRegenUp;
            player.lifeRegenCount += lifeRegenCountUp;
            player.manaRegenCount += manaRegenCountUp;
            player.lifeRegenTime *= lifeRegenTimeUp/100f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Tombstone);
            recipe.AddIngredient(ItemID.Chain, 2);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

