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
    public enum ManaOverlayCategory
    {
        None,
        ClassicStar,     // Asset igual a TextureAssets.Star
        FancyManaFill,   // "FancyClassic/Star_Fill" o "FancyClassic/Star_Fill_B"
        BarsFill,         // "HorizontalBars/MP_Fill" o "MP_Fill_Honey"
        FancyPanel,       // "FancyClassic/Star_A", "Star_B", "Star_C", "Star_Single"
        BarsPanel         // "HorizontalBars/MP_Panel_Middle"
    }

    public class VanillaManaOverlay : ModResourceOverlay
    {
        // Cache de assets vanilla
        private readonly Dictionary<string, Asset<Texture2D>> vanillaAssetCache = new();

        // Cache de texturas para cada categoría y tier.
        private Asset<Texture2D> manaTextureTier1, manaTextureTier2;
        private Asset<Texture2D> fancyPanelTextureTier1, fancyPanelTextureTier2;
        private Asset<Texture2D> barsFillingTextureTier1, barsFillingTextureTier2;
        private Asset<Texture2D> barsPanelTextureTier1, barsPanelTextureTier2;

        // Definición de patrones para cada categoría.
        // (Las rutas son relativas a la carpeta de assets de vanilla, cámbialas según necesites)
        private readonly string[] fancyHeartFillPaths = { "Images/UI/PlayerResourceSets/FancyClassic/Star_Fill"/*, "Images/UI/PlayerResourceSets/FancyClassic/Star_Fill_B"*/ };
        private readonly string[] fancyPanelPaths = { "Images/UI/PlayerResourceSets/FancyClassic/Star_A", "Images/UI/PlayerResourceSets/FancyClassic/Star_B", "Images/UI/PlayerResourceSets/FancyClassic/Star_C",/* "Images/UI/PlayerResourceSets/FancyClassic/Star_Right_Fancy",*/ "Images/UI/PlayerResourceSets/FancyClassic/Star_Single" };
        private readonly string[] barsFillPaths = { "Images/UI/PlayerResourceSets/HorizontalBars/MP_Fill", /*"Images/UI/PlayerResourceSets/HorizontalBars/MP_Fill_Honey"*/ };
        private readonly string[] barsPanelPaths = { "Images/UI/PlayerResourceSets/HorizontalBars/MP_Panel_Middle" };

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

            ManaOverlayCategory category = GetCategoryForAsset(asset);
            if (category == ManaOverlayCategory.None)
                return;

            // Se puede limitar la cantidad de recursos dibujados (por ejemplo, en grupos de dos)
            // Aquí se usa AmountOfLifeHearts, pero se puede ajustar según la lógica del mod.
            if (context.resourceNumber >= 2 * statPlayer.OneiricHeartyBerries) // Ejemplo para Tier1; puedes ajustar para combinar ambos tiers
                return;

            // Llama al método de dibujo correspondiente
            switch (category)
            {
                case ManaOverlayCategory.ClassicStar:
                case ManaOverlayCategory.FancyManaFill:
                    DrawClassicFancyOverlay(context, tier);
                    break;
                case ManaOverlayCategory.BarsFill:
                    DrawBarsOverlay(context, tier);
                    break;
                case ManaOverlayCategory.FancyPanel:
                    DrawFancyPanelOverlay(context, tier);
                    break;
                case ManaOverlayCategory.BarsPanel:
                    DrawBarsPanelOverlay(context, tier);
                    break;
            }
        }

        // Determina la categoría del asset basado en sus coincidencias.
        private ManaOverlayCategory GetCategoryForAsset(Asset<Texture2D> asset)
        {
            if (asset == TextureAssets.Mana)
                return ManaOverlayCategory.ClassicStar;
            if (fancyHeartFillPaths.Any(path => CompareAssets(asset, path)))
                return ManaOverlayCategory.FancyManaFill;
            if (barsFillPaths.Any(path => CompareAssets(asset, path)))
                return ManaOverlayCategory.BarsFill;
            if (fancyPanelPaths.Any(path => CompareAssets(asset, path)))
                return ManaOverlayCategory.FancyPanel;
            if (barsPanelPaths.Any(path => CompareAssets(asset, path)))
                return ManaOverlayCategory.BarsPanel;
            return ManaOverlayCategory.None;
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
                context.texture = manaTextureTier2 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/ClassicManaOverlay2");
            else
                context.texture = manaTextureTier1 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/ClassicManaOverlay");
            context.Draw();
        }

        // Dibuja el overlay para las barras de vida
        private void DrawBarsOverlay(ResourceOverlayDrawContext context, int tier)
        {
            if (tier == 2)
                context.texture = barsFillingTextureTier2 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/BarsManaOverlay_Fill2");
            else
                context.texture = barsFillingTextureTier1 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/BarsManaOverlay_Fill");
            context.Draw();
        }

        // Dibuja el overlay para los paneles fancy de vida
        private void DrawFancyPanelOverlay(ResourceOverlayDrawContext context, int tier)
        {
            string fancyFolder = "Images/UI/PlayerResourceSets/FancyClassic/";
            Vector2 positionOffset = Vector2.Zero;

            if (context.resourceNumber == context.snapshot.AmountOfManaStars - 1)
            {
                // Último panel en la fila
                positionOffset = new Vector2(4, 4);
            }
            else if (CompareAssets(context.texture, fancyFolder + "Star_A"))
            {
                positionOffset = new Vector2(4, 0);
            }
            else if (CompareAssets(context.texture, fancyFolder + "Star_B"))
            {
                positionOffset = new Vector2(4, 4);
            }
            else
            {
                positionOffset = new Vector2(4, 0);
            }

            if (tier == 2)
                context.texture = fancyPanelTextureTier2 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/FancyManaOverlay_Panel2");
            else
                context.texture = fancyPanelTextureTier1 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/FancyManaOverlay_Panel");
            context.source = context.texture.Frame();
            context.position += positionOffset;
            context.Draw();
        }

        // Dibuja el overlay para los paneles de barras de vida
        private void DrawBarsPanelOverlay(ResourceOverlayDrawContext context, int tier)
        {
            if (tier == 2)
                context.texture = barsPanelTextureTier2 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/BarsManaOverlay_Panel2");
            else
                context.texture = barsPanelTextureTier1 ??= ModContent.Request<Texture2D>("UnboundReverie/Common/UI/ResourceOverlay/BarsManaOverlay_Panel");
            context.source = context.texture.Frame();
            context.position.Y += 6;
            context.Draw();
        }
    }
}
