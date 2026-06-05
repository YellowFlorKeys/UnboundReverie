using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Buffs.AmmoEffects.HardMode;
using UnboundReverie.Content.Buffs.AmmoEffects.PostPlant;

namespace UnboundReverie.Content.Projectiles.Rockets
{
    public class NightmareRocketProjectile : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.IsARocketThatDealsDoubleDamageToPrimaryEnemy[Type] = true;
            ProjectileID.Sets.PlayerHurtDamageIgnoresDifficultyScaling[Type] = true;
            ProjectileID.Sets.RocketsSkipDamageForPlayers[Type] = true;
            ProjectileID.Sets.Explosive[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.penetrate = -1; // Penetra infinitamente.
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.alpha = 255; // Transparencia del proyectil, 255 para completamente transparente.
            Projectile.usesLocalNPCImmunity = true; // Habilita inmunidad local para cada NPC
            Projectile.localNPCHitCooldown = 2; // Tiempo de enfriamiento de daño en NPC individualmente
            Projectile.tileCollide = false;
            Projectile.scale = 1.6f;
            Projectile.extraUpdates = 1; // This makes the projectile go double as fast

            Projectile.CritChance = 75;
        }
        // Many projectiles fade in so that when they spawn they don't overlap the gun muzzle they appear from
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

        public override void AI()
        {
            // All projectiles have timers that help to delay certain events
            // Projectile.ai[0], Projectile.ai[1] — timers that are automatically synchronized on the client and server
            // Projectile.localAI[0], Projectile.localAI[0] — only on the client
            // In this example, a timer is used to control the fade in / out and despawn of the projectile
            Projectile.ai[1] += 1f;
            FadeInAndOut(15);

            if (Projectile.owner == Main.myPlayer && Projectile.timeLeft <= 3)
            {
                Projectile.PrepareBombToBlow();
            }
            else
            {
                if (Math.Abs(Projectile.velocity.X) >= 8f || Math.Abs(Projectile.velocity.Y) >= 8f)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float posOffsetX = 0f;
                        float posOffsetY = 0f;
                        if (i == 1)
                        {
                            posOffsetX = Projectile.velocity.X * 0.5f;
                            posOffsetY = Projectile.velocity.Y * 0.5f;
                        }

                        Dust fireDust = Dust.NewDustDirect(new Vector2(Projectile.position.X + 3f + posOffsetX, Projectile.position.Y + 3f + posOffsetY) - Projectile.velocity * 0.5f,
                            Projectile.width - 8, Projectile.height - 8, DustID.PurpleTorch, 0f, 0f, 100);
                        fireDust.scale *= 2f + Main.rand.Next(10) * 0.1f;
                        fireDust.velocity *= 0.2f;
                        fireDust.noGravity = true;

                        Dust smokeDust = Dust.NewDustDirect(new Vector2(Projectile.position.X + 3f + posOffsetX, Projectile.position.Y + 3f + posOffsetY) - Projectile.velocity * 0.5f, Projectile.width - 8, Projectile.height - 8, DustID.Smoke, 0f, 0f, 100, default, 0.5f);
                        smokeDust.fadeIn = 1f + Main.rand.Next(5) * 0.1f;
                        smokeDust.velocity *= 0.05f;
                    }
                }

                if (Math.Abs(Projectile.velocity.X) <= 15f && Math.Abs(Projectile.velocity.Y) <= 15f)
                {
                    Projectile.velocity *= 1.01f;
                }
            }

            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X) + MathHelper.PiOver2;
            }
        }


        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.timeLeft = 3; // Prepara la explosión.
            return false; // Permite que atraviese bloques.
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<NightmareAssimilation>(), 60000);
            Projectile.PrepareBombToBlow();
            base.OnHitNPC(target, hit, damageDone);

        }

        public override void PrepareBombToBlow()
        {
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.Resize(1080, 1080);
            Projectile.knockBack = 10f;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 2;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);

            Projectile.Resize(540, 540);

            for (int i = 0; i < 5; i++)
            {
                Dust smokeDust = Dust.NewDustDirect(Projectile.Center, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 230, default, 3f);
                smokeDust.velocity *= 5f;
            }

            for (int j = 0; j < 22; j++)
            {
                Dust fireDust = Dust.NewDustDirect(Projectile.Center, Projectile.width, Projectile.height, DustID.PurpleTorch, 0f, 0f, 150, default, 12f);
                fireDust.noGravity = true;
                fireDust.velocity *= 19f;
                fireDust = Dust.NewDustDirect(Projectile.Center, Projectile.width, Projectile.height, DustID.BlueFairy, 0f, 0f, 230, default, 6f);
                fireDust.velocity *= 8f;
            }

            // Spawn a bunch of smoke gores.
            for (int k = 0; k < 7; k++)
            {
                float speedMulti = 2.5f;
                if (k == 1)
                {
                    speedMulti = 1.25f;
                }

                Gore smokeGore = Gore.NewGoreDirect(Projectile.GetSource_Death(), Projectile.Center, default, Main.rand.Next(GoreID.Smoke1, GoreID.Smoke3 + 1), 4.5f);
                smokeGore.velocity *= speedMulti;
                smokeGore.velocity += Vector2.One;
                smokeGore = Gore.NewGoreDirect(Projectile.GetSource_Death(), Projectile.Center, default, Main.rand.Next(GoreID.Smoke1, GoreID.Smoke3 + 1), 4.5f);
                smokeGore.velocity *= speedMulti;
                smokeGore.velocity.X -= 1f;
                smokeGore.velocity.Y += 1f;
                smokeGore = Gore.NewGoreDirect(Projectile.GetSource_Death(), Projectile.Center, default, Main.rand.Next(GoreID.Smoke1, GoreID.Smoke3 + 1), 4.5f);
                smokeGore.velocity *= speedMulti;
                smokeGore.velocity.X += 1f;
                smokeGore.velocity.Y -= 1f;
                smokeGore = Gore.NewGoreDirect(Projectile.GetSource_Death(), Projectile.Center, default, Main.rand.Next(GoreID.Smoke1, GoreID.Smoke3 + 1), 4.5f);
                smokeGore.velocity *= speedMulti;
                smokeGore.velocity -= Vector2.One;
            }

            // Rocket II explosion that damages tiles.
            //if (Projectile.owner == Main.myPlayer) {
            //	int blastRadius = 3; // Rocket IV: 5, Mini Nuke Rocket II: 7

            //	int minTileX = (int)(Projectile.Center.X / 16f - blastRadius);
            //	int maxTileX = (int)(Projectile.Center.X / 16f + blastRadius);
            //	int minTileY = (int)(Projectile.Center.Y / 16f - blastRadius);
            //	int maxTileY = (int)(Projectile.Center.Y / 16f + blastRadius);

            // Make sure the tiles are inside the world.
            // Utils.ClampWithinWorld(ref minTileX, ref maxTileX, ref minTileY, ref maxTileY);

            // Check to see if the walls should be destroyed, too.
            //	bool wallSplode = Projectile.ShouldWallExplode(Projectile.position, blastRadius, minTileX, maxTileX, minTileY, maxTileY);
            // Do the damage.
            //	Projectile.ExplodeTiles(Projectile.position, blastRadius, minTileX, maxTileX, minTileY, maxTileY, wallSplode);
            //}
        }
    }
}