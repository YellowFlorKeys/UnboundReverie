using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Dusts;

namespace UnboundReverie.Content.Projectiles.MagicBolts
{
    public class AuraCounter : ModProjectile
    {
        // Store the target NPC using Projectile.ai[0]
        private NPC HomingTarget
        {
            get => Projectile.ai[0] == 0 ? null : Main.npc[(int)Projectile.ai[0] - 1];
            set
            {
                Projectile.ai[0] = value == null ? 0 : value.whoAmI + 1;
            }
        }


        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true; // Make the cultist resistant to this projectile, as it's resistant to all homing projectiles.
            //explosive
            ProjectileID.Sets.RocketsSkipDamageForPlayers[Type] = true;
            ProjectileID.Sets.Explosive[Type] = true;
            // Estela
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.scale = 0.5f;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 1050;
            Projectile.light = 1f; // How much light emit around the projectile
            Projectile.ignoreWater = true; // Does the projectile's speed be influenced by water?
            //To do: next tier also explodes
            Projectile.tileCollide = false;
            Projectile.ArmorPenetration = 255;
            Projectile.extraUpdates = 2;

            Projectile.usesLocalNPCImmunity = true; // Habilita inmunidad local para cada NPC
            Projectile.localNPCHitCooldown = 5; // Tiempo de enfriamiento de daño en NPC individualmente
        }

        public void FadeInAndOut(int cycleLength, int spawnFadeTicks = 30)
        {
            // Parámetros ajustables
            int minAlpha = 10;   // más visible (menor = más opaco)
            int maxAlpha = 250;  // más transparente (mayor = más invisible)

            // extraUpdates: si >0, AI() se llama extraUpdates+1 veces por tick.
            float updatesPerTick = Projectile.extraUpdates + 1;

            // Inicialización: usamos localAI[0] como contador de llamadas a AI
            if (Projectile.localAI[0] == 0f)
                Projectile.localAI[0] = 1f; // marca que arrancó (no 0 para distinguir)

            // Incrementamos contador (lo convertiremos a "ticks" reales abajo)
            Projectile.localAI[0] += 1f;

            // Convertimos el contador de llamadas a "ticks reales"
            float ticksSinceSpawn = Projectile.localAI[0] / updatesPerTick;

            // --- Fase inicial (única): spawn fade-in ---
            if (ticksSinceSpawn <= spawnFadeTicks)
            {
                float t = ticksSinceSpawn / spawnFadeTicks; // 0..1
                                                            // Desde invisible (255) hasta minAlpha en spawnFadeTicks ticks
                Projectile.alpha = (int)MathHelper.Lerp(255f, (float)minAlpha, t);
                return;
            }

            // --- Ciclo indefinido ---
            float ticksIntoCycle = (ticksSinceSpawn - spawnFadeTicks) % cycleLength;
            float cyclePos = ticksIntoCycle / cycleLength; // 0..1 over cycle

            // Triangle wave: 0 -> 1 -> 0 across cycle
            float tri;
            if (cyclePos <= 0.5f)
                tri = cyclePos * 2f;        // 0 -> 1
            else
                tri = (1f - cyclePos) * 2f; // 1 -> 0

            // Mapeamos tri (0..1..0) a alpha (maxAlpha .. minAlpha .. maxAlpha)
            // Queremos que tri = 1 => alpha = minAlpha (más visible)
            Projectile.alpha = (int)MathHelper.Lerp(maxAlpha, minAlpha, tri);
        }

        // Custom AI
        public override void AI()
        {
            float maxDetectRadius = 900f; // The maximum radius at which a projectile can detect a target

            FadeInAndOut(12);

            /* A short delay to homing behavior after being fired
            if (DelayTimer < 2)
            {
                DelayTimer += 1;
                return;
            } Tier 6: no delay*/

            // First, we find a homing target if we don't have one
            if (HomingTarget == null)
            {
                HomingTarget = FindClosestNPC(maxDetectRadius);
            }

            // If we have a homing target, make sure it is still valid. If the NPC dies or moves away, we'll want to find a new target
            if (HomingTarget != null && !IsValidTarget(HomingTarget))
            {
                HomingTarget = null;
            }

            // If we don't have a target, don't adjust trajectory
            if (HomingTarget == null)
                return;

            // If found, we rotate the projectile velocity in the direction of the target.
            // We only rotate by 3 degrees an update to give it a smooth trajectory. Increase the rotation speed here to make tighter turns
            float length = Projectile.velocity.Length();
            float targetAngle = Projectile.AngleTo(HomingTarget.Center);
            Projectile.velocity = Projectile.velocity.ToRotation().AngleTowards(targetAngle, MathHelper.ToRadians(10)).ToRotationVector2() * length;
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (Projectile.owner == Main.myPlayer && Projectile.timeLeft <= 3)
            {
                Projectile.PrepareBombToBlow();
            }
        }

        public override bool PreDraw(ref Color lightColor) //projects afterimage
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

        // Finding the closest NPC to attack within maxDetectDistance range
        // If not found then returns null
        public NPC FindClosestNPC(float maxDetectDistance)
        {
            NPC closestNPC = null;

            // Using squared values in distance checks will let us skip square root calculations, drastically improving this method's speed.
            float sqrMaxDetectDistance = maxDetectDistance * maxDetectDistance;

            // Loop through all NPCs
            foreach (var target in Main.ActiveNPCs)
            {
                // Check if NPC able to be targeted. 
                if (IsValidTarget(target))
                {
                    // The DistanceSquared function returns a squared distance between 2 points, skipping relatively expensive square root calculations
                    float sqrDistanceToTarget = Vector2.DistanceSquared(target.Center, Projectile.Center);

                    // Check if it is within the radius
                    if (sqrDistanceToTarget < sqrMaxDetectDistance)
                    {
                        sqrMaxDetectDistance = sqrDistanceToTarget;
                        closestNPC = target;
                    }
                }
            }

            return closestNPC;
        }

        public bool IsValidTarget(NPC target)
        {
            // This method checks that the NPC is:
            // 1. active (alive)
            // 2. chaseable (e.g. not a cultist archer)
            // 3. max life bigger than 5 (e.g. not a critter)
            // 4. can take damage (e.g. moonlord core after all it's parts are downed)
            // 5. hostile (!friendly)
            // 6. not immortal (e.g. not a target dummy)
            // 7. doesn't have solid tiles blocking a line of sight between the projectile and NPC
            return target.CanBeChasedBy() && (target.damage > 0 || target.lifeMax > 9);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.timeLeft = 3; // Prepara la explosión.
            return false; // Permite que atraviese bloques.
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.PrepareBombToBlow();
            base.OnHitNPC(target, hit, damageDone);
        }

        public override void PrepareBombToBlow() //explosion stats: tier 6
        {
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.Resize(666, 666);
            Projectile.knockBack = 7f;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
        }
        public override void OnKill(int timeLeft)
        {
            Projectile.Resize(666, 666);
            // Efectos visuales y sonoros de la explosión
            for (int i = 0; i < 2; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, ModContent.DustType<Sparkle>(), Projectile.oldVelocity.X * 0.6f, Projectile.oldVelocity.Y * 0.6f, 0, new Color(127, 0, 255), 1.1f);
            }

            SoundEngine.PlaySound(SoundID.Item89, Projectile.position);

            for (int j = 0; j < 3; j++)
            {
                Dust Shadowflame = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0f, 0f, 150, default, 2.2f);
                Shadowflame.noGravity = true;
                Shadowflame.velocity *= 5f;
            }
            
        }
    }
}
