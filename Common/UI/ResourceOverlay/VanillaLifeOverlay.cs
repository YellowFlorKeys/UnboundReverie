using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Common.UI.ResourceOverlay
{
    // Define las categorías de overlay
    public enum LifeOverlayCategory
    {
        None,
        ClassicHeart,     // Asset igual a TextureAssets.Heart o Heart2
        FancyHeartFill,   // "FancyClassic/Heart_Fill" o "FancyClassic/Heart_Fill_B"
        BarsFill,         // "HorizontalBars/HP_Fill" o "HP_Fill_Honey"
        FancyPanel,       // "FancyClassic/Heart_Left", "Heart_Middle", "Heart_Right", "Heart_Right_Fancy", "Heart_Single_Fancy"
        BarsPanel         // "HorizontalBars/HP_Panel_Middle"
    }

    public class VanillaLifeOverlay : ModResourceOverlay
    {
        // Cache de assets vanilla
        private readonly Dictionary<string, Asset<Texture2D>> vanillaAssetCache = new();

        // Cache de texturas para cada categoría y tier.
        private Asset<Texture2D> heartTextureTier1, heartTextureTier2;
        private Asset<Texture2D> fancyPanelTextureTier1, fancyPanelTextureTier2;
        private Asset<Texture2D> barsFillingTextureTier1, barsFillingTextureTier2;
        private Asset<Texture2D> barsPanelTextureTier1, barsPanelTextureTier2;

        // Definición de patrones para cada categoría.
        // (Las rutas son relativas a la carpeta de assets de vanilla, cámbialas según necesites)
        private readonly string[] fancyHeartFillPaths = { "Images/UI/PlayerResourceSets/FancyClassic/Heart_Fill", "Images/UI/PlayerResourceSets/FancyClassic/Heart_Fill_B" };
        private readonly string[] fancyPanelPaths = { "Images/UI/PlayerResourceSets/FancyClassic/Heart_Left", "Images/UI/PlayerResourceSets/FancyClassic/Heart_Middle", "Images/UI/PlayerResourceSets/FancyClassic/Heart_Right", "Images/UI/PlayerResourceSets/FancyClassic/Heart_Right_Fancy", "Images/UI/PlayerResourceSets/FancyClassic/Heart_Single_Fancy" };
        private readonly string[] barsFillPaths = { "Images/UI/PlayerResourceSets/HorizontalBars/HP_Fill", "Images/UI/PlayerResourceSets/HorizontalBars/HP_Fill_Honey" };
        private readonly string[] barsPanelPaths = { "Images/UI/PlayerResourceSets/HorizontalBars/HP_Panel_Middle" };

        public override void PostDrawResource(ResourceOverlayDrawContext context)
        {
            Asset<Texture2D> asset = context.texture;

            // Determina el tier del overlay basándose en StatRisePlayer.
            StatRisePlayer statPlayer = Main.LocalPlayer.GetModPlayer<StatRisePlayer>();
            int tier = 0;
            if (statPlayer.OneiricHeartyBerries > 0 || statPlayer.OneiricStarfruits > 0)
                tier = 1;
            if (statPlayer.WesternAmbrosias > 0 || statPlayer.NorthernStellarFruits > 0)
                tier = 2;
            if (tier == 0)
                return;

            LifeOverlayCategory category = GetCategoryForAsset(asset);
            if (category == LifeOverlayCategory.None)
                return;

            // Se puede limitar la cantidad de recursos dibujados (por ejemplo, en grupos de dos)
            // Aquí se usa AmountOfLifeHearts, pero se puede ajustar según la lógica del mod.
            if (context.resourceNumber >= statPlayer.OneiricHeartyBerries || context.resourceNumber >= statPlayer.WesternAmbrosias) // Ejemplo para Tier 1 y el 2; puedes ajustar para combinar ambos tiers
                return;

            // Llama al método de dibujo correspondiente
            switch (category)
            {
                case LifeOverlayCategory.ClassicHeart:
                case LifeOverlayCategory.FancyHeartFill:
                    DrawClassicFancyOverlay(context, tier);
                    break;
                case LifeOverlayCategory.BarsFill:
                    DrawBarsOverlay(context, tier);
                    break;
                case LifeOverlayCategory.FancyPanel:
                    DrawFancyPanelOverlay(context, tier);
                    break;
                case LifeOverlayCategory.BarsPanel:
                    DrawBarsPanelOverlay(context, tier);
                    break;
            }
        }

        // Determina la categoría del asset basado en sus coincidencias.
        private LifeOverlayCategory GetCategoryForAsset(Asset<Texture2D> asset)
        {
            if (asset == TextureAssets.Heart || asset == TextureAssets.Heart2)
                return LifeOverlayCategory.ClassicHeart;
            if (fancyHeartFillPaths.Any(path => CompareAssets(asset, path)))
                return LifeOverlayCategory.FancyHeartFill;
            if (barsFillPaths.Any(path => CompareAssets(asset, path)))
                return LifeOverlayCategory.BarsFill;
            if (fancyPanelPaths.Any(path => CompareAssets(asset, path)))
                return LifeOverlayCategory.FancyPanel;
            if (barsPanelPaths.Any(path => CompareAssets(asset, path)))
                return LifeOverlayCategory.BarsPanel;
            return LifeOverlayCategory.None;
        }

        // Compara un asset existente con uno solicitado por ruta (con cache)
        private bool CompareAssets(Asset<Texture2D> existingAsset, string compareAssetPath)
        {
            if (!vanillaAssetCache.TryGetValue(compareAssetPath, out Asset<Texture2D> asset))
                asset = vanillaAssetCache[compareAssetPath] = Main.Assets.Request<Texture2D>(compareAssetPath);
            return existingAsset == asset;
        }

        // Dibuja el overlay para los corazones (base/fancy)
        private void DrawClassicFancyOverlay(ResourceOverlayDrawContext context, int tier)
        {
            // Selecciona la textura según el tier.
            if (tier == 2)
                context.texture = heartTextureTier2 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/ClassicLifeOverlay2");
            else
                context.texture = heartTextureTier1 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/ClassicLifeOverlay");
            context.Draw();
        }

        // Dibuja el overlay para las barras de vida
        private void DrawBarsOverlay(ResourceOverlayDrawContext context, int tier)
        {
            if (tier == 2)
                context.texture = barsFillingTextureTier2 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/BarsLifeOverlay_Fill2");
            else
                context.texture = barsFillingTextureTier1 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/BarsLifeOverlay_Fill");
            context.Draw();
        }

        // Dibuja el overlay para los paneles fancy de vida
        private void DrawFancyPanelOverlay(ResourceOverlayDrawContext context, int tier)
        {
            string fancyFolder = "Images/UI/PlayerResourceSets/FancyClassic/";
            Vector2 positionOffset = Vector2.Zero;

            if (context.resourceNumber == context.snapshot.AmountOfLifeHearts - 1)
            {
                // Último panel en la fila
                positionOffset = new Vector2(8, 8);
            }
            else if (CompareAssets(context.texture, fancyFolder + "Heart_Left"))
            {
                positionOffset = new Vector2(4, 4);
            }
            else if (CompareAssets(context.texture, fancyFolder + "Heart_Middle"))
            {
                positionOffset = new Vector2(0, 4);
            }
            else
            {
                positionOffset = new Vector2(0, 4);
            }

            if (tier == 2)
                context.texture = fancyPanelTextureTier2 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/FancyLifeOverlay_Panel2");
            else
                context.texture = fancyPanelTextureTier1 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/FancyLifeOverlay_Panel");
            context.source = context.texture.Frame();
            context.position += positionOffset;
            context.Draw();
        }

        // Dibuja el overlay para los paneles de barras de vida
        private void DrawBarsPanelOverlay(ResourceOverlayDrawContext context, int tier)
        {
            if (tier == 2)
                context.texture = barsPanelTextureTier2 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/BarsLifeOverlay_Panel2");
            else
                context.texture = barsPanelTextureTier1 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/BarsLifeOverlay_Panel");
            context.source = context.texture.Frame();
            context.position.Y += 6;
            context.Draw();
        }
    }
}
