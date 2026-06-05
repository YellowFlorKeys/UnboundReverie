using Terraria.ModLoader;
using Terraria.GameInput;
using UnboundReverie.Common.Systems;

namespace UnboundReverie.Common.Players
{
    public class EnhancePickPlayer : ModPlayer
    {
        public bool enhancePickActive = false;

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            // Activa el efecto si la tecla ha sido presionada
            if (Keybindings.EnhancePick.JustPressed)
            {
                enhancePickActive = true;
            }

            // Desactiva el efecto si la tecla ha sido soltada
            if (Keybindings.EnhancePick.JustReleased)
            {
                enhancePickActive = false;
            }
        }
    }
}

