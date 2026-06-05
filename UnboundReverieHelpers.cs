using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnboundReverie
{
    public partial class  UnboundReverie : Mod
    {
        /// <summary> <para>
        /// Helper para teletransportarse a larga distancia, 
        /// se encarga de mandar el packet al server para que este se encargue de teletransportar al jugador. <br/>
        /// Evita problemas de desync</para>
        /// </summary>
        /// <param name="player">El jugador en el Cliente</param>
        /// <param name="dest">Vector de la ubicación de destino</param>
        /// <param name="mod">Controla los paquetes de bytes</param>
        public static void RequestLongRangeTeleport(Player player, Vector2 dest, Mod mod)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                player.Teleport(dest, TeleportationStyleID.DebugTeleport);
                return;
            }

            ModPacket packet = mod.GetPacket();
            packet.Write((byte)UnboundReverie.MessageTyp.HookRequestTeleport);
            packet.Write(player.whoAmI);
            packet.WriteVector2(dest);
            packet.Send();
        }

    }
}