using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Projectiles.CurtainRounds
{
    public class EclipseBolt : ModProjectile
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
            Projectile.timeLeft = 450;
            Projectile.ignoreWater = true; // Does the projectile's speed be influenced by water?
            Projectile.tileCollide = false; // Can the projectile collide with tiles?

            Projectile.extraUpdates = 1;
            Projectile.light = 0.6f; // Emite luz alrededor del proyectil

            Projectile.usesLocalNPCImmunity = true; // Habilita inmunidad local para cada NPC
            Projectile.localNPCHitCooldown = 15; // Tiempo de enfriamiento de daño en NPC individualmente
        }

        /// <summary>
        /// Patrón de disparo en el Item: Dispara balas en un arco de 360° alrededor del jugador, con una velocidad basada en el ángulo hacia el objetivo. Cada bala se desvía ligeramente para crear un efecto de dispersión.
        /// </summary>
        public override void AI()
        {
            // ai[0] = aceleración vertical
            Projectile.velocity.Y += Projectile.ai[0];

            // ai[1] = tiempo de vida del patrón
            Projectile.ai[1]++;

            // ai[2] = sentido de curvatura:
            // +1 = horario
            // -1 = antihorario
            float curvatureDirection = MathF.Sign(Projectile.ai[2]);

            if (curvatureDirection == 0f)
                curvatureDirection = 1f;

            float wave = MathF.Sin(Projectile.ai[1] * 0.025f);

            // Como extraUpdates = 1, el AI se ejecuta dos veces
            // por tick. Mantenemos la curvatura pequeña.
            float turnRate = 0.02f * wave;

            Projectile.velocity =
                Projectile.velocity.RotatedBy(
                    turnRate * curvatureDirection
                );
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6; // The length of old position to be recorded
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
            for (int k = 0; k < 4; k++)
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.GemSapphire, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f, 0, new Color(32, 108, 255), 1.1f);
            }
            SoundEngine.PlaySound(SoundID.Item21, Projectile.position);
        }
    }
}

