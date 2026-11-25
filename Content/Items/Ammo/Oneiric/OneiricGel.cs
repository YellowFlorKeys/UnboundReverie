using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Gels;

namespace UnboundReverie.Content.Items.Ammo.Oneiric
{
    public class OneiricGel : ReverieItem
    {
        public static readonly int baseDamage = 15;
        public static readonly int baseCrit = 33; // este está en la clase del proyectil, lo pongo aquí para que se muestre en el tooltip.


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
            Item.SetWeaponValues(baseDamage, 10, 0); // Daño, retroceso y critico
            Item.shoot = ModContent.ProjectileType<OneiricGelProjectile>();
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.shootSpeed = 2f; // velocidad de expulsión del proyectil
            Item.value = Item.sellPrice(0, 0, 20, 0);
            Item.rare = ItemRarityID.Pink;
            Item.masterOnly = true;

            Item.consumable = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe(1000);
            recipe.AddIngredient(Mod, "EasternGel", 1000);
            recipe.AddIngredient(ItemID.SoulofLight, 1);
            recipe.AddIngredient(ItemID.SoulofNight, 1);
            recipe.AddIngredient(ItemID.SoulofFlight, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
