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

namespace UnboundReverie.Content.Items.Accessories.Midgame
{
    public class SoulBeads : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 45000;
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;

            Item.defense = 6;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }

        public static readonly float attackSpeedUp = 50f;

        public static readonly object[] tooltipValues =
        {
            attackSpeedUp
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(tooltipValues);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed<GenericDamageClass>() += attackSpeedUp/100f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.PixieDust, 1);
            recipe.AddIngredient(ItemID.UnicornHorn, 1);
            recipe.AddIngredient(ItemID.SoulofLight, 1);
            recipe.AddIngredient(ItemID.PearlstoneBlock, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}

