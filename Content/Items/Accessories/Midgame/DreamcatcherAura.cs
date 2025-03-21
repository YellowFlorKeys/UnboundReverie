using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.Midgame
{
    public class DreamcatcherAura : ModItem
    {

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 510000;
            Item.rare = ItemRarityID.Lime;
            Item.accessory = true;

            Item.defense = 63;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += 6;
            Player.jumpHeight += 36;
            player.runSlowdown += 0.4f;
            player.moveSpeed += 3.5f;
            player.pickSpeed -= 0.9f;
            player.maxFallSpeed += 22;
            player.blockRange += 50;
            player.tileSpeed -= 0.8f;

            player.lifeRegen += 10;
            player.lifeRegenCount += 50;
            player.lifeRegenTime *= 2.5f;
            player.manaCost -= 0.5f;
            player.manaRegen += 6;
            player.manaRegenCount += 50;
            player.statLifeMax2 += 150;
            player.statManaMax2 += 150;
            player.endurance += 0.25f;
            player.lifeSteal += 0.6f;

            player.whipRangeMultiplier += 1f;
            player.maxMinions += 4;
            player.maxTurrets += 4;
            player.GetDamage<SummonDamageClass>() += 0.2f;


            player.shimmerImmune = true;
            player.lavaImmune = true;
            player.noKnockback = true;
            player.autoReuseAllWeapons = true;
            player.waterWalk2 = true;
            player.buffImmune[BuffID.Confused] = true;

            player.GetDamage<ReverieDamageClass>() += 0.75f;
            player.GetAttackSpeed<ReverieDamageClass>() += 0.7f;
            player.GetCritChance<ReverieDamageClass>() += 0.8f;
            player.GetDamage<GenericDamageClass>() += 0.55f;
            player.GetCritChance<GenericDamageClass>() += 0.25f;
            player.GetAttackSpeed<GenericDamageClass>() += 1.4f;
            player.GetArmorPenetration<GenericDamageClass>() += 25;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += 900000;
            modPlayer.ReverieRegen += 1800;

            player.buffImmune[BuffID.Confused] = true;

            player.tileSpeed *= 15;
            // Mejora del parry
            // Obtiene la instancia del mod player DreamParry:
            var parryPlayer = player.GetModPlayer<DreamParry>();
            // Aumenta la duración del parry en Ticks
            parryPlayer.ParryDurationBonus += 90;
            // Reduce el cooldown en Ticks:
            parryPlayer.ParryCooldownBonus -= 6;
            // Aumenta el daño reflejado (según vida máxima)
            parryPlayer.ReflectDamageBonus += player.statManaMax2 * 3;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SkeletronPrimeMasterTrophy);
            recipe.AddIngredient(Mod, "PrismaticAura");
            recipe.AddIngredient(Mod, "MysticCoin");
            recipe.AddIngredient(Mod, "AuraArtifact");
            recipe.AddIngredient(Mod, "SoulBeads");
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}

