using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Buffs.AmmoEffects.PostSkeletron
{
    // This class serves as an example of a debuff that causes constant loss of life
    // See ExampleLifeRegenDebuffPlayer.UpdateBadLifeRegen at the end of the file for more information
    public class EasternOutshine : ModBuff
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

    public class EasternOutshone : GlobalNPC
    {
        // Flag checking when life regen debuff should be activated
        public override bool InstancePerEntity => true;

        public bool easternOutshone = false; // This variable is used to check if the NPC is affected by the AuraStagger buff

        public override void ResetEffects(NPC npc)
        {
            // Reset the flag at the end of each frame
            easternOutshone = false;
        }

        public override void PostAI(NPC npc)
        {
            if (npc.HasBuff(ModContent.BuffType<EasternOutshine>()))
            {
                // Set the flag to true
                easternOutshone = true;
                npc.honeyWet = true; // reduces movement speed by 80%
                npc.honeyMovementSpeed = 0.2f;
                
                npc.confused = true; // causes the NPC to be confused

                if (npc.defense > 20)
                {
                    npc.defense -= 20; // impairs defense stat
                }
            }
        }
    }
}