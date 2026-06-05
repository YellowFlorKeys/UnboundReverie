using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Gels;

namespace UnboundReverie.Content.Items.Ammo.Archetypal
{
    public class ArchGel : ReverieItem
    {


        public static readonly int baseDamage = 150;
        public static readonly int baseCrit = 133; // este está en la clase del proyectil, lo pongo aquí para que se muestre en el tooltip.


        public static readonly object[] tooltipValues =
        {
            baseDamage, baseCrit
        };

        /// <summary>
        /// La munición no puede mostrar su crítico ni daño base porque heredan de ReverieItem. 
        /// El tooltip se formatea con los valores de la clase base, que son 0. 
        /// El tooltip mostrará el daño y crítico bases antes de ModifyWeaponDamage y ModifyWeaponCrit
        /// </summary>
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(tooltipValues);
        public override void SetDefaults()
        {
            // Clonamos Gel base para heredar comportamiento (stack, consumible, etc.)
            Item.CloneDefaults(ItemID.Gel);

            // Esto hace que tu item cuente como 'gel' a efectos de ammo
            Item.ammo = AmmoID.Gel;

            // Personaliza estadísticas
            Item.SetWeaponValues(baseDamage, 20, 0); // Daño, retroceso y critico
            Item.shoot = ModContent.ProjectileType<ArchGelProjectile>();
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.shootSpeed = 2.4f;       // velocidad de expulsión del proyectil
            Item.value = Item.sellPrice(0, 9, 0, 0);
            Item.rare = ItemRarityID.Red;
            Item.masterOnly = true;

            Item.consumable = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe(4000);
            recipe.AddIngredient(Mod, "NightmareGel", 4000);
            recipe.AddIngredient(ItemID.LunarBar, 1);
            recipe.AddIngredient(ItemID.FragmentVortex, 1);
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }
}
