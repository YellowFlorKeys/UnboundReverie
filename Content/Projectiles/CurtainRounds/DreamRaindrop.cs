using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Projectiles.CurtainRounds
{
    public class DreamRaindrop : ModProjectile
    {
        /// <summary>
        /// Radio de un proyectil a su rotación. Usado para rotar proyectiles en un remolino
        /// </summary>
        private float whirlRadius = 0;

        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 390;
            Projectile.ignoreWater = true; // Does the projectile's speed be influenced by water?
            Projectile.tileCollide = false; // Can the projectile collide with tiles?

            Projectile.extraUpdates = 1;
            Projectile.light = 0.5f; // Emite luz alrededor del proyectil

            Projectile.usesLocalNPCImmunity = true; // Habilita inmunidad local para cada NPC
            Projectile.localNPCHitCooldown = 15; // Tiempo de enfriamiento de daño en NPC individualmente
        }

        /// <summary>
        /// Patrón de disparo en el Item: Dispara balas en un arco de 360° alrededor del jugador, con una velocidad basada en el ángulo hacia el objetivo. Cada bala se desvía ligeramente para crear un efecto de dispersión.
        /// </summary>
        public override void AI()
        {
            Projectile.velocity.Y += Projectile.ai[0];
            float maxWhirlSpeed = 0.18f;
            float whirlSpeed = 0.001f;
            Projectile.ai[1] += 1;
            whirlRadius = Projectile.ai[1] * whirlSpeed;

            // Rota los proyectiles para que cubran más al girar
            if (whirlRadius <= maxWhirlSpeed)
            {
                Projectile.velocity = Projectile.velocity.RotatedBy(whirlRadius);

            }
            else // Invierte la rotación tras cierto punto para crear efecto de sierra al acumular suficiente rotación
            {
                Projectile.velocity = Projectile.velocity.RotatedBy(-whirlRadius);
                Projectile.ai[1] -= 12;
            }
            // Cambia la velocidad del proyectil aleatoriamente para crear un efecto de dispersión
            if (Main.rand.NextBool(3))
            {
                if (Projectile.ai[0] > 30)
                {
                    Projectile.velocity *= 0.8f;
                }
                else
                {
                    Projectile.velocity *= 1.1f;
                }
            }
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8; // The length of old position to be recorded
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2; // The recording mode
        }

        public override bool PreDraw(ref Color lightColor)// projects the afterimage
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 drawOrigin = new(texture.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                Vector2 drawPos = (Projectile.oldPos[k] - Main.screenPosition) + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }

            return true;
        }

        public override void OnKill(int timeLeft)
        {
            for (int k = 0; k < 2; k++)
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.CrystalSerpent_Pink, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f, 0, new Color(32, 108, 255), 1.1f);
            }
            SoundEngine.PlaySound(SoundID.Item21, Projectile.position);
        }
    }
}

