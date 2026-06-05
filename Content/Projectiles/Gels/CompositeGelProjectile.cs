using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Buffs.AmmoEffects.Composite;

namespace UnboundReverie.Content.Projectiles.Gels
{
    public class CompositeGelProjectile : ModProjectile
    {

        public override void SetDefaults()
        {
            Projectile.width = 260;
            Projectile.height = 205;
            Projectile.aiStyle = 0;      // estilo de IA personalizado
            Projectile.friendly = true;  // afecta enemigos, no aliados
            Projectile.hostile = false;
            Projectile.penetrate = -1;    // atraviesa indefinidamente
            Projectile.timeLeft = 4200;    //
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.alpha = 252; // Transparencia del proyectil, 255 para completamente transparente.
            Projectile.usesLocalNPCImmunity = true; // Usar inmunidad local
            Projectile.localNPCHitCooldown = 1; // Tiempo de reutilización local


            Projectile.CritChance = 167; // Probabilidad de golpe crítico
        }


        public override void AI()
        {
            // Cada frame, con cierta probabilidad, generar varios polvos
            if (Main.rand.NextBool(2))
            {
                for (int i = 0; i < 7; i++)
                {
                    // Puedes variar un poco la posición para dar volumen
                    Vector2 offset = new(
                        Main.rand.NextFloat(-Projectile.width / 2, Projectile.width / 2),
                        Main.rand.NextFloat(-Projectile.height / 2, Projectile.height / 2)
                    );
                    Vector2 pos = Projectile.Center + offset;
                    Vector2 vel = Projectile.velocity * 0.9f + Main.rand.NextVector2Circular(0.5f, 0.5f);
                    Dust d = Dust.NewDustPerfect(pos, DustID.YellowTorch, vel*1.2f, 192, default, 12f);
                    Dust d1 = Dust.NewDustPerfect(pos, DustID.WhiteTorch, vel, 222, default, 8f);

                    d.noGravity = true;
                    d1.noGravity = true;
                }
            }

            Projectile.velocity *= 1.3f;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            // Infligir daño de fuego al enemigo
            target.AddBuff(ModContent.BuffType<FusionSmelting>(), 900000);

        }
    }
}
