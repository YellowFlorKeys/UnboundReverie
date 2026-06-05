using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Arrows;

namespace UnboundReverie.Content.Items.Ammo.Archetypal
{
    public class ArchetypalArrow : ReverieItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 2;
        }


        public static readonly int baseDamage = 60;
        public static readonly int baseCrit = 150; // este está en la clase del proyectil, lo pongo aquí para que se muestre en el tooltip.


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
            Item.damage = baseDamage; // The damage for projectiles isn't actually 12, it actually is the damage combined with the projectile and the item together.
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.width = 101;
            Item.height = 112;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true; // This marks the item as consumable, making it automatically be consumed when it's used as ammunition, or something else, if possible.
            Item.knockBack = 2.2f;
            Item.value = 60000;
            Item.rare = ItemRarityID.Red;
            Item.shoot = ModContent.ProjectileType<ArchetypalArrowProjectile>(); // The projectile that weapons fire when using this item as ammunition.
            Item.shootSpeed = 1800f; // The speed of the projectile. This value equivalent to Silver Bullet since ExampleBullet's Projectile.extraUpdates is 1.
            Item.ammo = AmmoID.Arrow; // The ammo class this ammo belongs to.
            Item.masterOnly = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe(4000);
;
            recipe.AddIngredient(Mod, "NightmareArrow", 4000);
            recipe.AddIngredient(ItemID.ShroomiteBar);
            recipe.AddIngredient(ItemID.FragmentVortex);
            recipe.Register();
        }
    }
}
