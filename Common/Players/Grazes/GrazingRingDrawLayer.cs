using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.GameContent;
using System;

namespace UnboundReverie.Common.Players.Grazes
{
    public class GrazingRingDrawLayer : PlayerDrawLayer
    {
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.BackAcc);

        /*protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;

            if (!player.active || player.whoAmI != Main.myPlayer)
                return;

            var modPlayer = player.GetModPlayer<GrazingPlayer>();

            Texture2D texture = UnboundReverie.GrazeRingTexture;
            Vector2 position = player.Center - Main.screenPosition;
            float scale = (modPlayer.GrazeRadiusFinal * 2) / texture.Width;

            drawInfo.DrawDataCache.Add(new DrawData(
                texture,
                position,
                null,
                Color.MediumPurple * 0.5f,
                0f,
                texture.Size() / 2f,
                scale,
                SpriteEffects.None,
                0
            ));
        } */

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;

            if (!player.active || player.whoAmI != Main.myPlayer)
                return;
        }
    }
}
