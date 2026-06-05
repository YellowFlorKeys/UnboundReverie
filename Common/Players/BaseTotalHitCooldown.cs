using Terraria.ModLoader;
using Terraria;

namespace UnboundReverie.Common.Players
{
    /// <summary>
    /// Option to apply a cooldown to all hits from projectiles, setting them to hit the same NPC multiple times
    /// Only applies to piercing projectiles that don't have a set cooldown
    /// Projectiles that hit more often than 45 frames per second won't be affected
    /// </summary>
    public class BaseTotalHitCooldown : ModPlayer

    {
        public override bool IsLoadingEnabled(Mod mod) => 
            ModContent.GetInstance<Configurations.ServerSideSettings>().ApplyBaseHitCooldown;

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            proj.usesLocalNPCImmunity = true;
            if ((proj.localNPCHitCooldown > 45 || proj.localNPCHitCooldown == -2) && proj.penetrate == -1) // Evita que proyectiles penetrantes no golpeen junto con otros efectos
            {
                proj.localNPCHitCooldown = 45; // Tiempo de reutilización del golpe
            }
        }
    }

}
