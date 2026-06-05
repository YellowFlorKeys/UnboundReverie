using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Projectiles.Gels
{
    public class OneiricGelProjectile : ModProjectile
    {
        
        public override void SetDefaults()
        {
            Projectile.width = 205;
            Projectile.height = 160;

            Projectile.friendly = true;  // afecta enemigos, no aliados
            Projectile.hostile = false;

            Projectile.penetrate = -1;    // atraviesa indefinidamente
            Projectile.timeLeft = 2100;    //
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();

            Projectile.alpha = 243; // Transparencia del proyectil, 255 para completamente transparente.
            Projectile.usesLocalNPCImmunity = true; // Usar inmunidad local para evitar daño excesivo
            Projectile.localNPCHitCooldown = 10; // Tiempo de reutilización local para evitar daño excesivo

            Projectile.CritChance = 33; // crítico base, se suma al del arma. Se muestra en el tooltip de la munición, no del proyectil.
        }

        public override void AI()
        {
            // Cada frame, con cierta probabilidad, generar varios polvos
            if (Main.rand.NextBool(5))
            {
                for (int i = 0; i < 3; i++)
                {
                    // Puedes variar un poco la posición para dar volumen
                    Vector2 offset = new(
                        Main.rand.NextFloat(-Projectile.width / 2, Projectile.width / 2),
                        Main.rand.NextFloat(-Projectile.height / 2, Projectile.height / 2)
                    );
                    Vector2 pos = Projectile.Center + offset;
                    Vector2 vel = Projectile.velocity * 0.3f + Main.rand.NextVector2Circular(0.5f, 0.5f);
                    Dust d = Dust.NewDustPerfect(pos, DustID.PinkTorch, vel, 192, default, 10.5f);
                    Dust d1 = Dust.NewDustPerfect(pos, DustID.WhiteTorch, vel*2, 0, default, 7f);

                    d.noGravity = true;
                    d1.noGravity = true;
                }
            }

            Projectile.velocity *= 1.1f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            // Infligir daño de fuego al enemigo
            target.AddBuff(ModContent.BuffType<Buffs.AmmoEffects.HardMode.DreamBlaze>(), 24000);
        }
    }
}
