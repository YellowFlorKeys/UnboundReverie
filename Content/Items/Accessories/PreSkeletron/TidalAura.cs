using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.PreSkeletron
{
    public class TidalAura : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 70000;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;

            Item.defense = 30;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += 6;
            Player.jumpHeight += 36;
            player.runSlowdown += 0.3f;
            player.moveSpeed += 3f;
            player.pickSpeed -= 0.9f;
            player.maxFallSpeed += 25;
            player.blockRange += 40;
            player.tileSpeed -= 0.8f;

            player.lifeRegen += 9;
            player.lifeRegenCount += 45;
            player.lifeRegenTime *= 2.5f;
            player.manaRegen += 5;
            player.manaRegenCount += 45;
            player.statLifeMax2 += 100;
            player.statManaMax2 += 100;
            player.endurance += 0.2f;

            player.whipRangeMultiplier += 1f;
            player.maxMinions += 3;
            player.maxTurrets += 3;
            player.GetDamage<SummonDamageClass>() += 0.2f;


            player.shimmerImmune = true;
            player.lavaImmune = true;
            player.noKnockback = true;
            player.autoReuseAllWeapons = true;

            player.GetDamage<ReverieDamageClass>() += 0.35f;
            player.GetAttackSpeed<ReverieDamageClass>() += 0.30f;
            player.GetCritChance<ReverieDamageClass>() += 0.4f;
            player.GetDamage<GenericDamageClass>() += 0.16f;
            player.GetCritChance<GenericDamageClass>() += 0.22f;
            player.GetAttackSpeed<GenericDamageClass>() += 0.7f;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += 75000;
            modPlayer.ReverieRegen += 160;

            player.buffImmune[BuffID.Confused] = true;

            player.tileSpeed *= 10;
            // Mejora del parry
            // Obtiene la instancia del mod player DreamParry:
            var parryPlayer = player.GetModPlayer<DreamParry>();
            // Aumenta la duración del parry en Ticks
            parryPlayer.ParryDurationBonus += 20;
            // Reduce el cooldown en Ticks:
            parryPlayer.ParryCooldownBonus -= 3;
            // Aumenta el daño reflejado (según vida máxima)
            parryPlayer.ReflectDamageBonus += player.statManaMax2;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.QueenBeeMasterTrophy);
            recipe.AddIngredient(Mod, "NukeAura");
            recipe.AddIngredient(Mod, "AerialController");
            recipe.AddIngredient(Mod, "SupportCircle");
            recipe.AddIngredient(Mod, "WaveStopper");
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

