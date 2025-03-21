using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TItem = Terraria.Item; // Alias para evitar conflicto

namespace UnboundReverie.Common.Players
{
    public class KickstartPlayer : ModPlayer
    {
        public override IEnumerable<TItem> AddStartingItems(bool mediumCoreDeath) //Bonus a jugadores de núcleo medio
        {
            if (mediumCoreDeath)
            {
                return new[] {
                    new TItem(ItemID.HealingPotion)
                };
            }
            // Objetos extra para todo jugador recién creado
            return new[] {
                new TItem(ItemID.Chest, 18),
                new TItem(ItemID.GoldOre, 150),
                new TItem(ItemID.Torch, 333),
                new TItem(ItemID.Cloud, 25),
                new TItem(ItemID.HoneyBed, 1),
                new TItem(ItemID.PearlwoodTable, 12),
                new TItem(ItemID.PearlwoodChair, 12),
                new TItem(ItemID.Wood, 300),
                new TItem(ItemID.StoneBlock, 300)
            };
        }

        public override void ModifyStartingInventory(IReadOnlyDictionary<string, List<TItem>> itemsByMod, bool mediumCoreDeath)
        {
            itemsByMod["Terraria"].RemoveAll(item => item.type == ItemID.IronAxe);
        }
    }
}
