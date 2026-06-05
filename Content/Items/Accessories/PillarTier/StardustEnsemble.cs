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
    public class StardustEnsemble : ModItem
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

        public static readonly float attackSpeedUp = 80;
        public static readonly float damageUp = 100;
        public static readonly float critChanceUp = 60;
        public static readonly int armorPierceUp = 200;
        public static readonly int lifeStealUp = 20;
        public static readonly int maxMinionsUp = 3;
        public static readonly int maxTurretsUp = 9;

        public static readonly object[] TooltipValue =
        {
            attackSpeedUp, damageUp, critChanceUp, armorPierceUp, 
            lifeStealUp, maxMinionsUp, maxTurretsUp
        };

        public override Terraria.Localization.LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValue);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed<SummonDamageClass>() += attackSpeedUp/100f;
            player.GetDamage<SummonDamageClass>() += damageUp/100f;
            player.GetCritChance<SummonDamageClass>() += critChanceUp;
            player.GetArmorPenetration<SummonDamageClass>() += armorPierceUp;
            player.lifeSteal += lifeStealUp;

            player.maxMinions += maxMinionsUp;
            player.maxTurrets += maxTurretsUp;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.FragmentStardust, 1);
            recipe.AddIngredient(ItemID.SpookyWood, 1);
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }
}

