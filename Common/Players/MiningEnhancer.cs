using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnboundReverie.Common.Players
{
    public class MiningEnhancerPlayer : ModPlayer
    {
        /*public bool EnhancedMining { get; set; } // Usamos propiedad en lugar de campo directo.*/

        public void SetDefaults()
        {
            Player.wallSpeed *= 5;
            Player.ToggleLight();
            Player.treasureMagnet = true;
        }
    }
}
