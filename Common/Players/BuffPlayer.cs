using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria;
using UnboundReverie.Common.Players.SetBonuses;
using Microsoft.Xna.Framework;

namespace UnboundReverie.Common.Players
{
    public class BuffPlayer : ModPlayer
    {
        /// <summary>
        /// Bonus de daño crítico que se aplica al jugador.
        /// </summary>
        public float criticalDamageBonus;


        // Buffs to the player
        public override void ModifyLuck(ref float luck)
        {
            Player.luck += 3;

            if (Player.statLifeMax2 >= 1500 && Main.hardMode)
            {
                Player.luck += 3;
                Player.luck *= 1.5f;
                Player.dontHurtCritters = true;
                return;
            }

            if (Main.hardMode)
            {
                Player.luck += 2;
                Player.luck *= 1.2f;
                Player.dontHurtCritters = true;
            }
        }

        public override bool PreModifyLuck(ref float luck)
        { // PreModifyLuck is useful if you want to modify any vanilla luck values or want to prevent vanilla luck calculations from happening.
            Terraria.GameContent.Events.LanternNight.GenuineLanterns = true; // The game now thinks its a Lantern Night all the time, giving you the luck bonus.
            Player.HasGardenGnomeNearby = true; // The game now thinks there's a garden gnome nearby all the time, giving you the luck bonus.

            if (Player.ladyBugLuckTimeLeft < 0)
            { // If you have bad ladybug luck...
                Player.ladyBugLuckTimeLeft = 0; // ...completely cancel it out.
            }

            return true; // PreModifyLuck returns true by default, but you can also return false if you want to prevent vanilla luck calculations from happening at all.
        }
        public override void ModifyMaxStats(out StatModifier health, out StatModifier mana)
        {
            base.ModifyMaxStats(out health, out mana);
            // Inicializa las estadísticas con sus valores base por defecto.
            health = StatModifier.Default;
            mana = StatModifier.Default;

            if (Player.GetModPlayer<ArchSetBonus>().ArchSet == true)
            {
                mana.Base += 500;
                health.Base += 500;
            }

        }
        /// <summary>
        /// Modifica el alcance de los bloques que el jugador puede alcanzar.
        /// </summary>
        /// <param name="settings"></param>
        public static void ModifyTileReachCheckSettings(ref TileReachCheckSettings settings)
        {
            // Multiplica el alcance de bloques viente veces:
            settings.TileRangeMultiplier = 25;

            // Forzar valores específicos para alcance horizontal o vertical también es una opción:
            // settings.OverrideXReach = 30;
            // settings.OverrideYReach = 30;
        }
        /// <summary>
        /// Modifica el daño por golpe crítico del jugador.
        /// </summary>
        /// <param name="target"></param> NPC objetivo
        /// <param name="modifiers"></param> Modificadores de daño
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.CritDamage += criticalDamageBonus;
        }

        /// <summary>
        /// Restablece los efectos de los modificadores de daño.
        /// </summary>
        public override void ResetEffects()
        {
            criticalDamageBonus = 0;
        }

        public override void NaturalLifeRegen(ref float regen)
        {
            regen *= Player.statLifeMax2 / 100; // Aumenta la regeneración de vida en función de la vida máxima, útil para dificultades altas

            if (regen <= 0)
            {
                regen = 0;
                regen += Player.statLifeMax2 / 100; // Aumenta la regeneración de vida en función de la vida máxima, menor cuando la regeneración es negativa
            }
        }

        public override void PostUpdateEquips()
        {
            Player.GetDamage<DefaultDamageClass>() += Player.statLifeMax2/500; // Aumenta el daño de armas que no se pueden clasificar, útil con armas de mods
        }

        public override void PostUpdate()
        {
            Player.maxFallSpeed += 9;
            Player.jumpSpeed += 9;
        }
    }
}