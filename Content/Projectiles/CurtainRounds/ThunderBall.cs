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
    public class ThunderBall : ModProjectile
    {
        /// <summary>
        /// Radio de un proyectil a su rotación. Usado para rotar proyectiles en un remolino
        /// </summary>
        private float whirlRadius = 0;

        public override void SetDefaults()
        {
            Projectile.width = 31;
            Projectile.height = 31;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.penetrate = 3;
            Projectile.timeLeft = 300;

            Projectile.extraUpdates = 1;

            Projectile.usesLocalNPCImmunity = true; // Habilita inmunidad local para cada NPC
            Projectile.localNPCHitCooldown = 15; // Tiempo de enfriamiento de daño en NPC individualmente
        }

        /// <summary>
        /// Patrón de disparo en el Item: Dispara balas en un arco de 360° alrededor del jugador, con una velocidad basada en el ángulo hacia el objetivo. Cada bala se desvía ligeramente para crear un efecto de dispersión.
        /// </summary>
        public override void AI()
        {
            Projectile.velocity.Y += Projectile.ai[0];
            if (Main.rand.NextBool(3))
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.GemAmber, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            }
            float maxWhirlSpeed = 0.165f;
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
                Projectile.ai[1] -= 2;
            }
        }

        /// <summary>
        /// Manejo de colisión con tiles: rebota en las paredes y aumenta la velocidad ligeramente. Si se agotan los rebotes, el proyectil se destruye.
        /// </summary>
        /// <param name="oldVelocity"></param>
        /// <returns></returns>
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.penetrate--;
            if (Projectile.penetrate <= 0)
            {
                Projectile.Kill();
            }
            else
            {
                Projectile.ai[0] += 0.1f;
                if (Projectile.velocity.X != oldVelocity.X)
                {
                    Projectile.velocity.X = -oldVelocity.X;
                }
                if (Projectile.velocity.Y != oldVelocity.Y)
                {
                    Projectile.velocity.Y = -oldVelocity.Y;
                }
                Projectile.velocity *= 1.1f;
                SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            }
            return false;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5; // The length of old position to be recorded
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0; // The recording mode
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
            for (int k = 0; k < 4; k++)
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.AmberBolt, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f, 0, default, 1.1f);
            }
            SoundEngine.PlaySound(SoundID.Item21, Projectile.position);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.ai[0] += 0.04f;
        }
    }
}

