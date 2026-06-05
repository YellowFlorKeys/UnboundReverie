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
    public class PlasmaCrystal : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 6000;
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;

            Item.defense = 2;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public static readonly float attackSpeedUp = 10f;
        public static readonly float damageUp = 15f;
        public static readonly float critChanceUp = 20f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(attackSpeedUp, damageUp, critChanceUp);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed<GenericDamageClass>() += attackSpeedUp/100f;
            player.GetDamage<GenericDamageClass>() += damageUp/100f;
            player.GetCritChance<GenericDamageClass>() += critChanceUp/100f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DemoniteBar, 3);
            recipe.AddIngredient(ItemID.GoldBar, 1);
            recipe.AddIngredient(ItemID.MeteoriteBar, 1);
            recipe.AddIngredient(ItemID.PlatinumBar, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}


