using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.PreSkeletron
{
    public class SupportCircle : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 6000;
            Item.rare = ItemRarityID.Orange;
            Item.accessory = true;

            Item.defense = 4;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.maxMinions += 2;
            player.maxTurrets += 2;
            player.GetDamage<SummonDamageClass>() += 0.2f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.BottledHoney, 1);
            recipe.AddIngredient(ItemID.HoneyBlock, 2);
            recipe.AddIngredient(ItemID.ShadowScale, 3);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

