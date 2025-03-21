using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Configurations;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Common.Globals
{
    // GlobalItem que añade la propiedad de radio extra de minería (efecto AOE).
    public class RadialPick : GlobalItem
    {
        // Cada instancia del item tendrá su propia variable.
        public override bool InstancePerEntity => true;

        public override GlobalItem Clone(Terraria.Item from, Terraria.Item to)
        {
            return base.Clone(from, to);
        }

        // Radio extra de minería; 0 significa que no se aplica el efecto.
        public int miningRadius = 0;
    }

    // GlobalTile que procesa la reacción en cadena del minado potenciado.
    // Se activa solo si la opción MiningEnhanceToggle está activa en el config.
    public class MiningEnhancerGlobalTile : GlobalTile
    {
        // Flag para evitar recursión en la reacción en cadena.
        private static bool chainKillActive = false;

        public override bool IsLoadingEnabled(Mod mod)
        {
            // Solo se carga este GlobalTile si el config lo permite.
            return ModContent.GetInstance<ServerSideSettings>().MiningEnhanceToggle;
        }

        public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            // Salir si el tile no fue destruido o si solo se procesan efectos.
            if (fail || effectOnly)
                return;

            // Evita recursión en la reacción.
            if (chainKillActive)
                return;

            chainKillActive = true;

            // Obtiene el jugador local.
            Player player = Main.LocalPlayer;
            if (player == null)
            {
                chainKillActive = false;
                return;
            }

            // Obtiene el item que el jugador tiene en la mano.
           Terraria.Item heldItem = player.HeldItem;
            if (heldItem == null || heldItem.IsAir)
            {
                chainKillActive = false;
                return;
            }

            // Obtiene la propiedad de radio de minería del item.
            RadialPick areaPick = heldItem.GetGlobalItem<RadialPick>();
            int miningRadius = areaPick.miningRadius;
            // Si no hay efecto AOE, se sale.
            if (miningRadius <= 0)
            {
                chainKillActive = false;
                return;
            }

            // Se itera sobre los tiles en un área definida por el radio extra.
            // Se omite el tile central (i, j) que ya fue destruido.
            for (int offsetX = -miningRadius; offsetX <= miningRadius; offsetX++)
            {
                for (int offsetY = -miningRadius; offsetY <= miningRadius; offsetY++)
                {
                    if (offsetX == 0 && offsetY == 0)
                        continue;

                    int x = i + offsetX;
                    int y = j + offsetY;

                    // Verifica que el tile sea válido, esté dentro del área visible y que el pico tenga suficiente poder.
                    if (IsTileValid(x, y) && IsTileWithinPlayerView(x, y, player) && HasEnoughPickPower(x, y, player))
                    {
                        WorldGen.KillTile(x, y, noItem: false, effectOnly: false);
                    }
                }
            }

            chainKillActive = false;
        }

        // Comprueba que el tile esté dentro de los límites del mundo, tenga un bloque activo y sin desactivación.
        private static bool IsTileValid(int x, int y)
        {
            return x >= 0 && x < Main.maxTilesX &&
                   y >= 0 && y < Main.maxTilesY &&
                   Main.tile[x, y].HasTile &&
                   Main.tile[x, y].HasUnactuatedTile;
        }

        // Comprueba que el tile se encuentre dentro del área visible en pantalla del jugador.
        private static bool IsTileWithinPlayerView(int x, int y, Player player)
        {
            // Cada tile mide 16x16 píxeles.
            int tileWorldX = x * 16;
            int tileWorldY = y * 16;
            Rectangle screenRect = new Rectangle((int)Main.screenPosition.X, (int)Main.screenPosition.Y, Main.screenWidth, Main.screenHeight);
            return screenRect.Contains(tileWorldX, tileWorldY);
        }

        // Verifica que el pico equipado tenga suficiente poder para destruir el tile.
        private static bool HasEnoughPickPower(int x, int y, Player player)
        {
            int targetTileType = Main.tile[x, y].TileType;
            int requiredPick = GetTileMinPick(targetTileType);
            int playerPickPower = player.HeldItem.pick;
            return playerPickPower >= requiredPick;
        }

        // Diccionario de fallback para determinar el valor mínimo de pico para tiles vanilla.
        private static readonly Dictionary<int, int> vanillaMinPickDictionary = new()
        {
            { TileID.Meteorite, 50 },
            { TileID.Obsidian, 55 },
            { TileID.Demonite, 55 },
            { TileID.Crimtane, 55 },
            { TileID.Pearlstone, 65 },
            { TileID.Crimstone, 65 },
            { TileID.Ebonstone, 65 },
            { TileID.Hellstone, 65 },
            { TileID.Cobalt, 100 },
            { TileID.Palladium, 100 },
            { TileID.Orichalcum, 110 },
            { TileID.Mythril, 110 },
            { TileID.Adamantite, 150 },
            { TileID.Titanium, 150 },
            { TileID.Chlorophyte, 200 },
            { TileID.LihzahrdBrick, 210 },
            { TileID.LihzahrdAltar, 210 }
        };

        // Intenta obtener el valor mínimo de pico requerido para el tile. Si el tile es modificado, se usa su propiedad; de lo contrario, se utiliza el diccionario.
        private static int GetTileMinPick(int targetTile)
        {
            ModTile modTile = TileLoader.GetTile(targetTile);
            if (modTile != null)
            {
                return modTile.MinPick;
            }
            if (vanillaMinPickDictionary.TryGetValue(targetTile, out int minPick))
            {
                return minPick;
            }
            return 0;
        }

        // Opcional: Sobrescribe CanKillTile para evitar romper tiles si no se cumplen las condiciones.
        public override bool CanKillTile(int x, int y, int type, ref bool blockDamaged)
        {
            Player player = Main.LocalPlayer;
            if (!IsTileValid(x, y) || !IsTileWithinPlayerView(x, y, player) || !HasEnoughPickPower(x, y, player))
                return false;

            return base.CanKillTile(x, y, type, ref blockDamaged);
        }
    }
}
