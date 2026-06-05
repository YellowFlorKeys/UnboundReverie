using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Projectiles.Gels
{
    public class EasternGelProjectile : ModProjectile
    {

        public override void SetDefaults()
        {
            Projectile.width = 190;
            Projectile.height = 150;
            Projectile.friendly = true;  // afecta enemigos, no aliados
            Projectile.hostile = false;

            Projectile.penetrate = 12;    // atraviesa 12 enemigos
            Projectile.timeLeft = 1200;    //
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            
            Projectile.usesLocalNPCImmunity = true; // Usar inmunidad local para control de daño
            Projectile.localNPCHitCooldown = 40; // Tiempo de reutilización local para control de daño

            Projectile.alpha = 222; // Transparencia del gel, alta para que se noten mejor las partículas de fuego
        }

        public override void AI()
        {
            // Generar partículas de fuego
            if (Main.rand.NextBool(8))
            {
                var d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height,
                    DustID.OrangeTorch, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f);
                d.noGravity = true;
                d.scale = 10f;
            }

            // Dar un poco de impulso extra hacia adelante
            Projectile.velocity *= 1.02f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            // Infligir daño de fuego al enemigo
            target.AddBuff(ModContent.BuffType<Buffs.AmmoEffects.PostSkeletron.EasternBlazes>(), 7500);
        }
    }
}
