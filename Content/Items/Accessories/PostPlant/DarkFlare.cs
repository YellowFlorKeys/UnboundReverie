using System;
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

namespace UnboundReverie.Content.Items.Accessories.PostPlant
{
    public class DarkFlare : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 120000;
            Item.rare = ItemRarityID.Yellow;
            Item.accessory = true;

            Item.defense = 7;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }

        public static readonly float genericAttackRateUp = 30f;
        public static readonly float genericDamageUp = 20f;
        public static readonly float genericCritChanceUp = 40f;
        public static readonly int LifeStealUp = 60;

        public static readonly object[] TooltipValues =
        {
            genericAttackRateUp, genericDamageUp,
            genericCritChanceUp, LifeStealUp
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed<GenericDamageClass>() += genericAttackRateUp/100f;
            player.GetDamage<GenericDamageClass>() += genericDamageUp/100f;
            player.GetCritChance<GenericDamageClass>() += genericCritChanceUp/100f;
            player.lifeSteal += LifeStealUp;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.ChlorophyteBar, 1);
            recipe.AddIngredient(ItemID.BetsyMasterTrophy, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}

