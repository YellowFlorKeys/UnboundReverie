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
    public class MysticCoin : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 55000;
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;

            Item.defense = 6;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }

        public static readonly float genericDamageUp = 42.5f;

        public static readonly object[] tooltipValues =
        {
            genericDamageUp
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(tooltipValues);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<GenericDamageClass>() += genericDamageUp/100f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.TitaniumBar, 1);
            recipe.AddIngredient(ItemID.AdamantiteBar, 1);
            recipe.AddIngredient(ItemID.FrostCore, 1);
            recipe.AddIngredient(ItemID.AncientBattleArmorMaterial);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}


