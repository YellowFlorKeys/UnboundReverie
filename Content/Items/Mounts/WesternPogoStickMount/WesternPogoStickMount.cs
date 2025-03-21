using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Content.Buffs.MountsBuffs2;

namespace UnboundReverie.Content.Items.Mounts.WesternPogoStickMount
{
    // Este mount intenta simular el comportamiento del Pogo Stick:
    // - Al estar montado, el jugador cae al doble de velocidad y sufre menos daño por caída.
    // - Al pulsar de nuevo el salto en el aire se realiza un "front flip".
    public class WesternPogoStickMount : ModMount
    {
        // En este ejemplo no utilizamos datos específicos adicionales, pero podrías extenderlo
        // para incluir modificadores provenientes de equipables.

        public override void SetStaticDefaults()
        {
            // Propiedades de movimiento:
            MountData.jumpHeight = 75; // Altura base del salto.
            MountData.jumpSpeed = 60f; // Velocidad del salto.
            MountData.acceleration = 1.3f; // Aceleración al moverse.
            MountData.constantJump = false; // No se permite mantener pulsado el salto.
            MountData.heightBoost = 12; // Desplazamiento vertical respecto al suelo.
            MountData.fallDamage = 1f; // Anula el daño por caída
            MountData.runSpeed = 75f; // Velocidad máxima horizontal (ajústala para aproximar 28 mph).
            //MountData.swimSpeed = 75F; // Velocidad de nado
            MountData.dashSpeed = 80f; // El dash da un aumento pequeño en la velocidad
            MountData.flightTimeMax = 0; // No es un mount volador.
            MountData.emitsLight = true; // Emite luz
            MountData.usesHover = true; // Permite planear

            // Otros ajustes:
            MountData.fatigueMax = 0;
            // El buff que invoca este mount. Debes implementar este buff en tu mod.
            MountData.buff = ModContent.BuffType<WesternPogoStickBuff>();
            // Efecto visual al montar o desmontar.
            MountData.spawnDust = DustID.UltraBrightTorch;

            // Configuración de frames y offsets para la animación del mount:
            MountData.totalFrames = 4; // Cantidad total de frames de la animación.
            // Posiciones verticales del jugador para cada frame (en este ejemplo, sin offset).
            MountData.playerYOffsets = Enumerable.Repeat(20, MountData.totalFrames).ToArray(); // Fills an array with values for less repeating code
            MountData.xOffset = 13;
            MountData.yOffset = -12;
            MountData.playerHeadOffset = 22;
            MountData.bodyFrame = 3;

            // Animación en posición de pie:
            MountData.standingFrameCount = 4;
            MountData.standingFrameDelay = 12;
            MountData.standingFrameStart = 0;
            // Animación en movimiento (corriendo) en tierra:
            MountData.runningFrameCount = 4;
            MountData.runningFrameDelay = 12;
            MountData.runningFrameStart = 0;
            // Animación en el aire (al saltar o caer):
            MountData.inAirFrameCount = 1;
            MountData.inAirFrameDelay = 12;
            MountData.inAirFrameStart = 0;
            // Animación en reposo:
            MountData.idleFrameCount = 4;
            MountData.idleFrameDelay = 12;
            MountData.idleFrameStart = 0;
            MountData.idleFrameLoop = true;
            // Animación al nadar (igual que en el aire):
            MountData.swimFrameCount = MountData.inAirFrameCount;
            MountData.swimFrameDelay = MountData.inAirFrameDelay;
            MountData.swimFrameStart = MountData.inAirFrameStart;

            if (!Main.dedServ)
            {
                // Se establecen las dimensiones de la textura del mount.
                MountData.textureWidth = MountData.backTexture.Width() + 20;
                MountData.textureHeight = MountData.backTexture.Height();
            }
        }

        /// <summary>
        /// UpdateEffects se llama cada fotograma mientras el jugador esté montado.
        /// Aquí se pueden aplicar efectos adicionales al jugador.
        /// </summary>
        public override void UpdateEffects(Player player)
        {
            // Simula el efecto de "doble velocidad de caída":
            // Si el jugador está cayendo (velocidad vertical positiva), se duplica esa velocidad.
            if (player.velocity.Y > 0f)
            {
                player.velocity.Y *= 1.2f;
            }

            // Front flip: Si el jugador pulsa el salto en el aire (y no está en el suelo),
            // se activa una animación de giro frontal.
            // En este ejemplo, detectamos el salto en el aire y asignamos una rotación completa.
            // En un caso real, podrías animar suavemente la rotación o usar un sistema de temporizador.
            if (player.controlJump && !player.onTrack && player.releaseJump)
            {
                // Para evitar que se active constantemente, se podría comprobar un flag o que solo se active "JustPressed".
                // Aquí, simplemente se asigna una rotación completa.
                player.fullRotation = MathHelper.TwoPi;
            }
        }

        // Opcional: podrías sobreescribir otros métodos (como Draw) si quisieras personalizar aún más la apariencia del mount.
    }
}
