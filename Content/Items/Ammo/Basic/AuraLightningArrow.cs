
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Arrows;

namespace UnboundReverie.Content.Items.Ammo.Basic
{
    public class AuraLightningArrow : ReverieItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 9;
        }

        public override void SetDefaults()
        {
            Item.damage = baseDamage; // The damage for projectiles isn't actually 12, it actually is the damage combined with the projectile and the item together.
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.width = 55;
            Item.height = 25;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true; // This marks the item as consumable, making it automatically be consumed when it's used as ammunition, or something else, if possible.
            Item.knockBack = 2f;
            Item.value = 100;
            Item.rare = ItemRarityID.Green;
            Item.shoot = ModContent.ProjectileType<Projectiles.Arrows.AuraLightningArrowProjectile>(); // The projectile that weapons fire when using this item as ammunition.
            Item.shootSpeed = 102f; // The speed of the projectile. This value equivalent to Silver Bullet since ExampleBullet's Projectile.extraUpdates is 1.
            Item.ammo = AmmoID.Arrow; // The ammo class this ammo belongs to.
            Item.masterOnly = true;
        }



        public static readonly int baseDamage = 4;
        public static readonly int baseCrit = 0;


        public static readonly object[] tooltipValues =
        {
            baseDamage
        };
        /// <summary>
        /// La munición no puede mostrar su crítico ni daño base porque heredan de ReverieItem. 
        /// El tooltip normal se formatea con los valores de la clase base, que son 0. 
        /// Este tooltip mostrará el daño y crítico bases antes de ModifyWeaponDamage y ModifyWeaponCrit
        /// Esto servirá para que el jugador pueda comparar los efectos de acumular tasa crítica al lado de otras municiones
        /// </summary>

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(tooltipValues);

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe(250);
            recipe.AddIngredient(ItemID.StoneBlock, 1);
            recipe.AddIngredient(ItemID.RainCloud, 1);
            recipe.AddIngredient(ItemID.Wood, 1);
            recipe.AddIngredient(ItemID.Gel, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
