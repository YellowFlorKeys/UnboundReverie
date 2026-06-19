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

        public static readonly int maxMinionsUp = 1;
        public static readonly int maxTurretsUp = 2;
        public static readonly float summonDamageUp = 12f;
        public static readonly int manaRegenUp = 10;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(maxMinionsUp, maxTurretsUp, summonDamageUp, manaRegenUp);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.maxMinions += maxMinionsUp;
            player.maxTurrets += maxTurretsUp;
            player.GetDamage<SummonDamageClass>() += summonDamageUp / 100f;
            player.manaRegen += manaRegenUp;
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

