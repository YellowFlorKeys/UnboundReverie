using Terraria.ModLoader;

namespace UnboundReverie.Common.Systems
{
    public class Keybindings : ModSystem
    {
        public static ModTouchButton PhaseHitKeybind { get; private set; }
        public static ModTouchButton ParryHit { get; private set; }
        public static ModTouchButton EnhancePick { get; private set; }
        public static ModTouchButton QuickDescent { get; private set; }

        public override void Load()
        {
            PhaseHitKeybind = TouchButtonLoader.RegisterTouchButton(Mod, "ShowHitbox");
            ParryHit = TouchButtonLoader.RegisterTouchButton(Mod, "ParryHit");
            EnhancePick = TouchButtonLoader.RegisterTouchButton(Mod, "EnhancePick");
            QuickDescent = TouchButtonLoader.RegisterTouchButton(Mod, "QuickDescent");
        }

        public override void Unload()
        {
            PhaseHitKeybind = null;
            ParryHit = null;
            EnhancePick = null;
            QuickDescent = null;
        }
    }
}
