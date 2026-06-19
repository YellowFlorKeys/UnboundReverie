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

        public static readonly float pickRateDown = 20f;
        public static readonly float runSlowdownUp = 30f;
        public static readonly float enduranceUp = 5f;
        public static readonly int lifeMaxUp = 25;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(pickRateDown, runSlowdownUp, enduranceUp, lifeMaxUp);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.pickSpeed -= pickRateDown/100f;
            player.runSlowdown += runSlowdownUp/100f;

            player.endurance += enduranceUp/100f;
            player.statLifeMax2 += lifeMaxUp;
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

