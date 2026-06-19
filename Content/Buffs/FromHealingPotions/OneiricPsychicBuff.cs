using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Buffs.FromHealingPotions
{
    /// <summary>
    /// Buff que incrementa la defensa y la regeneración de vida del jugador al tomar una poción.
    /// </summary>
    public class OneiricPsychicBuff : ModBuff
    {
        /// <summary>
        /// Aumento en defensa y aumento del efecto de la defensa. Multiplicar por 1.5 aumenta el daño que la defensa bloquea en 50%
        /// </summary>
        public const int OneiricDefenseBonus = 30;
        public const float OneiricDefenseEffectBonus = 2f;

        /// <summary>
        /// Aumento en regeneración de vida. 
        /// Se mide en unidades de 1/2 HP por segundo (30 equivale a 15 HP por segundo).
        /// </summary>
        public const int OneiricLifeRegenBonus = 30;
        public const int OneiricLifeRegenCountBonus = 300;
        public const int OneiricLifeRegenTimeBonus = 300;

        /// <summary>
        /// Permite mostrar la descripción formateada con los bonus aplicados.
        /// </summary>
        public override LocalizedText Description => base.Description.WithFormatArgs(OneiricDefenseBonus, OneiricLifeRegenBonus, OneiricDefenseEffectBonus);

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
            player.statDefense += OneiricDefenseBonus;
            player.DefenseEffectiveness *= OneiricDefenseEffectBonus;

            // Establece la bandera en el ModPlayer para que se aplique el efecto de regeneración.
            player.GetModPlayer<OneiricPsychicBuffPlayer>().hasOneiricPotionBuff = true;
        }
    }

    /// <summary>
    /// Clase ModPlayer que aplica el efecto de regeneración de vida del ModBuff.
    /// </summary>
    public class OneiricPsychicBuffPlayer : ModPlayer
    {
        /// <summary>
        /// Bandera que indica si el jugador tiene activo el ModBuff.
        /// </summary>
        public bool hasOneiricPotionBuff;

        /// <summary>
        /// Se llama al inicio de cada ciclo de actualización para reiniciar efectos temporales.
        /// </summary>
        public override void ResetEffects()
        {
            hasOneiricPotionBuff = false;
        }

        /// <summary>
        /// Incrementa la regeneración de vida del jugador cuando el buff está activo.
        /// Nota: Player.lifeRegen se mide en unidades de 1/2 HP por segundo.
        /// Agregar 30 equivale a aumentar en 15 HP/segundo
        /// </summary>
        public override void UpdateLifeRegen()
        {
            if ((Player.lifeRegen <= 0 || Player.lifeRegenCount <= 0 || Player.lifeRegenTime <= 0) && hasOneiricPotionBuff)
            {
                Player.lifeRegen = OneiricPsychicBuff.OneiricLifeRegenBonus; // Reemplaza la regeneración si está siendo afectada por daño periódico
                Player.lifeRegenCount = OneiricPsychicBuff.OneiricLifeRegenCountBonus;
                Player.lifeRegenTime = OneiricPsychicBuff.OneiricLifeRegenTimeBonus;

                Player.lifeRegen += OneiricPsychicBuff.OneiricLifeRegenBonus;
                Player.lifeRegenCount += OneiricPsychicBuff.OneiricLifeRegenCountBonus;
                Player.lifeRegenTime += OneiricPsychicBuff.OneiricLifeRegenTimeBonus;
            }

            if (hasOneiricPotionBuff)
            {
                Player.lifeRegen += OneiricPsychicBuff.OneiricLifeRegenBonus;
                Player.lifeRegenCount += OneiricPsychicBuff.OneiricLifeRegenCountBonus;
                Player.lifeRegenTime += OneiricPsychicBuff.OneiricLifeRegenTimeBonus;
            }
        }
    }
}
