using Microsoft.Build.Utilities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Configurations;
using UnboundReverie.Common.Players;


namespace UnboundReverie.Common.Globals
{

    /// <summary>
    /// Adds per‑item mining AOE radius.
    /// </summary>
    public class RadialPick : GlobalItem
    {
        public override bool InstancePerEntity => true;
        public int MiningRadius { get; set; } = 0;

        public override GlobalItem Clone(Terraria.Item item, Terraria.Item itemClone)
        {
            var clone = (RadialPick)base.Clone(item, itemClone);
            clone.MiningRadius = MiningRadius;
            return clone;
        }
    }

    /// <summary>
    /// Handles AOE mining effect when tiles are broken.
    /// </summary>
    public class MiningEnhancerGlobalTile : GlobalTile
    {
        private static bool chainActive;
        private static readonly Dictionary<int, int> VanillaMinPick = new()
        {
            { TileID.Meteorite, 50 }, { TileID.Obsidian, 55 }, { TileID.Demonite, 55 },
            { TileID.Crimtane, 55 }, { TileID.Pearlstone, 65 }, { TileID.Crimstone, 65 },
            { TileID.Ebonstone, 65 }, { TileID.Hellstone, 65 }, { TileID.Cobalt, 100 },
            { TileID.Palladium, 100 }, { TileID.Orichalcum, 110 }, { TileID.Mythril, 110 },
            { TileID.Adamantite, 150 }, { TileID.Titanium, 150 }, { TileID.Chlorophyte, 200 },
            { TileID.LihzahrdBrick, 210 }, { TileID.LihzahrdAltar, 210 }
        };

        public override bool IsLoadingEnabled(Mod mod)
            => ModContent.GetInstance<ServerSideSettings>().MiningEnhanceToggle;

        public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (fail || effectOnly || chainActive)
                return;

            Player player = Main.LocalPlayer;
            var enhance = player.GetModPlayer<EnhancePickPlayer>();
            if (!enhance.enhancePickActive)
                return;

            var held = player.HeldItem;
            if (held?.IsAir == true)
                return;

            int radius = held.GetGlobalItem<RadialPick>().MiningRadius;
            if (radius <= 0)
                return;

            chainActive = true;
            TryAOEMine(i, j, radius, player);
            chainActive = false;
        }

        private static void TryAOEMine(int originX, int originY, int radius, Player player)
        {
            int maxX = Main.maxTilesX - 1;
            int maxY = Main.maxTilesY - 1;
            int pickPower = player.HeldItem.pick;

            for (int dx = -radius; dx <= radius; dx++)
            {
                int x = originX + dx;
                if (x < 0 || x > maxX) continue;

                for (int dy = -radius; dy <= radius; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    int y = originY + dy;
                    if (y < 0 || y > maxY) continue;

                    Tile tile = Main.tile[x, y];
                    if (!tile.HasTile || !tile.HasUnactuatedTile)
                        continue;

                    int required = GetRequiredPick(tile.TileType);
                    if (pickPower < required)
                        continue;

                    WorldGen.KillTile(x, y);
                }
            }
        }

        private static int GetRequiredPick(int tileType)
        {
            ModTile modTile = TileLoader.GetTile(tileType);
            if (modTile != null)
                return modTile.MinPick;

            return VanillaMinPick.TryGetValue(tileType, out int req) ? req : 0;
        }

        public override bool CanKillTile(int x, int y, int type, ref bool blockDamaged)
        {
            Player player = Main.LocalPlayer;
            Tile tile = Main.tile[x, y];
            if (!tile.HasTile || !tile.HasUnactuatedTile)
                return false;

            int required = GetRequiredPick(tile.TileType);
            return player.HeldItem.pick >= required && base.CanKillTile(x, y, type, ref blockDamaged);
        }
    }
}
