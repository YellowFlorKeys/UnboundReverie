using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.MagicBolts;

namespace UnboundReverie.Content.Items.Weapons.Composite
{
    // ExampleStaff is a typical staff. Staffs and other shooting weapons are very similar, this example serves mainly to show what makes staffs unique from other items.
    // Staff sprites, by convention, are angled to point up and to the right. "Item.staff[Type] = true;" is essential for correctly drawing staffs.
    // Staffs use mana and shoot a specific projectile instead of using ammo. Item.DefaultToStaff takes care of that.
    public class LucidClarity : ReverieItem
    {
        public override long ReverieCost => 1500000; // 7.5m per second
        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true; // This makes the useStyle animate as a staff instead of as a gun.
        }

        public override void SetDefaults()
        {
            // DefaultToStaff handles setting various Item values that magic staff weapons use.
            // Hover over DefaultToStaff in Visual Studio to read the documentation!
            Item.DefaultToStaff(ModContent.ProjectileType<LucidSprite>(), 6f, 12, 510); // Tier 7 projectile, base projectile velocity of 6, 12 ticks per use, and 510 mana cost
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.scale = 1.6f;
            Item.width = 40;
            Item.height = 40;

            // Customize the UseSound. DefaultToStaff sets UseSound to SoundID.Item43, but we want SoundID.Item20
            Item.UseSound = SoundID.Item109;

            // Set damage and knockBack, and crit rate
            Item.SetWeaponValues(3120, 13, 456);
            Item.ArmorPenetration = 65535;

            // Set rarity and value
            Item.SetShopValues(ItemRarityColor.Purple11, 2000000);
            Item.masterOnly = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.MoonLordMasterTrophy, 1);
            recipe.AddIngredient(Mod, "WaterStaff");
            recipe.AddIngredient(Mod, "MetalStaff");
            recipe.AddIngredient(Mod, "FieryStaff");
            recipe.AddIngredient(Mod, "DreamStaff");
            recipe.AddIngredient(Mod, "HolySmite");
            recipe.AddIngredient(Mod, "AuraCounterSpelling");
            recipe.AddIngredient(Mod, "GenesisRod");
            recipe.Register();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float numberProjectiles = 2; // How many projectiles to shoot.
            float rotation = MathHelper.ToRadians(12);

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