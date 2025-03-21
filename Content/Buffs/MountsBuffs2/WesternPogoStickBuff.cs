using Terraria;
using Terraria.ModLoader;
using UnboundReverie.Content.Items.Mounts.WesternPogoStickMount;

namespace UnboundReverie.Content.Buffs.MountsBuffs2
{
    public class WesternPogoStickBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true; // The time remaining won't display on this buff
            Main.buffNoSave[Type] = true; // This buff won't save when you exit the world
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.mount.SetMount(ModContent.MountType<WesternPogoStickMount>(), player);
            player.buffTime[buffIndex] = 10; // reset buff time
        }
    }
}
