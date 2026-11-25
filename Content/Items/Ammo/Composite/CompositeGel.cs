using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Gels;

namespace UnboundReverie.Content.Items.Ammo.Composite
{
    public class CompositeGel : ReverieItem
    {

        public static readonly int baseDamage = 200;
        public static readonly int baseCrit = 167; // este está en la clase del proyectil, lo pongo aquí para que se muestre en el tooltip.


        public static readonly object[] tooltipValues =
        {
            baseDamage, baseCrit
        };

        /// <summary>
        /// La munición no puede mostrar su crítico ni daño base porque heredan de ReverieItem. 
        /// El tooltip se formatea con los valores de la clase de daño Default, que son 0. 
        /// El tooltip mostrará el daño y crítico base antes de ModifyWeaponDamage y ModifyWeaponCrit
        /// </summary>
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(tooltipValues);
        public override void SetDefaults()
        {
            // Clonamos Gel base para heredar comportamiento (stack, consumible, etc.)
            Item.CloneDefaults(ItemID.Gel);

            // Esto hace que tu item cuente como 'gel' a efectos de ammo
            Item.ammo = AmmoID.Gel;

            // Personaliza estadísticas
            Item.SetWeaponValues(baseDamage, 10, 0); // Daño, retroceso y critico
            Item.shoot = ModContent.ProjectileType<CompositeGelProjectile>();
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.shootSpeed = 1f;       // velocidad del proyectil
            Item.value = Item.sellPrice(2, 0, 0, 0);
            Item.rare = ItemRarityID.Purple;
            Item.masterOnly = true;

            Item.consumable = false;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(Mod, "ArchGel");
            recipe.AddIngredient(Mod, "NightmareGel");
            recipe.AddIngredient(Mod, "OneiricGel");
            recipe.AddIngredient(Mod, "EasternGel");
            recipe.AddIngredient(ItemID.BoneKey, 1);
            recipe.Register();
        }
    }
}
