using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Gels;

namespace UnboundReverie.Content.Items.Ammo.Cardinal
{
    public class EasternGel : ReverieItem
    {
        public static readonly int baseDamage = 10;
        public static readonly int baseCrit = 0;


        public static readonly object[] tooltipValues =
        {
            baseDamage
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
            Item.damage = baseDamage;            // daño base
            Item.knockBack = 1.5f;       // retroceso
            Item.shoot = ModContent.ProjectileType<EasternGelProjectile>();
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.shootSpeed = 6f;       // velocidad de expulsión del proyectil
            Item.value = Item.sellPrice(0, 0, 6, 0);
            Item.rare = ItemRarityID.LightRed;
            Item.masterOnly = true;

            Item.consumable = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe(500)
                .AddIngredient(ItemID.Gel, 100)
                .AddIngredient(ItemID.Bone, 1)
                .AddIngredient(ItemID.HellstoneBar, 1)
                .AddIngredient(ItemID.MeteoriteBar, 1)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
