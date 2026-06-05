using Terraria.ModLoader;

namespace UnboundReverie.Common.Systems
{
    // Acts as a container for keybinds registered by this mod.
    // See Common/Players/ExampleKeybindPlayer for usage.
    public class Keybindings : ModSystem
    {
        public static ModKeybind PhaseHitKeybind { get; private set; }
        public static ModKeybind ParryHit { get; private set; }

        public static ModKeybind EnhancePick { get; private set; }

        public static ModKeybind QuickDescent { get; private set; }
        //public static ModKeybind LearningExampleKeybind { get; private set; }

        public override void Load()
        {
            // Registers a new keybind
            // We localize keybinds by adding a Mods.{ModName}.Keybind.{KeybindName} entry to our localization files. The actual text displayed to English users is in en-US.hjson
            PhaseHitKeybind = KeybindLoader.RegisterKeybind(Mod, "ShowHitbox", "C");
            ParryHit = KeybindLoader.RegisterKeybind(Mod, "ParryHit", "F");
            EnhancePick = KeybindLoader.RegisterKeybind(Mod, "EnhancePick", "Mouse1");
            QuickDescent = KeybindLoader.RegisterKeybind(Mod, "QuickDescent", "S");
            //LearningExampleKeybind = KeybindLoader.RegisterKeybind(Mod, "LearningExample", "O");
        }

        // Please see ExampleMod.cs' Unload() method for a detailed explanation of the unloading process.
        public override void Unload()
        {
            // Not required if your AssemblyLoadContext is unloading properly, but nulling out static fields can help you figure out what's keeping it loaded.
            PhaseHitKeybind = null;
            ParryHit = null;
            EnhancePick = null;
            QuickDescent = null;
            //LearningExampleKeybind = null;
        }
    }
}
