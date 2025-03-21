using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.LatePrehardMode
{
    public class PrismaticAura : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 200000;
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;

            Item.defense = 45;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += 6;
            Player.jumpHeight += 36;
            player.runSlowdown += 0.4f;
            player.moveSpeed += 3f;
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
            player.maxMinions += 3;
            player.maxTurrets += 3;
            player.GetDamage<SummonDamageClass>() += 0.2f;


            player.shimmerImmune = true;
            player.lavaImmune = true;
            player.noKnockback = true;
            player.autoReuseAllWeapons = true;
            player.waterWalk2 = true;
            player.buffImmune[BuffID.Confused] = true;

            player.GetDamage<ReverieDamageClass>() += 0.5f;
            player.GetAttackSpeed<ReverieDamageClass>() += 0.4f;
            player.GetCritChance<ReverieDamageClass>() += 0.6f;
            player.GetDamage<GenericDamageClass>() += 0.2f;
            player.GetCritChance<GenericDamageClass>() += 0.25f;
            player.GetAttackSpeed<GenericDamageClass>() += 0.8f;
            player.GetArmorPenetration<GenericDamageClass>() += 25;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += 270000;
            modPlayer.ReverieRegen += 540;

            player.buffImmune[BuffID.Confused] = true;

            player.tileSpeed *= 10;

            // Mejora del parry
            // Obtiene la instancia del mod player DreamParry:
            var parryPlayer = player.GetModPlayer<DreamParry>();
            // Aumenta la duración del parry en Ticks
            parryPlayer.ParryDurationBonus += 45;
            // Reduce el cooldown en Ticks:
            parryPlayer.ParryCooldownBonus -= 3;
            // Aumenta el daño reflejado (según vida máxima)
            parryPlayer.ReflectDamageBonus += player.statManaMax2*2;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.ShadowKey);
            recipe.AddIngredient(Mod, "TidalAura");
            recipe.AddIngredient(Mod, "ShadeMaker");
            recipe.AddIngredient(Mod, "LightPlate");
            recipe.AddIngredient(Mod, "HeatDisk");
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

