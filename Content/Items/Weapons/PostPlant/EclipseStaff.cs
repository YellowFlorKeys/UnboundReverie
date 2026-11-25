using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Common.Utilities;
using UnboundReverie.Content.Projectiles.CurtainRounds;

namespace UnboundReverie.Content.Items.Weapons.PostPlant
{
    /// <summary>
    /// Bullet Heaven-like line of staves
    /// </summary>
    public class EclipseStaff : ReverieItem
    {
        public override long ReverieCost => 320000; //480000 per s

        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true; // This makes the useStyle animate as a staff instead of as a gun.
        }

        public override void SetDefaults()
        {
            // Regular item properties
            Item.width = 31;
            Item.height = 31;

            Item.shoot = ModContent.ProjectileType<EclipseBolt>(); // This is the projectile
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;

            Item.autoReuse = true;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.scale = 1f;

            // Customize the UseSound.
            Item.UseSound = SoundID.Item20;

            // Set damage and knockBack, crit, and other weapon properties
            Item.SetWeaponValues(31, 4, 288);
            Item.shootSpeed = 1;
            Item.useAnimation = 40;
            Item.useTime = 40;
            Item.mana = 145;

            // Set rarity and value
            Item.SetShopValues(ItemRarityColor.Yellow8, 250000);
            Item.masterOnly = true;
        }

        // Even Arc style: Multiple Projectile, Even Spread
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            const int outerCount = 15;
            const int innerCount = 15;

            Vector2 center = Vector2.Lerp(
                player.Center,
                Main.MouseWorld,
                0.5f
            );

            // Fase global del Eclipse.
            float phase =
                player.miscCounter * 0.015f;

            // Cada 60 frames cambia el sentido de la fase.
            float phaseDirection =
                (player.miscCounter % 120) < 60
                    ? 1f
                    : -1f;

            phase *= phaseDirection;

            // OUTER ECLIPSE RING

            for (int i = 0; i < outerCount; i++)
            {
                Vector2 radial =
                    PatternUtils.RadialDirection(
                        i,
                        outerCount,
                        phase
                    );

                float radialSpeed = 5.5f;
                float tangentialSpeed = 4f;

                Vector2 projectileVelocity =
                    PatternUtils.OrbitVelocity(
                        radial,
                        radialSpeed,
                        tangentialSpeed
                    );

                Projectile.NewProjectile(
                    source,
                    center,
                    projectileVelocity,
                    ModContent.ProjectileType<EclipseBolt>(),
                    damage,
                    knockback,
                    player.whoAmI,
                    0f,   // ai[0] = gravedad
                    0f,   // ai[1] = timer
                    1f    // ai[2] = curvatura CW
                );
            }

            // INNER SHADOW RING

            float innerPhase =
                phase + MathHelper.Pi / outerCount;

            for (int i = 0; i < innerCount; i++)
            {
                Vector2 radial =
                    PatternUtils.RadialDirection(
                        i,
                        innerCount,
                        innerPhase
                    );

                float radialSpeed = 3.9f;
                float tangentialSpeed = -3.3f;

                Vector2 projectileVelocity =
                    PatternUtils.OrbitVelocity(
                        radial,
                        radialSpeed,
                        tangentialSpeed
                    );

                Projectile.NewProjectile(
                    source,
                    center,
                    projectileVelocity,
                    ModContent.ProjectileType<EclipseBolt>(),
                    damage,
                    knockback,
                    player.whoAmI,
                    0f,
                    0f,
                    -1f
                );
            }

            return false;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.BeetleHusk, 1);
            recipe.AddIngredient(ItemID.SpectreBar, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}