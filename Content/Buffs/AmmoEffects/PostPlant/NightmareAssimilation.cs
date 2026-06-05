using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Buffs.AmmoEffects.PostPlant
{
    // This class serves as an example of a debuff that causes constant loss of life
    // See ExampleLifeRegenDebuffPlayer.UpdateBadLifeRegen at the end of the file for more information
    public class NightmareAssimilation : ModBuff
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

    public class NightmareAssimilated : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public bool nightmareAssimilated = false; // This variable is used to check if the NPC is affected by the AuraStagger buff

        public override void ResetEffects(NPC npc)
        {
            // Reset the flag at the end of each frame
            nightmareAssimilated = false;
        }
        public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitByItem(npc, player, item, ref modifiers);
            // Check if the NPC has the buff
            if (npc.HasBuff<NightmareAssimilation>())
            {
                // Set the flag to true
                nightmareAssimilated = true;
                // Apply the debuff effect
                modifiers.FlatBonusDamage += 90; // Increase damage taken by n
            }
        }

        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            // Check if the NPC has the buff
            if (npc.HasBuff<NightmareAssimilation>())
            {

                // Set the flag to true
                nightmareAssimilated = true;
                // Apply the debuff effect
                modifiers.FlatBonusDamage += 90; // Increase damage taken by n
            }
        }

    }
}

