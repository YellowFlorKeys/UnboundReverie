using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.Midgame
{
    public class AuraArtifact : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 50000;
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;

            Item.defense = 6;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed<ReverieDamageClass>() += 0.3f;
            player.GetDamage<ReverieDamageClass>() += 0.25f;
            player.GetCritChance<ReverieDamageClass>() += 0.2f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SoulofFlight, 1);
            recipe.AddIngredient(ItemID.SoulofNight, 1);
            recipe.AddIngredient(ItemID.Ichor, 1);
            recipe.AddIngredient(ItemID.CursedFlame, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}

