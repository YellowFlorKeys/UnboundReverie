using Microsoft.Xna.Framework;
using Terraria.GameInput;
using Terraria.ModLoader;
using UnboundReverie.Common.Systems;

namespace UnboundReverie.Common.Players
{
    public class InstantDescent : ModPlayer
    {
        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (Keybindings.QuickDescent.JustPressed)
            {
                if (Player.velocity.Y < 0)
                Player.velocity.Y = 0f;

                Player.velocity.Y += 2f;
            }
        }
    }
}
