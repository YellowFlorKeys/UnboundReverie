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
    public class LucidSprite : ModProjectile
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

        //public ref float DelayTimer => ref Projectile.ai[1];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true; // Make the cultist resistant to this projectile, as it's resistant to all homing projectiles.
            //explosive
            ProjectileID.Sets.RocketsSkipDamageForPlayers[Type] = true;
            ProjectileID.Sets.Explosive[Type] = true;
            Main.projFrames[Projectile.type] = 4;

            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
        }
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.scale = 1.2f;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 1500;
            Projectile.light = 1.2f; // How much light emit around the projectile
            Projectile.ignoreWater = true; // Does the projectile's speed be influenced by water?
            //To do: next tier also explodes | done
            Projectile.tileCollide = false;
            Projectile.ArmorPenetration = 65535;

            Projectile.extraUpdates = 3;

            Projectile.usesLocalNPCImmunity = true; // Habilita inmunidad local para cada NPC
            Projectile.localNPCHitCooldown = 2; // Tiempo de enfriamiento de daño en NPC individualmente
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

        // Custom AI
        public override void AI()
        {
            float maxDetectRadius = 1300f; // The maximum radius at which a projectile can detect a target

            // All projectiles have timers that help to delay certain events
            // Projectile.ai[0], Projectile.ai[1] — timers that are automatically synchronized on the client and server
            // Projectile.localAI[0], Projectile.localAI[0] — only on the client
            // In this example, a timer is used to control the fade in / out and despawn of the projectile
            Projectile.ai[0] += 1f;

            FadeInAndOut(6);

            // Loop through the 4 animation frames, spending 5 ticks on each
            // Projectile.frame — index of current frame
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                // Or more compactly Projectile.frame = ++Projectile.frame % Main.projFrames[Projectile.type];
                if (++Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.frame = 0;
            }

            // Despawn this projectile after 1 second (60 ticks)
            // You can use Projectile.timeLeft = 60f in SetDefaults() for same goal
            //Change: The projectile already despawns when exploding
            /*if (Projectile.ai[0] >= 60f)
                Projectile.Kill();*/

            // Set both direction and spriteDirection to 1 or -1 (right and left respectively)
            // Projectile.direction is automatically set correctly in Projectile.Update, but we need to set it here or the textures will draw incorrectly on the 1st frame.
            Projectile.direction = Projectile.spriteDirection = (Projectile.velocity.X > 0f) ? 1 : -1;

            // Since our sprite has an orientation, we need to adjust rotation to compensate for the draw flipping
            if (Projectile.spriteDirection == -1)
            {
                Projectile.rotation += MathHelper.Pi;
                // For vertical sprites use MathHelper.PiOver2
            }
            //Homing:

            // First, we find a homing target if we don't have one
            if (HomingTarget == null || !IsValidTarget(HomingTarget))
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
            Projectile.velocity = Projectile.velocity.ToRotation().AngleTowards(targetAngle, MathHelper.ToRadians(18)).ToRotationVector2() * length;
            Projectile.rotation = Projectile.velocity.ToRotation();
            //Debug done: Main.NewText($"GenesisSpark homes into {HomingTarget.FullName}. Position: {HomingTarget.Center}");

            //explosive:
            if (Projectile.owner == Main.myPlayer && Projectile.timeLeft <= 3)
            {
                Projectile.PrepareBombToBlow();
            }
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

        public override void PrepareBombToBlow()
        {
            Projectile.tileCollide = false;
            Projectile.alpha = 250;
            Projectile.Resize(1450, 1450);
            Projectile.knockBack = 8.4f;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true; // Habilita inmunidad local para cada NPC
            Projectile.localNPCHitCooldown = 1; // Tiempo de enfriamiento de daño en NPC individualmente
            Projectile.extraUpdates = 1;
        }
        public override void OnKill(int timeLeft)
        {
            Projectile.Resize(1450, 1450);

            // Efectos visuales y sonoros de la explosión
            for (int i = 0; i < 2; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, ModContent.DustType<Sparkle>(), Projectile.oldVelocity.X * 1.6f, Projectile.oldVelocity.Y * 1.6f, 0, new Color(255, 255, 0), 1.6f);
            }

            SoundEngine.PlaySound(SoundID.Item100, Projectile.position);

            for (int j = 0; j < 2; j++)
            {
                Dust GemRuby = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GemAmber, 0f, 0f, 128, default, 4f);
                GemRuby.noGravity = true;
                GemRuby.velocity *= 5.5f;
            }

        }
        public override bool PreDraw(ref Color lightColor)
        {
            // SpriteEffects helps to flip texture horizontally and vertically
            SpriteEffects spriteEffects = SpriteEffects.None;
            if (Projectile.spriteDirection == -1)
                spriteEffects = SpriteEffects.FlipHorizontally;

            // Getting texture of projectile
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            // Calculating frameHeight and current Y pos dependence of frame
            // If texture without animation frameHeight is always texture.Height and startY is always 0
            int frameHeight = texture.Height / Main.projFrames[Type];
            int startY = frameHeight * Projectile.frame;

            // Get this frame on texture
            Rectangle sourceRectangle = new Rectangle(0, startY, texture.Width, frameHeight);

            // Alternatively, you can skip defining frameHeight and startY and use this:
            // Rectangle sourceRectangle = texture.Frame(1, Main.projFrames[Type], frameY: Projectile.frame);

            Vector2 origin = sourceRectangle.Size() / 2f;

            // If image isn't centered or symmetrical you can specify origin of the sprite
            // (0,0) for the upper-left corner
            float offsetX = 20f;
            origin.X = (float)(Projectile.spriteDirection == 1 ? sourceRectangle.Width - offsetX : offsetX);

            // If sprite is vertical
            // float offsetY = 20f;
            // origin.Y = (float)(Projectile.spriteDirection == 1 ? sourceRectangle.Height - offsetY : offsetY);


            // Applying lighting and draw current frame
            Color drawColor = Projectile.GetAlpha(lightColor);
            Main.EntitySpriteDraw(texture,
                Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY),
                sourceRectangle, drawColor, Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);

            Vector2 drawOrigin = new Vector2(texture.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                // Calculate the frame value of this projectile in the past 
                int frameCountOfPrevious = Projectile.frameCounter - k;
                int frameAdjustment = (int)MathF.Floor((float)frameCountOfPrevious / 0.25f);
                int oldFrame = Utils.ModulusPositive(Projectile.frame + frameAdjustment, Main.projFrames[Type]);

                // Change the frame that will be drawn
                Rectangle drawRectangle = texture.Frame(1, Main.projFrames[Type], 0, oldFrame);

                Vector2 drawPos = (Projectile.oldPos[k] - Main.screenPosition) + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, drawRectangle, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            // It's important to return false, otherwise we also draw the original texture.
            return false;
        }
    }
}
