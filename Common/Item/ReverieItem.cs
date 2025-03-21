using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Common.Item
{
    public abstract class ReverieItem : ModItem
    {
        // Define el costo como una propiedad virtual que puede ser sobrescrita.
        public virtual long ReverieCost { get; } = 0;


        // LocalizedText para el tooltip
        public static LocalizedText UsesXReverieText { get; private set; }
        
        public float critTier;

        public float critTierMultiplier;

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
        // Convierte excedente de crítico en más daño

        public override void ModifyWeaponCrit(Player player, ref float crit)
        {
            // Guarda el total de crítico que tiene el item
            float totalCrit = Item.crit;
            // Calcula cuántos "bloques" completos de 100 tiene.
            critTier = totalCrit/100;
            // El multiplicador de daño es 1 (base) más 2 por cada bloque de 100.
            critTierMultiplier = 1 + critTier * 2;
            // El nuevo valor de crítico es el residuo de la división.
            crit = totalCrit % 100;
        }
        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            damage *= critTierMultiplier;
        }
    }
}
