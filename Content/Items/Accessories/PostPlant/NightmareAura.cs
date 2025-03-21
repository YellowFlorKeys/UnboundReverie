using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.PostPlant
{
    public class NightmareAura : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 2000000;
            Item.rare = ItemRarityID.Yellow;
            Item.accessory = true;

            Item.defense = 92;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += 6;
            Player.jumpHeight += 36;
            player.runSlowdown += 0.5f;
            player.moveSpeed += 4.5f;
            player.pickSpeed -= 0.9f;
            player.maxFallSpeed += 23;
            player.blockRange += 50;
            player.tileSpeed += 3f;

            player.lifeRegen += 24;
            player.lifeRegenCount += 110;
            player.lifeRegenTime *= 5f;
            player.manaCost -= 0.67f;
            player.manaRegen += 6;
            player.manaRegenCount += 75;
            player.statLifeMax2 += 250;
            player.statManaMax2 += 150;
            player.endurance += 0.4f;
            player.lifeSteal += 5.6f;
            player.thorns += 4;

            player.whipRangeMultiplier += 1f;
            player.maxMinions += 7;
            player.maxTurrets += 7;
            player.GetDamage<SummonDamageClass>() += 0.2f;
            player.GetArmorPenetration<SummonDamageClass>() += 40;


            player.shimmerImmune = true;
            player.lavaImmune = true;
            player.noKnockback = true;
            player.autoReuseAllWeapons = true;
            player.waterWalk2 = true;
            player.buffImmune[BuffID.Confused] = true;

            player.GetDamage<ReverieDamageClass>() += 0.9f;
            player.GetAttackSpeed<ReverieDamageClass>() += 0.9f;
            player.GetCritChance<ReverieDamageClass>() += 0.8f;
            player.GetDamage<GenericDamageClass>() += 0.9f;
            player.GetCritChance<GenericDamageClass>() += 0.5f;
            player.GetAttackSpeed<GenericDamageClass>() += 2.05f;
            player.GetArmorPenetration<GenericDamageClass>() += 25;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += 2000000;
            modPlayer.ReverieRegen += 4000;

            player.buffImmune[BuffID.Confused] = true;

            player.tileSpeed *= 15;

            // Mejora del parry
            // Obtiene la instancia del mod player DreamParry:
            var parryPlayer = player.GetModPlayer<DreamParry>();
            // Aumenta la duración del parry en Ticks
            parryPlayer.ParryDurationBonus += 105;
            // Reduce el cooldown en Ticks:
            parryPlayer.ParryCooldownBonus -= 9;
            // Aumenta el daño reflejado
            parryPlayer.ReflectDamageBonus += (player.statLifeMax2 + player.statManaMax2) * 4;
        }
        
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.GolemMasterTrophy);
            recipe.AddIngredient(Mod, "DreamcatcherAura");
            recipe.AddIngredient(Mod, "HellWaters");
            recipe.AddIngredient(Mod, "ShadowLight");
            recipe.AddIngredient(Mod, "DarkFlare");
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}

