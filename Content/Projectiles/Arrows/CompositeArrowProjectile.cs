using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Buffs.AmmoEffects.Composite;

namespace UnboundReverie.Content.Projectiles.Arrows
{
    public class CompositeArrowProjectile : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6; // The length of old position to be recorded
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0; // The recording mode
        }

        public int cycleLength = 8; // Duración del ciclo de fade in/out en ticks

        public override void SetDefaults()
        {
            Projectile.width = 72; // The width of projectile hitbox
            Projectile.height = 29; // The height of projectile hitbox
            Projectile.aiStyle = 1; // The ai style of the projectile, please reference the source code of Terraria
            Projectile.friendly = true; // Can the projectile deal damage to enemies?
            Projectile.hostile = false; // Can the projectile deal damage to the player?
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>(); // Is the projectile shoot by a ranged weapon?
            Projectile.penetrate = -1; // How many monsters the projectile can penetrate. (OnTileCollide below also decrements penetrate for bounces as well)
            Projectile.timeLeft = 960; // The live time for the projectile (60 = 1 second, so 600 is 10 seconds)
            Projectile.alpha = 255; // The transparency of the projectile, 255 for completely transparent. (aiStyle 1 quickly fades the projectile in) Make sure to delete this if you aren't using an aiStyle that fades in. You'll wonder why your projectile is invisible.
            Projectile.light = 1f; // How much light emit around the projectile
            Projectile.ignoreWater = true; // Does the projectile's speed be influenced by water?
            Projectile.tileCollide = false; // Can the projectile collide with tiles?
            Projectile.CritChance = 200;
            Projectile.scale = 2f;
            Projectile.extraUpdates = 2; // This makes the projectile go triple as fast

            Projectile.usesLocalNPCImmunity = true; // Habilita inmunidad local para cada NPC
            Projectile.localNPCHitCooldown = 1; // Tiempo de enfriamiento de daño en NPC individualmente

            Projectile.ArmorPenetration = 65535;

            AIType = ProjectileID.JestersArrow; // Comportamiento similar a Jester Arrow
        }


        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            // Infligir daño de fuego al enemigo
            target.AddBuff(ModContent.BuffType<CompoundBolting>(), 900000);
        }

        public void FadeInAndOut(int cycleLength, int spawnFadeTicks = 30)
        {
            // más visible (menor = más opaco)
            int minAlpha = 10;
            // más transparente (mayor = más invisible)
            int maxAlpha = 250;  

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

            FadeInAndOut(cycleLength);
            for (int i = 0; i < 4; i++)
            {
                float posOffsetX = 0f;
                float posOffsetY = 0f;
                if (i%2 == 1)
                {
                    posOffsetX = Projectile.velocity.X * 0.5f;
                    posOffsetY = Projectile.velocity.Y * 0.5f;
                }

                Dust fireDust = Dust.NewDustDirect(new Vector2(Projectile.position.X + 3f + posOffsetX, Projectile.position.Y + 3f + posOffsetY) - Projectile.velocity * 0.5f,
                    Projectile.width - 8, Projectile.height - 8, DustID.YellowTorch, 0f, 0f, 100);
                fireDust.scale *= 1.6f + Main.rand.Next(9) * 0.1f;
                fireDust.velocity *= 5f;
                fireDust.noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            // Draws an afterimage trail. See https://github.com/tModLoader/tModLoader/wiki/Basic-Projectile#afterimage-trail for more information.

            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Vector2 drawOrigin = new Vector2(texture.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }

            return true;
        }

        public override void OnKill(int timeLeft)
        {
            // This code and the similar code above in OnTileCollide spawn dust from the tiles collided with. SoundID.Item10 is the bounce sound you hear.
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
        }
    }
}