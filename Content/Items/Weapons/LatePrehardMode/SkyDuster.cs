using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.CurtainRounds;

namespace UnboundReverie.Content.Items.Weapons.LatePrehardMode
{
    /// <summary>
    /// Bullet Heaven-like line of staves
    /// </summary>
    public class SkyDuster : ReverieItem
    {
        public override long ReverieCost => 18100; //27150 per s
        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true; // This makes the useStyle animate as a staff instead of as a gun.
        }

        public override void SetDefaults()
        {
            // Regular item properties
            Item.width = 31;
            Item.height = 31;

            Item.shoot = ModContent.ProjectileType<EasternFlare>(); // This is the projectile
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;

            Item.autoReuse = true;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.scale = 1f;

            // Customize the UseSound.
            Item.UseSound = SoundID.Item20;

            // Set damage and knockBack, crit, and other weapon properties
            Item.SetWeaponValues(12, 4, 97);
            Item.shootSpeed = 2;
            Item.useAnimation = 40;
            Item.useTime = 40;
            Item.mana = 60;

            // Set rarity and value
            Item.SetShopValues(ItemRarityColor.LightRed4, 20000);
            Item.masterOnly = true;
        }

        // Even Arc style: Multiple Projectile, Even Spread. Spiraling around the player, with a slight offset towards the mouse position
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float numberProjectiles = 12 + Main.rand.Next(3) * 2; // 12 to 18 shots
            float rotation = MathHelper.ToRadians(180);
            

            position += Vector2.Normalize(velocity) * 2f;

            for (int i = 0; i < numberProjectiles/2; i++)
            {
                Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (numberProjectiles/2 - 1f))); // Watch out for dividing by 0 if there is only 1 projectile.
                Projectile.NewProjectile(source, position, perturbedSpeed, type, damage, knockback, player.whoAmI);
            }

            for (int i = 0; i < numberProjectiles/2; i++)
            {
                Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation*0.5f, rotation*1.5f, i / (numberProjectiles/2 - 1f))); // Watch out for dividing by 0 if there is only 1 projectile.
                Projectile.NewProjectile(source, position, perturbedSpeed*0.75f, type, damage, knockback, player.whoAmI);
            }
           return false; // return false to stop vanilla from calling Projectile.NewProjectile.
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Obsidian, 1);
            recipe.AddIngredient(ItemID.Bone, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}