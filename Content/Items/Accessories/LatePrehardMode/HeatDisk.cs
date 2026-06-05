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
        public static readonly float armorPierceMulti = 3;
        public static readonly float damageUp = 15f;
        public static readonly float critChanceUp = 20f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(armorPierceMulti, damageUp, critChanceUp);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetArmorPenetration<GenericDamageClass>() *= armorPierceMulti;
            player.GetCritChance<GenericDamageClass>() += critChanceUp/100f;
            player.GetDamage<GenericDamageClass>() += damageUp/100f;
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

