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
        private const float DefaultReductionFactor = 0.2f;
        private const float ArchSetReductionFactor = 0.1f;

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

            // Obtiene el hitbox actual del jugador.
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
                // Para depuración: dibuja un destello en el centro del hitbox reducido.
                float reductionFactor = DefaultReductionFactor;
                if (Player.GetModPlayer<ArchSetBonus>().ArchSet)
                {
                    reductionFactor = ArchSetReductionFactor;
                }
                Rectangle playerHitbox = Player.Hitbox;
                int newWidth = (int)(playerHitbox.Width * reductionFactor);
                int newHeight = (int)(playerHitbox.Height * reductionFactor);
                Vector2 reducedCenter = Player.Center;
                Dust.NewDustPerfect(reducedCenter, DustID.HallowedTorch, Vector2.Zero, 30, new Color(127, 0, 255), 1f);
            }
        }
    }
}
