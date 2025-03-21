using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Buffs.TagDamages;

namespace UnboundReverie.Content.Projectiles.Whips
{
    public class ArchLashProjectile : ModProjectile
    {
        // ------------------------------------------------------------------------
        // Se usa para que el proyectil emplee la detección de colisión propia de látigos
        // y para que se puedan aplicar flasks (pociones) a él.
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.IsAWhip[Type] = true;
        }

        // ------------------------------------------------------------------------
        // Se establecen las propiedades del proyectil (tamaño, daño, colisión, etc.)
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = false; // Evita golpear a través de tiles sólidos.
            Projectile.extraUpdates = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 2;

            Projectile.WhipSettings.Segments = 120;
            Projectile.WhipSettings.RangeMultiplier = 5f;
            Projectile.light = 1f;

            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
        }

        // Propiedades para acceder a los valores de ai del proyectil
        private float Timer { get => Projectile.ai[0]; set => Projectile.ai[0] = value; }
        private float ChargeTime { get => Projectile.ai[1]; set => Projectile.ai[1] = value; }

        // ------------------------------------------------------------------------
        // Actualiza la lógica del proyectil cada tick.
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            UpdateRotationAndPosition(owner);

            // Si aún se está cargando, no se actualiza el timer ni la animación de swing.
            if (!HandleCharge(owner))
                return;

            Timer++;
            float swingTime = owner.itemAnimationMax * Projectile.MaxUpdates;
            if (Timer >= swingTime || owner.itemAnimation <= 0)
            {
                Projectile.Kill();
                return;
            }

            owner.heldProj = Projectile.whoAmI;

            if (Timer == swingTime / 2)
                PlayWhipCrackSound();

            TrySpawnDust(owner, swingTime);
        }

        // Actualiza la posición, rotación y dirección del sprite del proyectil.
        private void UpdateRotationAndPosition(Player owner)
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.Center = Main.GetPlayerArmPosition(Projectile) + Projectile.velocity * Timer;
            Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
        }

        // Maneja la mecánica de carga del látigo.
        // Si se deja de mantener el canal o se alcanza el tiempo de carga (60 ticks), retorna true.
        // De lo contrario, aumenta progresivamente segmentos y alcance, y reinicia la animación.
        private bool HandleCharge(Player owner)
        {
            if (!owner.channel || ChargeTime >= 40)
                return true;

            ChargeTime++;

            if (ChargeTime % 4 == 0)
                Projectile.WhipSettings.Segments += 12;

            Projectile.WhipSettings.RangeMultiplier += 1f / 40f;

            owner.itemAnimation = owner.itemAnimationMax;
            owner.itemTime = owner.itemTimeMax;

            return false;
        }

        // Reproduce el sonido "whip crack" en la punta del látigo a la mitad del swing.
        private void PlayWhipCrackSound()
        {
            List<Vector2> points = Projectile.WhipPointsForCollision;
            Projectile.FillWhipControlPoints(Projectile, points);
            SoundEngine.PlaySound(SoundID.Item153, points[points.Count - 1]);
        }

        // Genera polvo (dust) a lo largo del trayecto del látigo durante el swing,
        // creando el efecto visual de chispas que se desprenden.
        private void TrySpawnDust(Player owner, float swingTime)
        {
            float swingProgress = Timer / swingTime;
            float lerpA = Utils.GetLerpValue(0.1f, 0.7f, swingProgress, clamped: true);
            float lerpB = Utils.GetLerpValue(0.9f, 0.7f, swingProgress, clamped: true);

            // Solo genera polvo durante la parte activa del swing y con probabilidad.
            if (lerpA * lerpB > 0.5f && !Main.rand.NextBool(3))
            {
                List<Vector2> points = Projectile.WhipPointsForCollision;
                points.Clear();
                Projectile.FillWhipControlPoints(Projectile, points);

                int pointIndex = Main.rand.Next(points.Count - 10, points.Count);
                Rectangle spawnArea = Utils.CenteredRectangle(points[pointIndex], new Vector2(30f, 30f));

                int dustType = Main.rand.NextBool(3) ? DustID.TintableDustLighted : DustID.ShadowbeamStaff;
                Dust dust = Dust.NewDustDirect(spawnArea.TopLeft(), spawnArea.Width, spawnArea.Height, dustType, 0f, 0f, 100, Color.Purple);
                dust.position = points[pointIndex];
                dust.fadeIn = 0.3f;
                Vector2 spinningPoint = points[pointIndex] - points[pointIndex - 1];
                dust.noGravity = true;
                dust.velocity *= 0.5f;
                // Ajusta la velocidad del polvo para que salga perpendicular al segmento del látigo.
                dust.velocity += spinningPoint.RotatedBy(owner.direction * ((float)Math.PI / 2f));
                dust.velocity *= 0.5f;
            }
        }

        // Aplica diversos efectos y penalizaciones al golpear a un NPC.
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<ArchTagDamage>(), 3000);
            target.AddBuff(BuffID.ShadowFlame, 3000);
            target.AddBuff(BuffID.OnFire3, 3000);
            target.AddBuff(BuffID.Frostburn2, 3000);
            target.AddBuff(BuffID.Ichor, 3000);
            target.AddBuff(BuffID.CursedInferno, 3000);
            target.AddBuff(BuffID.WitheredArmor, 3000);
            target.AddBuff(BuffID.WitheredWeapon, 3000);
            target.AddBuff(BuffID.Burning, 3000);
            target.AddBuff(BuffID.Poisoned, 3000);
            target.AddBuff(BuffID.OnFire, 3000);
            target.AddBuff(BuffID.Bleeding, 3000);
            target.AddBuff(BuffID.BrokenArmor, 3000);
            target.AddBuff(BuffID.Suffocation, 3000);
            target.AddBuff(BuffID.Venom, 3000);
            target.AddBuff(BuffID.Midas, 3000);
            target.AddBuff(BuffID.Electrified, 3000);
            target.AddBuff(BuffID.Daybreak, 3000);
            Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;
            Projectile.damage = (int)(Projectile.damage * 0.98f); // Penalización de daño por múltiples golpes.
        }

        // Dibuja una línea (con textura de línea de pesca) entre todos los puntos de control
        // del látigo para rellenar huecos entre los sprites.
        private void DrawLine(List<Vector2> points)
        {
            Texture2D texture = TextureAssets.FishingLine.Value;
            Rectangle frame = texture.Frame();
            Vector2 origin = new Vector2(frame.Width / 2, 2);

            Vector2 pos = points[0];
            for (int i = 0; i < points.Count - 1; i++)
            {
                Vector2 diff = points[i + 1] - points[i];
                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Color color = Lighting.GetColor(points[i].ToTileCoordinates(), Color.White);
                Vector2 scale = new Vector2(1, (diff.Length() + 2) / frame.Height);

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, SpriteEffects.None, 0);
                pos += diff;
            }
        }

        // Dibuja el látigo de forma personalizada, segmentando la textura según el índice del punto.
        public override bool PreDraw(ref Color lightColor)
        {
            List<Vector2> controlPoints = new List<Vector2>();
            Projectile.FillWhipControlPoints(Projectile, controlPoints);

            // Dibuja la línea de conexión entre puntos.
            DrawLine(controlPoints);

            // Dibujo personalizado de cada segmento del látigo.
            SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 pos = controlPoints[0];

            for (int i = 0; i < controlPoints.Count - 1; i++)
            {
                GetSegmentFrameAndScale(i, controlPoints.Count, out Rectangle frame, out float scale);
                Vector2 origin = new Vector2(5, 8);
                Vector2 diff = controlPoints[i + 1] - controlPoints[i];
                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Color color = Lighting.GetColor(controlPoints[i].ToTileCoordinates());

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, flip, 0);
                pos += diff;
            }
            return false;
        }

        // Determina el marco (frame) y la escala para un segmento del látigo basado en su índice.
        // Resume las variaciones visuales que se aplican a la cabeza y a cada sección del látigo.
        private void GetSegmentFrameAndScale(int index, int totalPoints, out Rectangle frame, out float scale)
        {
            frame = new Rectangle(0, 0, 10, 26); // Marco predeterminado para la empuñadura.
            scale = 1f;

            if (index == totalPoints - 2)
            {
                // Cabeza del látigo: se ajusta el marco y la escala según el tiempo de extensión.
                frame.Y = 74;
                frame.Height = 18;
                Projectile.GetWhipSettings(Projectile, out float timeToFlyOut, out int _, out float _);
                float t = Timer / timeToFlyOut;
                scale = MathHelper.Lerp(0.5f, 1.5f, Utils.GetLerpValue(0.1f, 0.7f, t, true) * Utils.GetLerpValue(0.9f, 0.7f, t, true));
            }
            else if (index > 10)
            {
                frame.Y = 58;
                frame.Height = 16;
            }
            else if (index > 5)
            {
                frame.Y = 42;
                frame.Height = 16;
            }
            else if (index > 0)
            {
                frame.Y = 26;
                frame.Height = 16;
            }
        }
    }
}
