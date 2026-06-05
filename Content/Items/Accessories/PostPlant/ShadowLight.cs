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
    public class ShadowLight : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 110000;
            Item.rare = ItemRarityID.Yellow;
            Item.accessory = true;

            Item.defense = 7;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }

        public static readonly int maxMinionsUp = 2;
        public static readonly int maxTurretsUp = 6;
        public static readonly float summonDamageUp = 50f;
        public static readonly int armorPierceUp = 500;
        public static readonly float runAccelerationUp = 1.5f;
        public static readonly float runSlowdownUp = 1.5f;

        public static readonly object[] TooltipValues =
        {
            maxMinionsUp, maxTurretsUp, summonDamageUp,
            armorPierceUp, runAccelerationUp, runSlowdownUp
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.maxMinions += maxMinionsUp;
            player.maxTurrets += maxTurretsUp;
            player.GetDamage<SummonDamageClass>() += summonDamageUp / 100f;
            player.GetArmorPenetration<SummonDamageClass>() += armorPierceUp;
        }

        public static void PostUpdateRunSpeeds(Player player)
        {
            player.runAcceleration *= runAccelerationUp;
            player.runSlowdown *= runSlowdownUp;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.ChlorophyteBar, 1);
            recipe.AddIngredient(ItemID.FairyQueenMasterTrophy, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}

