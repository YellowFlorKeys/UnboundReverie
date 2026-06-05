using System;
using System;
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

namespace UnboundReverie.Content.Items.Accessories.PostPlant
{
    public class HellWaters : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 130000;
            Item.rare = ItemRarityID.Yellow;
            Item.accessory = true;

            Item.defense = 15;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }

        public static readonly float enduranceUp = 15f;
        public static readonly int lifeRegenUp = 60;
        public static readonly int lifeRegenCountUp = 360;
        public static readonly float lifeRegenTimeMulti = 4f;
        public static readonly int lifeMaxUp = 100;
        public static readonly int thornsUp = 600;

        public static readonly object[] TooltipValues =
        {
            enduranceUp, lifeRegenUp, lifeRegenCountUp,
            lifeRegenTimeMulti, lifeMaxUp, thornsUp
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.endurance += enduranceUp/100f;
            player.lifeRegen += lifeRegenUp;
            player.lifeRegenCount += lifeRegenCountUp;
            player.lifeRegenTime *= lifeRegenTimeMulti;
            player.statLifeMax2 += lifeMaxUp;
            player.thorns += thornsUp;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.ChlorophyteBar, 1);
            recipe.AddIngredient(ItemID.DukeFishronMasterTrophy, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}

