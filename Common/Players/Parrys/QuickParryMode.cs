using Terraria.ModLoader;
using UnboundReverie.Common.Configurations;

namespace UnboundReverie.Common.Players.Parrys
{
    /// <summary>
    /// <para>
    /// Modo alternativo del parry que require de más pulsaciones por bloqueo debido a la menor duración a cambio de menor recarga. 
    /// Este estilo de Parry es más afín a otros tipos de juegos que son más de acción y se requiere predecir patrones enemigos. 
    /// 
    /// No recomendable con otros mods que añaden otros tipos de habilidades con Keybindings por mera ergonomía, aunque no es imposible de usar con ellos.
    /// </para>
    /// </summary>
    public class QuickParryMode : ModPlayer
    {
    public override bool IsLoadingEnabled(Mod mod)
            => ModContent.GetInstance<ServerSideSettings>().AlternateParryMode;

        public override void ResetEffects()
        {
            // Activar o desactivar la bandera en DreamParry.
            // Si detectas problemas de orden (p. ej. ResetEffects llamado después),
            // puedes mover esto a PostUpdateEquips.
            var parryPlayer = Player.GetModPlayer<DreamParry>();
            parryPlayer.QuickParryModeActive = ModContent.GetInstance<ServerSideSettings>().AlternateParryMode;
        }
    } 
}
