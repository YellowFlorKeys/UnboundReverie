using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Tools.CatchingNets
{
    public class DreamTailwindProjectile : ModProjectile
    {
        public override void SetDefaults()
        {// Intento 4to
            Projectile.width = 19; // Ancho del hitbox del proyectil
            Projectile.height = 22; // Alto del hitbox del proyectil
            Projectile.aiStyle = -1; // AI personalizada
            Projectile.friendly = true; // Permite que el proyectil golpee NPCs
            Projectile.hostile = false; // Evita que dañe al jugador
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>(); // Tipo de daño (si se usa)
            Projectile.penetrate = -1; // Puede penetrar sin límite (la lógica de captura se encarga de detenerlo)
            Projectile.timeLeft = 180; // Duración del proyectil (3 segundos)
            Projectile.alpha = 127; // Transparencia
            Projectile.light = 0.6f; // Emisión de luz
            Projectile.ignoreWater = true; // Ignora la ralentización por agua
            Projectile.extraUpdates = 4; // Más actualizaciones para colisiones precisas
            Projectile.tileCollide = false;
            Projectile.scale = 2f;
        }

        public override void SetStaticDefaults()
        {
            // Configuración de estela de afterimage
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        // Propiedad para el objetivo de homing.
        private NPC HomingTarget
        {
            get => Projectile.ai[0] == 0 ? null : Main.npc[(int)Projectile.ai[0] - 1];
            set { Projectile.ai[0] = value == null ? 0 : value.whoAmI + 1; }
        }

        public override void AI()
        {
            float maxDetectRadius = 600f; // Radio máximo de detección

            // Si no tenemos objetivo, buscamos el más cercano
            if (HomingTarget == null)
            {
                HomingTarget = FindClosestNPC(maxDetectRadius);
            }

            // Si el objetivo ya no es válido, se reinicia
            if (HomingTarget != null && !IsValidTarget(HomingTarget))
            {
                HomingTarget = null;
            }

            // Si no hay objetivo, no modificamos la trayectoria
            if (HomingTarget == null)
                return;

            // Ajuste de la velocidad para perseguir suavemente el objetivo.
            float speed = Projectile.velocity.Length();
            float targetAngle = Projectile.AngleTo(HomingTarget.Center);
            Projectile.velocity = Projectile.velocity.ToRotation().AngleTowards(targetAngle, MathHelper.ToRadians(6)).ToRotationVector2() * speed;
            Projectile.rotation = Projectile.velocity.ToRotation();

            // Luego, comprobación de colisión manual con critters capturables:
            Player player = Main.player[Projectile.owner];
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                // Revisa si el NPC está activo y es capturable. No debe capturar PNJs vendedores.
                if (!npc.active || npc.catchItem <= 0 || npc.townNPC)
                    continue;

                // Comprueba intersección de hitboxes
                if (Projectile.Hitbox.Intersects(npc.Hitbox))
                {
                    // Llama a CheckCatchNPC
                    bool caught = NPC.CheckCatchNPC(npc, Projectile.Hitbox, player.HeldItem, player, lavaProofTool: true);

                    // Si se captura, mata el proyectil y, opcionalmente, genera un efecto
                    if (caught)
                    {
                        Dust.QuickDust(npc.Center, new Color(0, 255, 0)); // Efecto visual de ejemplo
                        break; // Salimos del bucle para no seguir intentando
                    }
                }
            }
        }

        // Sobrescribe Colliding para forzar la detección de colisión incluso con critters.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            // Si el hitbox del proyectil interseca el del NPC, forzamos la colisión.
            if (projHitbox.Intersects(targetHitbox))
            {
                return true;
            }
            return base.Colliding(projHitbox, targetHitbox);
        }

        // Busca el NPC más cercano dentro del radio especificado.
        public NPC FindClosestNPC(float maxDetectDistance)
        {
            NPC closestNPC = null;
            float sqrMaxDetectDistance = maxDetectDistance * maxDetectDistance;

            foreach (var target in Main.ActiveNPCs)
            {
                // Usa la validación que permite capturar critters.
                if (IsValidTarget(target))
                {
                    float sqrDistanceToTarget = Vector2.DistanceSquared(target.Center, Projectile.Center);
                    if (sqrDistanceToTarget < sqrMaxDetectDistance)
                    {
                        sqrMaxDetectDistance = sqrDistanceToTarget;
                        closestNPC = target;
                    }
                }
            }

            return closestNPC;
        }

        // Nueva versión: Permite capturar critters (sin filtrar por vida mínima).
        public bool IsValidTarget(NPC target)
        {
            // Se considera válido si:
            // - El NPC está activo.
            // - Tiene asignado un catchItem mayor que 0 (es capturable).
            // - No es un NPC de ciudad (townNPC).
            return target.active && target.catchItem > 0 && !target.townNPC;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 drawOrigin = new Vector2(texture.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                Vector2 drawPos = (Projectile.oldPos[k] - Main.screenPosition) + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            return true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Frozen, 3600);
            target.AddBuff(BuffID.Confused, 3600);
            target.AddBuff(BuffID.Weak, 3600);
            target.AddBuff(BuffID.Chilled, 3600);
            target.AddBuff(BuffID.Slow, 3600);
            target.AddBuff(BuffID.WindPushed, 7200);
        }
    }
}
