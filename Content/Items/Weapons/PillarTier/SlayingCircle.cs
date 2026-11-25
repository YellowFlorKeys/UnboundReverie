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

namespace UnboundReverie.Content.Items.Weapons.PillarTier
{
    /// <summary>
    /// Bullet Heaven-like line of staves
    /// </summary>
    public class SlayingCircle : ReverieItem
    {
        public override long ReverieCost => 3640000; //5.46m per s
        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true; // This makes the useStyle animate as a staff instead of as a gun.
        }

        public override void SetDefaults()
        {
            // Regular item properties
            Item.width = 31;
            Item.height = 31;

            Item.shoot = ModContent.ProjectileType<SlaySlug>(); // This is the projectile
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;

            Item.autoReuse = true;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.scale = 1f;

            // Customize the UseSound.
            Item.UseSound = SoundID.Item20;

            // Set damage and knockBack, crit, and other weapon properties
            Item.SetWeaponValues(53, 4, 420);
            Item.shootSpeed = 14;
            Item.useAnimation = 40;
            Item.useTime = 40;
            Item.mana = 400;

            // Set rarity and value
            Item.SetShopValues(ItemRarityColor.StrongRed10, 750000);
            Item.masterOnly = true;
        }

        // Even Arc style: Multiple Projectile, Even Spread
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int outerCount = 8 + Main.rand.Next(4);
            int innerCount = 8 + Main.rand.Next(4);

            Vector2 center = Main.MouseWorld;
            float radialSpeed;
            float tangentialSpeed;

            // Fase global
            float phase =
                player.miscCounter * 0.015f;

            // Cada 150 frames cambia el sentido de la fase.
            float phaseDirection =
                (player.miscCounter % 300) < 150
                    ? 1f
                    : -1f;

            phase *= phaseDirection;

            // OUTER RING

            for (int i = 0; i < outerCount; i++)
            {
                Vector2 radial =
                    PatternUtils.RadialDirection(
                        i,
                        outerCount,
                        phase
                    );

                float angle =
                    radial.ToRotation();

                Projectile.NewProjectile(
                    source,
                    center,
                    radial * 4f,
                    ModContent.ProjectileType<SlaySlug>(),
                    damage,
                    knockback,
                    player.whoAmI,
                    angle,
                    0f,
                    1f
                );
            }

            // INNER RING

            float innerPhase =
                phase + MathHelper.Pi / innerCount;

            for (int i = 0; i < innerCount; i++)
            {
                Vector2 radial =
                    PatternUtils.RadialDirection(
                        i,
                        innerCount,
                        phase
                    );

                float angle =
                    radial.ToRotation();

                Projectile.NewProjectile(
                    source,
                    center,
                    radial * 4f,
                    ModContent.ProjectileType<SlaySlug>(),
                    damage,
                    knockback,
                    player.whoAmI,
                    angle,
                    0f,
                    -1f
                );
            }

            return false;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.LunarBar, 1);
            recipe.AddIngredient(ItemID.FragmentNebula, 1);
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }
}