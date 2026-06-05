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
    public class VortexMauler : ModItem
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

        public static readonly float attackSpeedUp = 80 / 100f;
        public static readonly float damageUp = 100 / 100f;
        public static readonly float critChanceUp = 60 / 100f;
        public static readonly int armorPierceUp = 200;
        public static readonly int lifeStealUp = 20;

        public static readonly object[] TooltipValue =
        {
            attackSpeedUp, damageUp, critChanceUp, armorPierceUp, lifeStealUp
        };

        public override Terraria.Localization.LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValue);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed<RangedDamageClass>() += attackSpeedUp / 100f;
            player.GetDamage<RangedDamageClass>() += damageUp / 100f;
            player.GetCritChance<RangedDamageClass>() += critChanceUp;
            player.GetArmorPenetration<RangedDamageClass>() += armorPierceUp;
            player.lifeSteal += lifeStealUp;

            player.ammoCost80 = true;
            player.magicQuiver = true;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.FragmentVortex, 1);
            recipe.AddIngredient(ItemID.ShroomiteBar, 1);
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }
}

