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
    public class CosmicRay : ModProjectile
    {
        private const float MaxRadius = 525f;

        private const float ExpansionEnd = 45f;
        private const float OrbitEnd = 105f;
        private const float CollapseEnd = 165f;
        private const float CycleTime = 180f;

        private const float ExpansionAngularSpeed = 0.012f;
        private const float OrbitAngularSpeed = 0.040f;
        private const float CollapseAngularSpeed = 0.055f;

        private Vector2 circleCenter;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 12;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 64;
            Projectile.height = 64;

            Projectile.friendly = true;
            Projectile.DamageType =
                ModContent.GetInstance<ReverieDamageClass>();

            Projectile.penetrate = -1;

            // Tres ciclos de 180 ticks.
            Projectile.timeLeft = 540;

            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;

            Projectile.extraUpdates = 1;

            Projectile.light = 0.8f;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void OnSpawn(IEntitySource source)
        {
            circleCenter = Projectile.Center;
        }

        public override void AI()
        {
            float time =
                Projectile.ai[1];

            Projectile.ai[1]++;

            float cycleTime =
                time % CycleTime;

            float cycleIndex =
                MathF.Floor(time / CycleTime);

            float initialAngle =
                Projectile.ai[0];

            float direction =
                MathF.Sign(Projectile.ai[2]);

            if (direction == 0f)
                direction = 1f;

            float radius;

            /*
             * =========================
             * RADIO
             * =========================
             */

            if (cycleTime < ExpansionEnd)
            {
                float progress =
                    cycleTime / ExpansionEnd;

                radius =
                    MaxRadius *
                    MathHelper.SmoothStep(
                        0f,
                        1f,
                        progress
                    );
            }
            else if (cycleTime < OrbitEnd)
            {
                radius = MaxRadius;
            }
            else if (cycleTime < CollapseEnd)
            {
                float progress =
                    (cycleTime - OrbitEnd) /
                    (CollapseEnd - OrbitEnd);

                radius =
                    MaxRadius *
                    (1f -
                        MathHelper.SmoothStep(
                            0f,
                            1f,
                            progress
                        ));
            }
            else
            {
                float progress =
                    (cycleTime - CollapseEnd) /
                    (CycleTime - CollapseEnd);

                radius =
                    MaxRadius *
                    MathHelper.SmoothStep(
                        0f,
                        1f,
                        progress
                    );
            }

            /*
             * =========================
             * PULSO RADIAL
             * =========================
             */

            if (cycleTime >= ExpansionEnd &&
                cycleTime < CollapseEnd)
            {
                float pulse =
                    MathF.Sin(
                        time * 0.09f +
                        initialAngle
                    ) * 1.6f;

                radius += pulse;
            }

            /*
             * =========================
             * ÁNGULO
             * =========================
             */
           
            float angularDisplacement =
                PatternUtils.GetAngularDisplacement(
                    cycleTime,
                    ExpansionEnd,
                    OrbitEnd,
                    CollapseEnd,
                    ExpansionAngularSpeed,
                    OrbitAngularSpeed,
                    CollapseAngularSpeed,
                    1.35f
                );

             /*
             * Rotación acumulada entre ciclos.
             */
            float rebirthOffset =
                cycleIndex *
                (direction > 0f
                    ? MathHelper.PiOver4
                    : -MathHelper.PiOver4);

            /*
             * Pequeña oscilación.
             */
            float wobble =
                MathF.Sin(
                    time * 0.08f +
                    initialAngle
                ) * 0.27f;

            /*
             * Ángulo final.
             */
            float orbitAngle =
                initialAngle +
                rebirthOffset +
                direction *
                angularDisplacement +
                wobble;

            Vector2 radial =
                Vector2.UnitX.RotatedBy(
                    orbitAngle
                );

            /*
             * Posición absoluta.
             */
            Projectile.Center =
                circleCenter +
                radial * radius;

            /*
             * Rotación visual.
             */
            Projectile.rotation =
                radial.ToRotation() +
                MathHelper.PiOver2;

            Projectile.velocity =
                Vector2.Zero;

            /*
             * Dust durante la implosión.
             */
            if (cycleTime >= OrbitEnd &&
                cycleTime < CollapseEnd &&
                Main.rand.NextBool(8))
            {
                Dust.NewDustPerfect(
                    Projectile.Center,
                    DustID.GemTopaz,
                    radial * -2f,
                    100,
                    new Color(255, 255, 180),
                    0.8f
                );
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture =
                TextureAssets.Projectile[Type].Value;

            Vector2 drawOrigin =
                new(
                    texture.Width * 0.5f,
                    texture.Height * 0.5f
                );

            for (int k = Projectile.oldPos.Length - 1;
                 k > 0;
                 k--)
            {
                Vector2 drawPos =
                    (Projectile.oldPos[k] -
                     Main.screenPosition) +
                    drawOrigin +
                    new Vector2(
                        0f,
                        Projectile.gfxOffY
                    );

                Color color =
                    Projectile.GetAlpha(lightColor) *
                    ((Projectile.oldPos.Length - k) /
                     (float)Projectile.oldPos.Length);

                Main.EntitySpriteDraw(
                    texture,
                    drawPos,
                    null,
                    color,
                    Projectile.rotation,
                    drawOrigin,
                    Projectile.scale,
                    SpriteEffects.None,
                    0
                );
            }

            return true;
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

        public override void OnKill(int timeLeft)
        {
            for (int k = 0; k < 8; k++)
            {
                Dust.NewDust(
                    Projectile.position +
                    Projectile.velocity,
                    Projectile.width,
                    Projectile.height,
                    DustID.GemTopaz,
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-2f, 2f),
                    0,
                    new Color(255, 255, 0),
                    1.2f
                );
            }

            SoundEngine.PlaySound(
                SoundID.Item21,
                Projectile.position
            );
        }
    }
}