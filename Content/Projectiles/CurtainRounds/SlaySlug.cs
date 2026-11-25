using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Common.Utilities;

namespace UnboundReverie.Content.Projectiles.CurtainRounds
{
    public class SlaySlug : ModProjectile
    {
        private Vector2 circleCenter;

        public override void SetDefaults()
        {
            Projectile.width = 64;
            Projectile.height = 64;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 360;
            Projectile.ignoreWater = true; // Does the projectile's speed be influenced by water?
            Projectile.tileCollide = false; // Can the projectile collide with tiles?

            Projectile.extraUpdates = 1;
            Projectile.light = 0.7f; // Emite luz alrededor del proyectil

            Projectile.usesLocalNPCImmunity = true; // Habilita inmunidad local para cada NPC
            Projectile.localNPCHitCooldown = 12; // Tiempo de enfriamiento de daño en NPC individualmente
        }

        public override void OnSpawn(IEntitySource source)
        {
            circleCenter = Projectile.Center;
        }


        /// <summary>
        /// Patrón de disparo en el Item: Dispara balas en un arco de 360° alrededor del jugador, con una velocidad basada en el ángulo hacia el objetivo. Cada bala se desvía ligeramente para crear un efecto de dispersión.
        /// </summary>
        public override void AI()
        {
            // ai[0] = ángulo radial inicial
            // ai[1] = temporizador
            // ai[2] = dirección de rotación

            Projectile.ai[1]++;

            float time = Projectile.ai[1] % 180;

            float initialAngle = Projectile.ai[0];

            float rotationDirection =
                MathF.Sign(Projectile.ai[2]);

            Vector2 offset =
                Projectile.Center - circleCenter;

            float actualRadius =
                offset.Length();

            const float ExpansionTime = 45f;
            const float RotationEnd = 90f;
            const float ContractionEnd = 135f;

            float maxRadius = 420f;

            // ROTACIÓN DEL ANILLO

            float radius = 0;

            float angularSpeed = 0.02f;

            Vector2 radial =
                offset.SafeNormalize(
                    PatternUtils.FromAngle(initialAngle)
                );

            Vector2 tangent =
                PatternUtils.Tangential(radial);

            // FASE

            float radialSpeed;

            if (time < ExpansionTime)
            {
                // EXPANSIÓN
                angularSpeed = 0.02f;
                float progress = time / 45f;

                radius =
                     maxRadius * MathHelper.SmoothStep(
                        0f,
                        1f,
                        progress
                    );

                float progressNext =
                     (time + 1f) / 45f;

                float radiusNext = maxRadius *
                    MathHelper.SmoothStep(
                        0f,
                        1f,
                        progressNext
                    );

                radialSpeed = radiusNext - radius;
            }
            else if (time < RotationEnd)
            {
                // ROTACIÓN
                radialSpeed = 0;
                radius = maxRadius;
                angularSpeed = 0.04f;
            }
            else if (time < ContractionEnd)
            {
                // CONTRACCIÓN.
                angularSpeed = 0.02f;
                float progress =
                    (time - maxRadius) / 45f;

                radius = maxRadius * (1 -
                    MathHelper.SmoothStep(
                        0f,
                        1f,
                        progress
                    )
                    );

                float progressNext =
                     (time + 1f - maxRadius) / 45f;

                float radiusNext = maxRadius * (1 -
                    MathHelper.SmoothStep(
                        0f,
                        1f,
                        progressNext
                    )
                    );

                radialSpeed = radiusNext - radius;
            }
            else
            {
                // EXPULSIÓN
                angularSpeed = 0.02f;
                float progress =
                    (time - ContractionEnd) / 45f;

                radius = maxRadius * (1 -
                    MathHelper.SmoothStep(
                        0f,
                        1f,
                        progress));

                float radiusNext = maxRadius * (1 -
                    MathHelper.SmoothStep(
                        0f,
                        1f,
                        (time + 1f - ContractionEnd) / 45f));

                radialSpeed = radiusNext - radius;

            }

            float tangentialSpeed = actualRadius * angularSpeed * rotationDirection;

            Projectile.velocity =
                radial * radialSpeed +
                tangent * tangentialSpeed;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 9; // The length of old position to be recorded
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
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.GemRuby, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f, 0, new Color(255, 0, 0), 1.1f);
            }
            SoundEngine.PlaySound(SoundID.Item21, Projectile.position);
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(circleCenter.X);
            writer.Write(circleCenter.Y);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            circleCenter.X = reader.ReadSingle();
            circleCenter.Y = reader.ReadSingle();
        }
    }
}

