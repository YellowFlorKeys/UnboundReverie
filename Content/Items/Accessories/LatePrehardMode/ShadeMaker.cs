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

namespace UnboundReverie.Content.Items.Accessories.LatePrehardMode
{
    public class ShadeMaker : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 17000;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;

            Item.defense = 5;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }

        public static readonly float enduranceUp = 10f;
        public static readonly float lifeStealUp = 50f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(enduranceUp, lifeStealUp);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.endurance += enduranceUp/100f;
            player.waterWalk2 = true;
            player.lifeSteal += lifeStealUp/100f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Deathweed, 1);
            recipe.AddIngredient(ItemID.HellstoneBar, 1);
            recipe.AddIngredient(ItemID.Bone, 1);
            recipe.AddIngredient(ItemID.FallenStar, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

