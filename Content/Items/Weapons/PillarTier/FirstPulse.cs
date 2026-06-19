using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.TomeBolts;

namespace UnboundReverie.Content.Items.Weapons.PillarTier
{

    public class FirstPulse : ReverieItem
    {
        public override long ReverieCost => 4050000; // 5.4m per second
        public override void SetDefaults()
        {
            // DefaultToStaff handles setting various Item values that magic staff weapons use.
            // Hover over DefaultToStaff in Visual Studio to read the documentation!
            // Shoot a black bolt, also known as the projectile shot from the onyx blaster.
            Item.DefaultToStaff(ModContent.ProjectileType<FirstPulseProjectile>(), 0.8f, 45, 255);
            Item.width = 34;
            Item.height = 40;
            Item.UseSound = SoundID.Item9;

            // A special method that sets the damage, knockback, and bonus critical strike chance.
            // This weapon has a crit of 240% which is added to the players default crit chance of 4%
            Item.SetWeaponValues(1200, 15, 336);
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.SetShopValues(ItemRarityColor.StrongRed10, 750000);

            Item.ArmorPenetration = 65535;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.LunarBar, 1);
            recipe.AddIngredient(ItemID.FragmentNebula, 1);
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float numberProjectiles = 3; // How many projectiles to shoot.
            float rotation = MathHelper.ToRadians(5);

            position += Vector2.Normalize(velocity) * 2f;
            // velocity *= 0.2f;  Slow the projectile down to 1/5th speed so we can see it. This is only here because this example shares ModItem.SetDefaults code with other examples. If you are making your own weapon just change Item.shootSpeed as normal.

            for (int i = 0; i < numberProjectiles; i++)
            {
                Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (numberProjectiles - 1))); // Watch out for dividing by 0 if there is only 1 projectile.
                Projectile.NewProjectile(source, position, perturbedSpeed, type, damage, knockback, player.whoAmI);
            }

            return false; // return false to stop vanilla from calling Projectile.NewProjectile.
        }
    }
}
