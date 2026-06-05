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
    public class BoomBeads : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 5500;
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;

            Item.defense = 6;
            Item.masterOnly = true;
        }

        public static readonly int lifeRegenUp = 4;
        public static readonly int manaRegenUp = 4;
        public static readonly int lifeRegenCountUp = 12;
        public static readonly int manaRegenCountUp = 12;
        public static readonly int lifeMaxUp = 50;
        public static readonly float enduranceUp = 5f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(lifeRegenUp, manaRegenUp, lifeRegenCountUp, manaRegenCountUp, lifeMaxUp, enduranceUp);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.lifeRegen += lifeRegenUp;
            player.manaRegen += manaRegenUp;
            player.lifeRegenCount += lifeRegenCountUp;
            player.manaRegenCount += manaRegenCountUp;
            player.statLifeMax2 += lifeMaxUp;
            player.endurance += enduranceUp/100f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DemoniteBar, 2);
            recipe.AddIngredient(ItemID.Dynamite, 1);
            recipe.AddIngredient(ItemID.Ruby, 1);
            recipe.AddIngredient(ItemID.Diamond, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}


