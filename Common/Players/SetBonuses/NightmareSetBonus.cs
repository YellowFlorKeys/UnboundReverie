using Terraria;
using Terraria.ModLoader;
using UnboundReverie.Content.Items.Armor.PostPlant;

namespace UnboundReverie.Common.Players.SetBonuses
{
    // This ModPlayer facilitates a set bonus effect. This example shows how either ArmorSetBonusActivated or ArmorSetBonusHeld can be used depending on how you want the player to interact with the set bonus effect. 
    public class NightmareSetBonus : ModPlayer
    {
        public bool NightmareSet; // Indicates if the ExampleSet with ExampleHood is the active armor set.
        public int ShadowStyle = 0; // This is the shadow to use. Note that ExampleHood.ArmorSetShadows will only be called if the full armor set is visible.

        public override void ResetEffects()
        {
            NightmareSet = false;
        }

        public override void ArmorSetBonusActivated()
        {
            if (!NightmareSet)
            {
                return;
            }
        }

        public override void ArmorSetBonusHeld(int holdTime)
        {
            if (!NightmareSet)
            {
                return;
            }
        }
    }
}
