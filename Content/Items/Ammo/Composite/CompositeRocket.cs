using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Rockets;

namespace UnboundReverie.Content.Items.Ammo.Composite
{
    public class CompositeRocket : ReverieItem
    {
        // Rocket Ammo is a little weird and does not work the same as bullets or arrows.
        // Rockets I through IV have four versions: normal Rocket, Grenade, Proximity Mine, and Snowman Rocket.
        // This example is a clone of Rocket I.

        public override void SetStaticDefaults()
        {
            AmmoID.Sets.IsSpecialist[Type] = true; // This item will benefit from the Shroomite Helmet.

            // This is where we tell the game which projectile to spawn when using this rocket as ammo with certain launchers.
            // This specific rocket ammo is like Rocket I's.
            AmmoID.Sets.SpecificLauncherAmmoProjectileMatches[ItemID.RocketLauncher].Add(Type, ModContent.ProjectileType<CompositeRocketProjectile>());
            AmmoID.Sets.SpecificLauncherAmmoProjectileMatches[ItemID.GrenadeLauncher].Add(Type, ProjectileID.MiniNukeGrenadeI);
            AmmoID.Sets.SpecificLauncherAmmoProjectileMatches[ItemID.ProximityMineLauncher].Add(Type, ProjectileID.MiniNukeMineI);
            AmmoID.Sets.SpecificLauncherAmmoProjectileMatches[ItemID.SnowmanCannon].Add(Type, ProjectileID.MiniNukeSnowmanRocketI);
            // We also need to say which type of Celebration Mk2 rockets to use.
            // The Celebration Mk 2 only has four types of rockets. Change the projectile to match your ammo type.
            // Rocket I like   == ProjectileID.Celeb2Rocket
            // Rocket II like  == ProjectileID.Celeb2RocketExplosive
            // Rocket III like == ProjectileID.Celeb2RocketLarge
            // Rocket IV like  == ProjectileID.Celeb2RocketExplosiveLarge
            AmmoID.Sets.SpecificLauncherAmmoProjectileMatches[ItemID.Celeb2].Add(Type, ProjectileID.Celeb2RocketLarge);
            // The Celebration and Electrosphere Launcher will always use their own projectiles no matter which rocket you use as ammo.
        }

        public static readonly int baseDamage = 225;
        public static readonly int baseCrit = 180; // este está en la clase del proyectil, lo pongo aquí para que se muestre en el tooltip.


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
            Item.width = 42;
            Item.height = 103;
            Item.damage = baseDamage;
            Item.knockBack = 7.5f;
            Item.consumable = false;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.buyPrice(gold: 200);
            Item.rare = ItemRarityID.Purple;
            Item.ammo = AmmoID.Rocket; // The ammo type is Rocket Ammo
                                       // Unlike other ammo, we don't set Item.shoot to the projectile for rocket ammo due to the logic involved.
                                       // AmmoID.Sets.SpecificLauncherAmmoProjectileMatches is used to determine the projectile spawned based on the weapon.

            Item.shootSpeed = 0.33f;
            Item.masterOnly = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(Mod, "ArchetypalRocket");
            recipe.AddIngredient(Mod, "NightmareRocket");
            recipe.AddIngredient(Mod, "OneiricRocket");
            recipe.AddIngredient(Mod, "EasternRocket");
            recipe.AddIngredient(Mod, "AuraMetalRocket");
            recipe.AddIngredient(ItemID.BoneKey, 1);
            recipe.Register();
        }
    }
}
