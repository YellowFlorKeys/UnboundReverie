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

namespace UnboundReverie.Content.Items.Accessories.LatePrehardMode
{
    public class LightPlate : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 16000;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;

            Item.defense = 5;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public static readonly float reveriePercentAttackRateUp = 10f;
        public static readonly float reveriePercentCritRateUp = 20f;
        public static readonly float reverieDamageUp = 15f;
        public static readonly float manaCostDown = 50f;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(reveriePercentAttackRateUp, reveriePercentCritRateUp, reverieDamageUp, manaCostDown);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed<ReverieDamageClass>() += reveriePercentAttackRateUp / 100f;
            player.GetCritChance<ReverieDamageClass>() += reveriePercentCritRateUp / 100f;
            player.GetDamage<ReverieDamageClass>() += reverieDamageUp / 100f;
            player.manaCost -= manaCostDown / 100f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Daybloom, 1);
            recipe.AddIngredient(ItemID.HellstoneBar, 1);
            recipe.AddIngredient(ItemID.Bone, 1);
            recipe.AddIngredient(ItemID.FallenStar, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

