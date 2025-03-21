using Terraria;
using Terraria.ModLoader;

namespace UnboundReverie.Common.Players.SetBonuses
{
    // This ModPlayer facilitates a set bonus effect. This example shows how either ArmorSetBonusActivated or ArmorSetBonusHeld can be used depending on how you want the player to interact with the set bonus effect. 
    public class ArchSetBonus : ModPlayer
    {
        public bool ArchSet; // Indicates if the ExampleSet with ExampleHood is the active armor set.

        public override void ResetEffects()
        {
            ArchSet = false;
        }

        public override void ArmorSetBonusActivated() { }

        public override void ArmorSetBonusHeld(int holdTime)
        {
            if (!ArchSet)
            {
                return;
            }
        }
    }
}
