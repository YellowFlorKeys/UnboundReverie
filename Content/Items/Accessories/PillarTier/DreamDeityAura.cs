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
    public class DreamDeityAura : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 10000000;
            Item.rare = ItemRarityID.Purple;
            Item.accessory = true;

            Item.defense = 125;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += 9;
            Player.jumpHeight += 45;
            player.runSlowdown += 2.5f;
            player.moveSpeed += 5.5f;
            player.pickSpeed -= 0.9f;
            player.maxFallSpeed += 27;
            player.blockRange += 60;
            player.tileSpeed += 4f;

            player.lifeRegen += 60;
            player.lifeRegenCount += 180;
            player.lifeRegenTime *= 6f;
            player.manaCost -= 0.96f;
            player.manaRegen += 21;
            player.manaRegenCount += 240;
            player.statLifeMax2 += 500;
            player.statManaMax2 += 300;
            player.endurance += 0.5f;
            player.lifeSteal += 50f;
            player.thorns += 2500;

            player.whipRangeMultiplier += 1f;
            player.maxMinions += 10;
            player.maxTurrets += 10;
            player.GetDamage<SummonDamageClass>() += 0.25f;
            player.GetArmorPenetration<SummonDamageClass>() += 255;


            player.shimmerImmune = true;
            player.lavaImmune = true;
            player.noKnockback = true;
            player.autoReuseAllWeapons = true;
            player.waterWalk2 = true;
            player.buffImmune[BuffID.Confused] = true;

            player.GetDamage<ReverieDamageClass>() += 2f;
            player.GetAttackSpeed<ReverieDamageClass>() += 0.67f;
            player.GetCritChance<ReverieDamageClass>() += 2f;
            player.GetDamage<GenericDamageClass>() += 1.25f;
            player.GetCritChance<GenericDamageClass>() += 0.66f;
            player.GetAttackSpeed<GenericDamageClass>() += 2.5f;
            player.GetArmorPenetration<GenericDamageClass>() *= 100;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += 9000000;
            modPlayer.ReverieRegen += 22500;

            player.buffImmune[BuffID.Confused] = true;

            player.tileSpeed *= 20;

            // Mejora del parry
            // Obtiene la instancia del mod player DreamParry:
            var parryPlayer = player.GetModPlayer<DreamParry>();
            // Aumenta la duración del parry en Ticks
            parryPlayer.ParryDurationBonus += 120;
            // Reduce el cooldown en Ticks:
            parryPlayer.ParryCooldownBonus -= 12;
            // Aumenta el daño reflejado (según vida máxima)
            parryPlayer.ReflectDamageBonus += (player.statLifeMax2 + (int)player.thorns + player.statManaMax2 + player.statDefense * 3) * 5;
        }

        
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.MoonLordMasterTrophy);
            recipe.AddIngredient(Mod, "NightmareAura");
            recipe.AddIngredient(Mod, "NebulaStar");
            recipe.AddIngredient(Mod, "SolarBasher");
            recipe.AddIngredient(Mod, "StardustEnsemble");
            recipe.AddIngredient(Mod, "VortexMauler");
            recipe.AddIngredient(Mod, "DreamPlate");
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }
}

