using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Buffs.FromHealingPotions
{
    /// <summary>
    /// Buff que incrementa la defensa y la regeneración de vida del jugador al tomar una poción.
    /// </summary>
    public class ArchRegenBuff : ModBuff
    {
        /// <summary>
        /// Aumento en defensa
        /// </summary>
        public const int ArchDefenseBonus = 100;
        /// <summary>
        /// Aumento del efecto de la defensa. Multiplicar por 3 aumenta el daño que la defensa bloquea en 200%
        /// </summary>
        public const float ArchDefenseEffectBonus = 3f;

        /// <summary>
        /// Aumento en regeneración de vida. 
        /// Se mide en unidades de 1/2 HP por segundo (30 equivale a 15 HP por segundo).
        /// </summary>
        public const int ArchLifeRegenBonus = 100;
        public const int ArchRegenCountBonus = 900;
        public const int ArchRegenTimeBonus = 900;

        /// <summary>
        /// Permite mostrar la descripción formateada con los bonus aplicados.
        /// </summary>
        public override LocalizedText Description => base.Description.WithFormatArgs(ArchDefenseBonus, ArchLifeRegenBonus, ArchDefenseEffectBonus);

        public override void SetStaticDefaults()
        {
            // Al ser un buff beneficioso, no se marca como debuff.
            // Puedes añadir otras propiedades estáticas del buff aquí si es necesario.
            Main.persistentBuff[Type] = true; //Buff persiste tras la muerte
        }

        /// <summary>
        /// Se ejecuta en cada actualización del buff en el jugador.
        /// </summary>
        public override void Update(Player player, ref int buffIndex)
        {
            // Otorga al jugador un incremento en defensa mientras el buff esté activo.
            player.statDefense += ArchDefenseBonus;
            player.DefenseEffectiveness *= ArchDefenseEffectBonus / 100f;

            // Establece la bandera en el ModPlayer para que se aplique el efecto de regeneración.
            player.GetModPlayer<ArchRegenBuffPlayer>().hasArchRegenBuff = true;
        }
    }

    /// <summary>
    /// Clase ModPlayer que aplica el efecto de regeneración de vida del ModBuff.
    /// </summary>
    public class ArchRegenBuffPlayer : ModPlayer
    {
        /// <summary>
        /// Bandera que indica si el jugador tiene activo el ModBuff.
        /// </summary>
        public bool hasArchRegenBuff;

        /// <summary>
        /// Se llama al inicio de cada ciclo de actualización para reiniciar efectos temporales.
        /// </summary>
        public override void ResetEffects()
        {
            hasArchRegenBuff = false;
        }

        /// <summary>
        /// Incrementa la regeneración de vida del jugador cuando el buff está activo.
        /// Nota: Player.lifeRegen se mide en unidades de 1/2 HP por segundo.
        /// Agregar 30 equivale a aumentar en 15 HP/segundo
        /// </summary>
        public override void UpdateLifeRegen()
        {
            if ((Player.lifeRegen <= 0 || Player.lifeRegenCount <= 0 || Player.lifeRegenTime <= 0) && hasArchRegenBuff)
            {
                Player.lifeRegen = ArchRegenBuff.ArchLifeRegenBonus; // Reemplaza la regeneración si está siendo afectada por daño periódico
                Player.lifeRegenCount = ArchRegenBuff.ArchRegenCountBonus;
                Player.lifeRegenTime = ArchRegenBuff.ArchRegenTimeBonus;

                Player.lifeRegen += ArchRegenBuff.ArchLifeRegenBonus;
                Player.lifeRegenCount += ArchRegenBuff.ArchRegenCountBonus;
                Player.lifeRegenTime += ArchRegenBuff.ArchRegenTimeBonus;
            }

            if (hasArchRegenBuff)
            {
                Player.lifeRegen += ArchRegenBuff.ArchLifeRegenBonus;
                Player.lifeRegenCount += ArchRegenBuff.ArchRegenCountBonus;
                Player.lifeRegenTime += ArchRegenBuff.ArchRegenTimeBonus;
            }
        }
    }
}
