using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Item;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Weapons.PillarTier
{
    // Rocket launchers are special because they typically have ammo-specific variant projectiles.
    // ExampleRocketLauncher will inherit the variants specified by the Rocket Launcher weapon
    public class BigBurst : ReverieItem
    {
        public override long ReverieCost => 360000;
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
            Item.DefaultToRangedWeapon(ProjectileID.RocketI, AmmoID.Rocket, singleShotTime: 20, shotVelocity: 24f, hasAutoReuse: true);
            Item.width = 24;
            Item.height = 15;
            Item.scale = 2f;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.damage = 576;
            Item.crit = 55;
            Item.knockBack = 4f;
            Item.UseSound = SoundID.Item11;
            Item.SetShopValues(ItemRarityColor.StrongRed10, 750000);
            Item.masterOnly = true;
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-8f, 2f); // Moves the position of the weapon in the player's hand.
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.LunarBar, 1);
            recipe.AddIngredient(ItemID.FragmentVortex, 1);
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }
}

