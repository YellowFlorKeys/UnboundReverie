using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Buffs.AmmoEffects.PostPlant
{
    // This class serves as an example of a debuff that causes constant loss of life
    // See ExampleLifeRegenDebuffPlayer.UpdateBadLifeRegen at the end of the file for more information
    public class EerieHex : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;  // Is it a debuff?
            Main.pvpBuff[Type] = true; // Players can give other players buffs, which are listed as pvpBuff
            Main.buffNoSave[Type] = true; // Causes this buff not to persist when exiting and rejoining the world
            BuffID.Sets.LongerExpertDebuff[Type] = true; // If this buff is a debuff, setting this to true will make this buff last twice as long on players in expert mode
        }

        // Allows you to make this buff give certain effects to the given player
    }

    public class EerieCursed : GlobalNPC
    {
        // Flag checking when life regen debuff should be activated
        public override bool InstancePerEntity => true;

        public bool eerieCursed = false; // This variable is used to check if the NPC is affected by the AuraStagger buff

        public override void ResetEffects(NPC npc)
        {
            // Reset the flag at the end of each frame
            eerieCursed = false;
        }

        public override void PostAI(NPC npc)
        {
            if (npc.HasBuff(ModContent.BuffType<EerieHex>()))
            {
                // Set the flag to true
                eerieCursed = true;
                npc.honeyWet = true; // reduces movement speed by 90%
                npc.honeyMovementSpeed = 0.1f;
                npc.defense = 0; // impairs defense stat
                npc.confused = true; // causes the NPC to be confused
                npc.immune[BuffID.Confused] = 0; // removes immunity to the confused debuff
                npc.midas = true; // causes the NPC to be cursed
                // npc.SuperArmor = false; // Cripples the NPC's super armor, allowing it to be affected by attacks for normal damage
            }
        }
    }
}