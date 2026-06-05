using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Buffs.AmmoEffects.Lategame;

namespace UnboundReverie.Content.Projectiles.Gels
{
    public class ArchGelProjectile : ModProjectile
    {

        public override void SetDefaults()
        {
            Projectile.width = 230;
            Projectile.height = 175;
            Projectile.aiStyle = 0;      // estilo de IA personalizado
            Projectile.friendly = true;  // afecta enemigos, no aliados
            Projectile.hostile = false;
            Projectile.penetrate = -1;    // atraviesa indefinidamente
            Projectile.timeLeft = 3600;    //
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.alpha = 252; // Transparencia del proyectil, 255 para completamente transparente.
            Projectile.usesLocalNPCImmunity = true; // Usar inmunidad local
            Projectile.localNPCHitCooldown = 2; // Tiempo de reutilización local


            Projectile.CritChance = 133; // Probabilidad de golpe crítico
        }


        public override void AI()
        {
            // Cada frame, con cierta probabilidad, generar varios polvos
            if (Main.rand.NextBool(3))
            {
                for (int i = 0; i < 4; i++)
                {
                    // Puedes variar un poco la posición para dar volumen
                    Vector2 offset = new(
                        Main.rand.NextFloat(-Projectile.width / 2, Projectile.width / 2),
                        Main.rand.NextFloat(-Projectile.height / 2, Projectile.height / 2)
                    );
                    Vector2 pos = Projectile.Center + offset;
                    Vector2 vel = Projectile.velocity * 0.8f + Main.rand.NextVector2Circular(0.5f, 0.5f);
                    Dust d = Dust.NewDustPerfect(pos, DustID.Firework_Red, vel*1.2f, 222, default, 10f);
                    Dust d1 = Dust.NewDustPerfect(pos, DustID.WhiteTorch, vel, 210, default, 7.5f);

                    d.noGravity = true;
                    d1.noGravity = true;
                }
            }

            Projectile.velocity *= 1.25f;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            // Infligir daño de fuego al enemigo
            target.AddBuff(ModContent.BuffType<ArchWarmth>(), 900000);

        }
    }
}
