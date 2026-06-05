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

        public static readonly float attackSpeedUp = 80;
        public static readonly float damageUp = 100;
        public static readonly float critChanceUp = 60;
        public static readonly int armorPierceUp = 200;
        public static readonly int lifeStealUp = 20;
        public static readonly int manaRegenUp = 300;
        public static readonly int manaRegenCountMulti = 5;
        public static readonly int manaMaxMulti = 2;
        public static readonly float manaCostDown = 20;

        public static readonly object[] TooltipValue =
        {
            attackSpeedUp, damageUp, critChanceUp, armorPierceUp, lifeStealUp,
            manaRegenUp, manaRegenCountMulti, manaMaxMulti, manaCostDown
        };

        public override Terraria.Localization.LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValue);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed<MagicDamageClass>() += attackSpeedUp/100f;
            player.GetDamage<MagicDamageClass>() += damageUp/100f;
            player.GetCritChance<MagicDamageClass>() += critChanceUp;
            player.GetArmorPenetration<MagicDamageClass>() += armorPierceUp;
            player.lifeSteal += lifeStealUp;

            player.manaRegen += manaRegenUp;
            player.manaRegenCount *= manaRegenCountMulti;
            player.statManaMax2 *= manaMaxMulti;
            player.manaCost -= manaCostDown/100f;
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

