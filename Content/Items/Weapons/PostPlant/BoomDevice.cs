using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Weapons.PostPlant
{
    // Rocket launchers are special because they typically have ammo-specific variant projectiles.
    // ExampleRocketLauncher will inherit the variants specified by the Rocket Launcher weapon
    public class BoomDevice : ReverieItem
    {
        public override long ReverieCost => 128000; //512000 per second
        public override void SetStaticDefaults()
        {
            // This line lets ExampleRocketLauncher act like a normal RocketLauncher in regard to any variant projectiles
            // corresponding to ammo that aren't specifically populated in SpecificLauncherAmmoProjectileMatches below.
            AmmoID.Sets.SpecificLauncherAmmoProjectileFallback[Type] = ItemID.RocketLauncher;

            // SpecificLauncherAmmoProjectileMatches can be used to provide specific projectiles for specific ammo items.
            // This example dictates that when RocketIII ammo is used, this weapon will fire the Meowmere projectile.
            // This is purely to show off this capability, typically SpecificLauncherAmmoProjectileFallback is all
            // that is needed for an "upgrade". A completely custom rocket launcher would instead specify new and
            // unique projectiles for all possible rocket ammo.
            AmmoID.Sets.SpecificLauncherAmmoProjectileMatches.Add(Type, new Dictionary<int, int> {
                { ItemID.RocketIII, ProjectileID.StarWrath },
            });

            // Note that some rocket launchers, like Celebration and Electrosphere Launcher, will always
            // use their own projectiles no matter which rocket is used as ammo.
            // This type of behavior can be implemented in ModifyShootStats
        }

        public override void SetDefaults()
        {
            Item.DefaultToRangedWeapon(ProjectileID.RocketI, AmmoID.Rocket, singleShotTime: 15, shotVelocity: 15f, hasAutoReuse: true);
            Item.width = 24;
            Item.height = 15;
            Item.scale = 2f;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.SetWeaponValues(59, 4f, 120); // Sets the damage, knockback, and bonus critical strike chance of the weapon.
            Item.UseSound = SoundID.Item11;
            Item.value = Item.buyPrice(gold: 25);
            Item.rare = ItemRarityID.Yellow;
            Item.masterOnly = true;
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-8f, 2f); // Moves the position of the weapon in the player's hand.
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float numberProjectiles = 2; // How many projectiles to shoot.
            float rotation = MathHelper.ToRadians(2);

            position += Vector2.Normalize(velocity) * 2f;
            // velocity *= 0.2f;  Slow the projectile down to 1/5th speed so we can see it. This is only here because this example shares ModItem.SetDefaults code with other examples. If you are making your own weapon just change Item.shootSpeed as normal.

            for (int i = 0; i < numberProjectiles; i++)
            {
                Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (numberProjectiles - 1))); // Watch out for dividing by 0 if there is only 1 projectile.
                Projectile.NewProjectile(source, position, perturbedSpeed, type, damage, knockback, player.whoAmI);
            }

            return false; // return false to stop vanilla from calling Projectile.NewProjectile.
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SoulofSight, 1);
            recipe.AddIngredient(ItemID.BeetleHusk, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}

