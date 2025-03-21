using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.PillarTier
{
    public class NebulaStar : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 700000;
            Item.rare = ItemRarityID.Red;
            Item.accessory = true;

            Item.defense = 8;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed<MagicDamageClass>() += 0.3f;
            player.GetDamage<MagicDamageClass>() += 0.4f;
            player.GetCritChance<MagicDamageClass>() += 0.2f;
            player.GetArmorPenetration<MagicDamageClass>() += 40;
            player.lifeSteal += 10;

            player.manaRegen += 15;
            player.manaRegenCount += 60;
            player.statManaMax2 += 100;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.FragmentNebula, 1);
            recipe.AddIngredient(ItemID.Ectoplasm, 1);
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }
}

