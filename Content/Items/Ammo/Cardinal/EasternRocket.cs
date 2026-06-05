using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles;
using UnboundReverie.Content.Projectiles.Rockets;

namespace UnboundReverie.Content.Items.Ammo.Cardinal
{
    public class EasternRocket : ReverieItem
    {
        // Rocket Ammo is a little weird and does not work the same as bullets or arrows.
        // Rockets I through IV have four versions: normal Rocket, Grenade, Proximity Mine, and Snowman Rocket.
        // This example is a clone of Rocket I.

        public override void SetStaticDefaults()
        {
            AmmoID.Sets.IsSpecialist[Type] = true; // This item will benefit from the Shroomite Helmet.

            // This is where we tell the game which projectile to spawn when using this rocket as ammo with certain launchers.
            // This specific rocket ammo is like Rocket I's.
            AmmoID.Sets.SpecificLauncherAmmoProjectileMatches[ItemID.RocketLauncher].Add(Type, ModContent.ProjectileType<EasternRocketProjectile>());
            AmmoID.Sets.SpecificLauncherAmmoProjectileMatches[ItemID.GrenadeLauncher].Add(Type, ProjectileID.Grenade);
            AmmoID.Sets.SpecificLauncherAmmoProjectileMatches[ItemID.ProximityMineLauncher].Add(Type, ProjectileID.ProximityMineI);
            AmmoID.Sets.SpecificLauncherAmmoProjectileMatches[ItemID.SnowmanCannon].Add(Type, ProjectileID.RocketSnowmanI);
            // We also need to say which type of Celebration Mk2 rockets to use.
            // The Celebration Mk 2 only has four types of rockets. Change the projectile to match your ammo type.
            // Rocket I like   == ProjectileID.Celeb2Rocket
            // Rocket II like  == ProjectileID.Celeb2RocketExplosive
            // Rocket III like == ProjectileID.Celeb2RocketLarge
            // Rocket IV like  == ProjectileID.Celeb2RocketExplosiveLarge
            AmmoID.Sets.SpecificLauncherAmmoProjectileMatches[ItemID.Celeb2].Add(Type, ProjectileID.Celeb2Rocket);
            // The Celebration and Electrosphere Launcher will always use their own projectiles no matter which rocket you use as ammo.
        }
        public static readonly int baseDamage = 19;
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
            Item.width = 30;
            Item.height = 90;
            Item.damage = baseDamage;
            Item.knockBack = 4.5f;
            Item.consumable = true;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.buyPrice(silver: 6);
            Item.rare = ItemRarityID.LightRed;
            Item.ammo = AmmoID.Rocket; // The ammo type is Rocket Ammo
                                       // Unlike other ammo, we don't set Item.shoot to the projectile for rocket ammo due to the logic involved.
                                       // AmmoID.Sets.SpecificLauncherAmmoProjectileMatches is used to determine the projectile spawned based on the weapon.

            Item.shootSpeed = 7;
            Item.masterOnly = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe(500);
            recipe.AddIngredient(Mod, "AuraMetalRocket", 500);
            recipe.AddIngredient(ItemID.Bone, 1);
            recipe.AddIngredient(ItemID.HellstoneBar, 1);
            recipe.AddIngredient(ItemID.MeteoriteBar, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
