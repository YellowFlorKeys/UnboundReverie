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
        public static readonly float maxFallSpeedMulti = 1.1f;
        public static readonly float moveSpeedUp = 33f;
        public static readonly int manaRegenUp = 6;
        public static readonly int manaMaxUp = 25;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(maxFallSpeedMulti, moveSpeedUp, manaRegenUp, manaMaxUp);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.maxFallSpeed *= maxFallSpeedMulti;
            player.moveSpeed += moveSpeedUp/100f;

            player.manaRegen += manaRegenUp;
            player.statManaMax2 += manaMaxUp;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.MudBlock, 2);
            recipe.AddIngredient(ItemID.Daybloom, 1);
            recipe.AddIngredient(ItemID.Sunflower, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

