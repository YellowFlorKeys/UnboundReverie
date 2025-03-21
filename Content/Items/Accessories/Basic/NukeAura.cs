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
    public class NukeAura : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 32;
            Item.value = 30000;
            Item.rare = ItemRarityID.Green;
            Item.accessory = true;

            Item.defense = 18;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += 5;
            Player.jumpHeight += 30;
            player.runSlowdown += 0.3f;
            player.moveSpeed += 3f;
            player.pickSpeed -= 0.9f;

            player.lifeRegen += 5;
            player.lifeRegenCount += 45;
            player.lifeRegenTime *= 2;
            player.manaRegen += 5;
            player.manaRegenCount += 45;
            player.statLifeMax2 += 100;
            player.statManaMax2 += 100;
            player.endurance += 0.1f;

            player.autoReuseAllWeapons = true;

            player.GetDamage<ReverieDamageClass>() += 0.3f;
            player.GetAttackSpeed<ReverieDamageClass>() += 0.25f;
            player.GetCritChance<ReverieDamageClass>() += 0.35f;
            player.GetDamage<GenericDamageClass>() += 0.15f;
            player.GetCritChance<GenericDamageClass>() += 0.2f;
            player.GetAttackSpeed<GenericDamageClass>() += 0.6f;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += 30000;
            modPlayer.ReverieRegen += 75;

            player.buffImmune[BuffID.Confused] = true;

            player.tileSpeed *= 10;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.EaterofWorldsMasterTrophy);
            recipe.AddIngredient(Mod, "MetalPowerAura");
            recipe.AddIngredient(Mod, "FieryPedant");
            recipe.AddIngredient(Mod, "PlasmaCrystal");
            recipe.AddIngredient(Mod, "BoomBeads");
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
