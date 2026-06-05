using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Common.Items
{

    /// <summary>
    /// Clase extendida de ModItem para objetos que consuman Reverie (Ensueño). Incluye la  lógica del <br/>gasto, del uso, el tooltip
    /// y una funcionalidad extra para evitar desbordar el daño causado por el tipo de daño Reverie
    /// </summary>
    /// <remarks>Hereda de esta clase para añadir la propiedad de ReverieCost que controla el costo por uso</remarks>
    public abstract class ReverieItem : ModItem
    {
        // Define el costo como una propiedad virtual que puede ser sobrescrita.
        /// <summary>
        /// Costo en Reverie (Ensueño) para usar el objeto.
        /// </summary>
        public virtual long ReverieCost { get; } = 0;


        // LocalizedText para el tooltip
        public static LocalizedText UsesXReverieText { get; private set; }
        

        public override void SetStaticDefaults()
        {
            // Inicializa el texto localizado para el tooltip
            string key = $"Mods.{Mod.Name}.Items.{Item.ModItem.Name}.UsesXReverie";
            UsesXReverieText = Language.GetText(key);
            base.SetStaticDefaults();
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            // Añade el tooltip usando la traducción localizada
            tooltips.Add(new TooltipLine(Mod, "ReverieCost", UsesXReverieText.Format(ReverieCost)));
        }
        //Reduce el recurso y evita el uso del objeto cuando falta
        public override bool CanUseItem(Player player)
        {
            var ReveriePlayer = player.GetModPlayer<ReveriePlayer>();
            return ReveriePlayer.Reverie >= ReverieCost;
        }

        public override bool? UseItem(Player player)
        {
            var ReveriePlayer = player.GetModPlayer<ReveriePlayer>();
            ReveriePlayer.Reverie -= ReverieCost;
            return true;
        }
        // Convierte excedente de crítico en más daño | v 1.0 (descontinuado aquí, ver ReverieCritGlobalNPC para la implementación actual), ahora solo se actualiza el crítico mostrado en el arma
        

        /*public override void ModifyWeaponCrit(Player player, ref float crit)
        {
            // Guarda el total de crítico que tiene el item
            float totalCrit = Item.crit;
            // El nuevo valor de crítico es el residuo de la división.
            crit = totalCrit % 100;
        }*/
        
        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {

            int maxDamage = Int32.MaxValue-1;

            int finalReverieDamage = (int)player.GetTotalDamage(ModContent.GetInstance<ReverieDamageClass>()).ApplyTo(damage.Base);
            // Limita el multiplicador para que el daño no exceda el máximo permitido


            if (finalReverieDamage > maxDamage)
            {
                damage = new StatModifier(damage.Additive, damage.Multiplicative, (maxDamage / Math.Max(1, damage.ApplyTo(1))));
            }
        }
    }
}
