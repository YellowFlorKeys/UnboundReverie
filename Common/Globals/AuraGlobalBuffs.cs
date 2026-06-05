using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace UnboundReverie.Common.Globals
{
    /// <summary>
    /// Clase global de buffs que demuestra cómo modificar el comportamiento de varios buffs.
    /// </summary>
    public class AuraGlobalBuff : GlobalBuff
    {
        /*public static LocalizedText RemainingTimeText { get; private set; }

        // Variables para cachear la modificación del nombre de buff
        private static string randomBuffTextCache;
        private static int randomBuffTypeCache;

        public override void SetStaticDefaults()
        {
            // Obtiene la localización para el texto del tiempo restante
            RemainingTimeText = Mod.GetLocalization($"{nameof(AuraGlobalBuff)}.RemainingTime");
        }

        public override void Update(int type, Player player, ref int buffIndex)
        {
            // Limita la duración del debuff "Chilled" a 1 segundo si el jugador tiene 1 o más buffs/debuffs
            if (type == BuffID.Chilled && buffIndex >= 1)
            {
                const int maxDuration = 30; // 0.5 segundo en ticks (60 ticks = 1 seg)
                if (player.buffTime[buffIndex] > maxDuration)
                {
                    player.buffTime[buffIndex] = maxDuration;
                }
            }
        }*/

        /*public override bool PreDraw(SpriteBatch spriteBatch, int type, int buffIndex, ref BuffDrawParams drawParams)
        {
            // Personaliza el aspecto del buff "Campfire"
            if (type == BuffID.Campfire)
            {
                drawParams.DrawColor = Main.DiscoColor * Main.buffAlpha[buffIndex];
                Vector2 shakeOffset = new Vector2(Main.rand.Next(-2, 3), Main.rand.Next(-2, 3));
                drawParams.Position += shakeOffset;
                drawParams.TextPosition += shakeOffset;
            }

            // Anima el texto de buffs específicos cuando no se muestra en la página de accesorios (hook/mount/pet)
            if (Main.EquipPage != 2 && IsAnimatedBuff(type))
            {
                const int animationInterval = 60;
                float animationPhase = ((int)Main.GameUpdateCount + 4 * buffIndex) % animationInterval / (float)animationInterval;
                int verticalOffset = (int)(6 * animationPhase);
                drawParams.TextPosition.Y += verticalOffset;
            }

            // Se devuelve true para que el juego continúe dibujando el icono del buff
            return true;
        }*/

        /*public override void ModifyBuffText(int type, ref string buffName, ref string tip, ref int rare)
        {
            Player localPlayer = Main.LocalPlayer;
            int buffIndex = localPlayer.FindBuffIndex(type);
            if (buffIndex < 0 || buffIndex >= localPlayer.buffTime.Length)
                return;

            // Agrega al tooltip el tiempo restante del buff, si es aplicable.
            if (Main.TryGetBuffTime(buffIndex, out int buffTimeValue) && buffTimeValue > 2)
            {
                System.TimeSpan duration = new System.TimeSpan(0, 0, buffTimeValue / 60);
                string formattedDuration = Lang.LocalizedDuration(duration, abbreviated: false, showAllAvailableUnits: true);
                tip += "\n" + RemainingTimeText.Format(formattedDuration);
            }

            // Si el jugador tiene el buff "SugarRush", se modifica el nombre del buff de forma aleatoria.
            if (localPlayer.HasBuff(BuffID.SugarRush) && buffName.Length > 2)
            {
                buffName = GetScrambledBuffName(type, buffName);
            }
        }*/

        /*public override bool RightClick(int type, int buffIndex)
        {
            // Impide que el jugador quite el buff "BeetleMight3" si está parado (velocidad cero)
            if (type == BuffID.BeetleMight3 && Main.LocalPlayer.velocity == Vector2.Zero)
            {
                Main.NewText("Cannot cancel this buff while stationary!");
                return false;
            }
            return base.RightClick(type, buffIndex);
        }*/

        /// <summary>
        /// Determina si un buff debe tener el texto animado.
        /// </summary>
        /*private static bool IsAnimatedBuff(int type)
        {
            return type == BuffID.Regeneration || type == BuffID.Ironskin || type == BuffID.Swiftness;
        }

        /// <summary>
        /// Devuelve una versión "aleatorizada" del nombre del buff, para efectos visuales bajo SugarRush.
        /// </summary>
        private static string GetScrambledBuffName(int type, string originalName)
        {
            // Actualiza el caché cada 10 ticks o si el tipo de buff ha cambiado.
            if (Main.GameUpdateCount % 10 == 0 || randomBuffTypeCache != type)
            {
                if (randomBuffTypeCache != type)
                {
                    randomBuffTextCache = originalName;
                    randomBuffTypeCache = type;
                }

                char[] characters = randomBuffTextCache.ToCharArray();
                int length = characters.Length;
                int swaps = Main.rand.Next(1, length / 2 + 1);
                for (int i = 0; i < swaps; i++)
                {
                    int indexA = Main.rand.Next(0, length - 1);
                    int indexB = Main.rand.Next(indexA + 1, length);
                    Utils.Swap(ref characters[indexA], ref characters[indexB]);
                }
                randomBuffTextCache = new string(characters);
            }
            return randomBuffTextCache;
        }*/
    }
}
