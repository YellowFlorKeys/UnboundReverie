using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.Basic
{
    public class MetalPowerAura : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 32;
            Item.value = 5000;
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;

            Item.defense = 8;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += 4;
            Player.jumpHeight += 18;
            player.runSlowdown += 0.3f;
            player.moveSpeed += 2.5f;
            player.pickSpeed -= 0.9f;

            player.lifeRegen += 3;
            player.lifeRegenCount += 30;
            player.lifeRegenTime *= 2;
            player.manaRegen += 3;
            player.manaRegenCount += 30;
            player.statLifeMax2 += 50;
            player.statManaMax2 += 50;

            player.autoReuseAllWeapons = true;

            player.GetDamage<ReverieDamageClass>() += 0.12f;
            player.GetAttackSpeed<ReverieDamageClass>() += 0.1f;
            player.GetCritChance<ReverieDamageClass>() += 0.1f;
            player.GetAttackSpeed<GenericDamageClass>() += 0.5f;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += 5000;
            modPlayer.ReverieRegen += 12;

            player.buffImmune[BuffID.Confused] = true;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DemoniteBar);
            recipe.AddIngredient(Mod, "AuraSparkRuby");
            recipe.AddIngredient(Mod, "BioHandcuffs");
            recipe.AddIngredient(Mod, "DeathNecklace");
            recipe.AddIngredient(Mod, "EarthBuckler");
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
