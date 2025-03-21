using Terraria;
using Terraria.ModLoader;

namespace UnboundReverie.Common.Players.SetBonuses
{
    // This ModPlayer facilitates a set bonus effect. This example shows how either ArmorSetBonusActivated or ArmorSetBonusHeld can be used depending on how you want the player to interact with the set bonus effect. 
    public class NorthSetBonus : ModPlayer
    {
        public bool NorthSet; // Indicates if the ExampleSet with ExampleHood is the active armor set.

        public override void ResetEffects()
        {
            NorthSet = false;
        }

        public override void ArmorSetBonusActivated()
        {
            if (!NorthSet)
            {
                return;
            }
        }

        public override void ArmorSetBonusHeld(int holdTime)
        {
            if (!NorthSet)
            {
                return;
            }
        }
    }
}
