using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameInput; // Para TriggersSet
using UnboundReverie.Common.Systems; // Suponiendo que aquí defines tus Hotkeys

namespace UnboundReverie.Common.Players
{
    public class DreamParry : ModPlayer
    {
        // Valores base:
        public int BaseParryDuration = 90; // 60 ticks (1.5 segundos)
        public int BaseParryCooldown = 24;  // 30 ticks (0.4 segundo)
        public int BaseReflectDamage => Player.statDefense; // Por defecto, basado en la defensa

        // Bonificaciones que pueden modificarse por accesorios:
        public int ParryDurationBonus = 0;
        public int ParryCooldownBonus = 0;
        public int ReflectDamageBonus = 0;

        // Propiedades calculadas:
        public int ParryDuration => BaseParryDuration + ParryDurationBonus;
        public int ParryCooldownDuration => BaseParryCooldown + ParryCooldownBonus;
        public int ReflectDamage => BaseReflectDamage + ReflectDamageBonus;

        // Variables de estado
        public bool parryActive = false;
        private int parryTimer = 0;
        private int parryCooldownTimer = 0;

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            // Se activa el parry al pulsar la hotkey, siempre que no esté en cooldown ni ya activo.
            if (Keybindings.ParryHit.JustPressed && parryCooldownTimer <= 0 && !parryActive)
            {
                parryActive = true;
                parryTimer = ParryDuration;

                // Efecto visual al activar el parry
                for (int i = 0; i < 4; i++)
                {
                    Vector2 pos = Player.Center;
                    Dust.NewDustPerfect(pos, DustID.UltraBrightTorch, Main.rand.NextVector2Circular(5f, 5f), 90, Color.HotPink, 2f);
                }
            }
        }

        public override void PostUpdate()
        {
            // Actualiza el temporizador del parry
            if (parryActive)
            {
                parryTimer--;
                if (parryTimer <= 0)
                {
                    parryActive = false;
                    parryCooldownTimer = ParryCooldownDuration;
                }
            }
            else if (parryCooldownTimer > 0)
            {
                parryCooldownTimer--;
            }
        }

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            if (parryActive)
            {
                // Cancela el golpe y elimina el Knockback
                modifiers.Cancel();
                modifiers.Knockback *= 0f;

                // Refleja daño al NPC usando el valor de ReflectDamage
                int direction = npc.Hitbox.X > Player.Hitbox.X ? 1 : -1;
                npc.CalculateHitInfo(ReflectDamage, direction, true, 10, ModContent.GetInstance<ReverieDamageClass>(), true, 1.1f);

                // Efecto visual al reflejar daño
                Dust.NewDust(Player.position, Player.width, Player.height, DustID.HallowedTorch, 0.5f, 0.5f, 64, Color.Purple, 2f);
            }
        }
        public override void ResetEffects()
        {
            ReflectDamageBonus = 0;
            ParryCooldownBonus = 0;
            ParryDurationBonus = 0;
        }

        public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
        {
            if (parryActive)
            {
                // Cancelamos el golpe y evitamos knockback
                modifiers.Cancel();
                modifiers.Knockback *= 0f;

                // Si el proyectil es reflejable, lo invertimos.
                // Agregar condiciones para filtrar proyectiles no reflejables.
                if (!proj.minion && proj.hostile)
                {
                    // Invertir la velocidad y aumentarla
                    proj.velocity = -proj.velocity*2;

                    // Cambiar los flags: se vuelve amigable para que dañe al emisor. Ignora bloques
                    proj.hostile = false;
                    proj.friendly = true;
                    proj.tileCollide = false;

                    // Opcional, asignamos un nuevo daño basado en ReflectDamage.
                    proj.damage += ReflectDamage;
                }

                // Efecto visual al reflejar
                Dust.NewDust(Player.position, Player.width, Player.height, DustID.HallowedTorch, 0.5f, 0.5f, 64, Color.Violet, 1.6f);
            }
        }
    }
}
