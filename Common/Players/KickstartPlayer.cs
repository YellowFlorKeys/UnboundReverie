using System.Collections.Generic;
using Terraria.ID;
using Terraria.ModLoader;
using TItem = Terraria.Item; // Alias para evitar conflicto

namespace UnboundReverie.Common.Players
{
    /// <summary>
    /// Da un empujón al jugador al darle objetos útiles extra para la exploración del comienzo del juego y construcción de viviendas para PNJs
    /// </summary>
    public class KickstartPlayer : ModPlayer
    {
        public override bool IsLoadingEnabled(Mod mod) => 
            ModContent.GetInstance<Configurations.ServerSideSettings>().KickstartNewPlayer;
        public override IEnumerable<TItem> AddStartingItems(bool mediumCoreDeath) //Bonus a jugadores de núcleo medio
        {
            // Objetos extra para todo jugador recién creado
            return new[] {
                new TItem(ItemID.CoralTorch, 9000),
                new TItem(ItemID.HoneyBed, 6),
                new TItem(ItemID.ObsidianTable, 18),
                new TItem(ItemID.ObsidianChair, 18),
                new TItem(ItemID.ObsidianPlatform, 9000),
            };
        }
    }
}
