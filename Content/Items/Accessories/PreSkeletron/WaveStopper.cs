using Steamworks;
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

namespace UnboundReverie.Content.Items.Accessories.PreSkeletron
{
    public class WaveStopper : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 7000;
            Item.rare = ItemRarityID.Orange;
            Item.accessory = true;

            Item.defense = 8;
            Item.masterOnly = true;
        }

        public static readonly int lifeRegenUp = 8;
        public static readonly float enduranceUp = 10f;
        public static readonly float thornsUp = 50f;
        public static readonly float lifeRegenTimeUp = 1.5f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(lifeRegenUp, enduranceUp, thornsUp, lifeRegenTimeUp);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.lifeRegen += lifeRegenUp;
            player.endurance += enduranceUp / 100f;

            player.thorns += thornsUp;
            player.noKnockback = true;
            player.lifeRegenTime *= lifeRegenTimeUp;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.ShadowScale, 1);
            recipe.AddIngredient(ItemID.HoneyBlock, 1);
            recipe.AddIngredient(ItemID.Obsidian, 1);
            recipe.AddIngredient(ItemID.Coral, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}




