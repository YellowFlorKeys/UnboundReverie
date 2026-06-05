using Terraria;
using Terraria.ModLoader;

namespace UnboundReverie.Common.Globals
{
    public class AuraMagnet : GlobalItem
    {
        public override bool InstancePerEntity => true;

        public override GlobalItem Clone(Terraria.Item from, Terraria.Item to)
        {
            return base.Clone(from, to);
        }
        public override void GrabRange(Terraria.Item item, Player player, ref int grabRange)
        {
                // Aumenta el rango de recogida en 5100 pixeles.
                grabRange += 5100;
        }

    }
}
