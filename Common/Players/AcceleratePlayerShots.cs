using JetBrains.Annotations;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using UnboundReverie.Common.Configurations;

namespace UnboundReverie.Common.Players
{
    /// <summary>
    /// Modifies player projectile speeds by accelerating low and medium speed shots and smoothing high speed shots.
    /// </summary>
    /// <remarks>Enabled based on the SpeedUpProjectiles setting in ServerSideSettings. Applies custom
    /// velocity adjustments when the player fires projectiles.</remarks>
    public class AcceleratePlayerShots : ModPlayer
    {
        public override bool IsLoadingEnabled(Mod mod)
        => ModContent.GetInstance<ServerSideSettings>().SpeedUpProjectiles;
        public override void ModifyShootStats(Terraria.Item item, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (velocity == Vector2.Zero) return; // Evitamos problemas con proyectiles sin velocidad

            const float speedThreshold = 90f; // Umbral para suavizado
            float speed = velocity.Length();   // Magnitud actual

            if (speed == 0f) return; // Evitamos división por cero

            if (speed <= speedThreshold)
            {
                // Velocidades bajas o medianas reciben un impulso fuerte
                velocity *= 3f;
            }
            else
            {
                // Velocidades altas se suavizan: solo un quinto del exceso
                float excess = speed - speedThreshold;
                float reducedExcess = excess * 0.2f;
                float newSpeed = speedThreshold + reducedExcess;

                float scale = newSpeed / speed;
                velocity *= scale;
            }
        }
    }
}
