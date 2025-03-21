using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.LatePrehardMode
{
    public class HeatDisk : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 15000;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;

            Item.defense = 5;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetArmorPenetration<GenericDamageClass>() += 15;
            player.GetCritChance<GenericDamageClass>() += 0.1f;
            player.GetDamage<GenericDamageClass>() += 0.1f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.AshBlock, 1);
            recipe.AddIngredient(ItemID.HellstoneBar, 1);
            recipe.AddIngredient(ItemID.Bone, 1);
            recipe.AddIngredient(ItemID.CrispyHoneyBlock, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

