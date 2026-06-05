using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players.SetBonuses;
using UnboundReverie.Common.Systems;

namespace UnboundReverie.Common.Players
{
    public class ReverieHitbox : ModPlayer
    {
        // Factor de reducción del hitbox (por defecto y con ArchSet)
        public float DefaultReductionFactor = 0.20f;
        public float ArchSetReductionFactor = 0.10f;

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            if (ShouldCancelHit(npc.Hitbox))
            {
                modifiers.Cancel(); // Evita el golpe si se esquiva
                modifiers.Knockback *= 0;
            }
        }

        public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
        {
            if (ShouldCancelHit(proj.Hitbox))
            {
                modifiers.Cancel(); // Evita el daño si el proyectil se esquiva
                modifiers.Knockback *= 0;
            }
        }

        /// <summary>
        /// Calcula el hitbox reducido y determina si el golpe entrante debe ser cancelado.
        /// Si el ataque no impacta el hitbox reducido, se cancela.
        /// </summary>
        private bool ShouldCancelHit(Rectangle incomingHitbox)
        {
            // Selecciona el factor de reducción según si el bonus ArchSet está activo.
            float reductionFactor = DefaultReductionFactor;
            if (Player.GetModPlayer<ArchSetBonus>().ArchSet)
            {
                reductionFactor = ArchSetReductionFactor;
            }

            // Obtiene el hitbox actual del jugador
            Rectangle playerHitbox = Player.Hitbox;
            int newWidth = (int)(playerHitbox.Width * reductionFactor);
            int newHeight = (int)(playerHitbox.Height * reductionFactor);

            // Crea un hitbox centrado en Player.Center con las nuevas dimensiones.
            Rectangle reducedHitbox = new Rectangle(
                Player.Center.ToPoint().X - newWidth / 2,
                Player.Center.ToPoint().Y - newHeight / 2,
                newWidth,
                newHeight);

            // Si el ataque no impacta el hitbox reducido, cancelamos el golpe.
            return !reducedHitbox.Intersects(incomingHitbox);
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (Keybindings.PhaseHitKeybind.JustPressed)
            {
                // Calcula el factor de reducción
                float reductionFactor = DefaultReductionFactor;
                if (Player.GetModPlayer<ArchSetBonus>().ArchSet)
                    reductionFactor = ArchSetReductionFactor;

                // Hitbox original y reducido
                Rectangle orig = Player.Hitbox;
                int w = (int)(orig.Width * reductionFactor);
                int h = (int)(orig.Height * reductionFactor);
                Rectangle reduced = new(
                    Player.Center.ToPoint().X - w / 2,
                    Player.Center.ToPoint().Y - h / 2, w, h);

                // Define el tipo de Dust y parámetros comunes
                int dustType = DustID.UltraBrightTorch;
                Color dustColor = new Color(127, 0, 255);
                float scale = 1f;
                int alpha = 0;

                // Espacio entre cada Dust (en píxeles)
                int step = 1;

                // Borde superior e inferior
                for (int x = reduced.Left; x <= reduced.Right; x += step)
                {
                    Vector2 topPos = new (x, reduced.Top);
                    Vector2 botPos = new (x, reduced.Bottom);
                    Dust.NewDustPerfect(topPos, dustType, Vector2.Zero, alpha, dustColor, scale);
                    Dust.NewDustPerfect(botPos, dustType, Vector2.Zero, alpha, dustColor, scale);
                }

                // Borde izquierdo y derecho (excluyendo esquinas para no duplicar)
                for (int y = reduced.Top + step; y < reduced.Bottom; y += step)
                {
                    Vector2 leftPos = new (reduced.Left, y);
                    Vector2 rightPos = new (reduced.Right, y);
                    Dust.NewDustPerfect(leftPos, dustType, Vector2.Zero, alpha, dustColor, scale);
                    Dust.NewDustPerfect(rightPos, dustType, Vector2.Zero, alpha, dustColor, scale);
                }
            }
        }

    }
}
