using System;
using Microsoft.Xna.Framework;
using UnboundReverie.Common.Players;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Projectiles.Javelins
{
    public class DreamPoonProjectile : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 7; // The length of old position to be recorded
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0; // The recording mode
        }

        public override void SetDefaults()
        {
            Projectile.width = 68; // The width of projectile hitbox
            Projectile.height = 14; // The height of projectile hitbox
            Projectile.aiStyle = 1; // The ai style of the projectile, please reference the source code of Terraria
            Projectile.friendly = true; // Can the projectile deal damage to enemies?
            Projectile.hostile = false; // Can the projectile deal damage to the player?
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>(); // Is the projectile shoot by a ranged weapon?
            Projectile.penetrate = 4; // How many monsters the projectile can penetrate. (OnTileCollide below also decrements penetrate for bounces as well)
            Projectile.timeLeft = 1200; // The live time for the projectile (60 = 1 second, so 600 is 10 seconds)
            Projectile.alpha = 144; // The transparency of the projectile, 255 for completely transparent. (aiStyle 1 quickly fades the projectile in) Make sure to delete this if you aren't using an aiStyle that fades in. You'll wonder why your projectile is invisible.
            Projectile.light = 0.8f; // How much light emit around the projectile
            Projectile.ignoreWater = true; // Does the projectile's speed be influenced by water?
            Projectile.tileCollide = false; // Can the projectile collide with tiles? || Dream tier: this projectile no longer collides, it pierces everything
            Projectile.extraUpdates = 2; // Set to above 0 if you want the projectile to update multiple time in a frame
            Projectile.scale = 1.5f;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            AIType = ProjectileID.JestersArrow; // Act exactly like Jester Arrow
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

        public override bool PreDraw(ref Color lightColor)
        {
            // Draws an afterimage trail. See https://github.com/tModLoader/tModLoader/wiki/Basic-Projectile#afterimage-trail for more information.

            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Vector2 drawOrigin = new Vector2(texture.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale * 1.2f, SpriteEffects.None, 0);
            }

            return true;

            
        }

        /// <summary>
        /// Estela de partículas rosas que siguen la traza del proyectil jabalina 5 o DreamPoon
        /// </summary>
        public override void PostAI()
        {
            if (Main.rand.NextBool(5))
            { // This is a random chance to spawn how many dusts,
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Confetti_Pink, Projectile.penetrate, Projectile.penetrate, 0, default, 2f);
            }

            FadeInAndOut(30);
        }

        public override void OnKill(int timeLeft)
        {
            // This code and the similar code above in OnTileCollide spawn dust from the tiles collided with. SoundID.Item10 is the bounce sound you hear.
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Confetti_Pink, Projectile.penetrate, Projectile.penetrate, 0, default, 2f);
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
        }
    }
}
