using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria;

namespace UnboundReverie.Common.Players
{
    public class BuffPlayer : ModPlayer
    {
        //Other stuff
        public float criticalDamageBonus;
        //Buffs to the player
        public override void ModifyLuck(ref float luck)
        {
            if (Player.statLifeMax2 >= 1300 && Main.hardMode)
            {
                Player.luck += 1;
                Player.luck *= 5f;
                Player.dontHurtCritters = true;
                return;
            }

            if (Main.hardMode)
            {
                Player.luck += 1;
                Player.luck *= 2f;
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
            // Inicializamos las estadísticas con sus valores base por defecto.
            health = StatModifier.Default;
            mana = StatModifier.Default;



        }

        public static void ModifyTileReachCheckSettings(ref TileReachCheckSettings settings)
        {
            // Aumentamos el alcance de bloques:
            settings.TileRangeMultiplier = 20;

            // Opcionalmente, forzar valores específicos para alcance horizontal o vertical:
            // settings.OverrideXReach = 30;
            // settings.OverrideYReach = 30;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.CritDamage += criticalDamageBonus;
        }

        public override void ResetEffects()
        {
            criticalDamageBonus = 0;
        }

        public void ModifyItemGrabRange(GlobalItem item, ref int grabRange)
        {
            grabRange += 510;
        }

        /*public bool GrabStyle(GlobalItem item, Player player)
        {
        TO-DO: change style 
        return true;
        }*/
    }
}