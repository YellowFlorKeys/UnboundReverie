using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SteelSeries.GameSense.DeviceZone;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Dusts;

namespace UnboundReverie.Content.Projectiles.CurtainRounds
{
    public class AuraSlug : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 31;
            Projectile.height = 31;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.penetrate = 2;
            Projectile.timeLeft = 300;

            Projectile.extraUpdates = 1;

            Projectile.usesLocalNPCImmunity = true; // Habilita inmunidad local para cada NPC
            Projectile.localNPCHitCooldown = 20; // Tiempo de enfriamiento de daño en NPC individualmente
        }

        /// <summary>
        /// Patrón de disparo: Dispara 12 balas en un arco de 360° alrededor del jugador, con una velocidad basada en el ángulo hacia el objetivo. Cada bala se desvía ligeramente para crear un efecto de dispersión.
        /// </summary>
        public override void AI()
        {
            Projectile.velocity.Y += Projectile.ai[0];
            if (Main.rand.NextBool(3))
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.BlueTorch, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            }
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5; // The length of old position to be recorded
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0; // The recording mode
        }

        public override bool PreDraw(ref Color lightColor)// projects the afterimage
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 drawOrigin = new(texture.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                Vector2 drawPos = (Projectile.oldPos[k] - Main.screenPosition) + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }

            return true;
        }

        public override void OnKill(int timeLeft)
        {
            for (int k = 0; k < 2; k++)
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.WaterCandle, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f, 0, new Color(32, 108, 255), 1.1f);
            }
            SoundEngine.PlaySound(SoundID.Item21, Projectile.position);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.ai[0] += 0.01f;
        }
    }
}

